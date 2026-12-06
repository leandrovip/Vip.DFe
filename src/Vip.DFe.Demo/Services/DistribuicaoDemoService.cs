using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Vip.DFe.Demo.Data;
using Vip.DFe.Demo.Models;
using Vip.DFe.NFe;
using Vip.DFe.NFe.Enum;
using Vip.DFe.NFe.ServDistribuicaoDFe;
using Vip.DFe.NFe.ServRecepcaoEvento;
using Vip.DFe.Shared.Enum;

namespace Vip.DFe.Demo.Services
{
    /// <summary>
    ///     Orquestra a Distribuição DF-e e a Manifestação do Destinatário para a Demo: chama a lib fora da thread de UI,
    ///     respeita a janela de 1 hora (NT 2014.002), faz o merge dos documentos por chave e persiste o estado por
    ///     CNPJ/ambiente.
    ///     <para>
    ///         Os métodos assíncronos devem ser chamados da thread de UI: só a chamada à lib roda em
    ///         <see cref="Task.Run(Action)" />;
    ///         o merge e a gravação acontecem na continuação, sem concorrência com o grid.
    ///     </para>
    /// </summary>
    public class DistribuicaoDemoService
    {
        #region Propriedades

        private const int LimiteConsultasPorRodada = 200;

        private static readonly Dictionary<string, string> EventosConhecidos = new Dictionary<string, string>
        {
            {"110110", "Carta de correção"},
            {"110111", "Cancelamento"},
            {"110112", "Cancelamento por substituição"},
            {"110140", "EPEC"},
            {"210200", "Confirmação da operação"},
            {"210210", "Ciência da operação"},
            {"210220", "Desconhecimento da operação"},
            {"210240", "Operação não realizada"},
            {"610600", "CT-e autorizado"},
            {"610614", "MDF-e autorizado com CT-e"},
            {"790700", "Averbação para exportação"}
        };

        private readonly Configuracao _configuracao;
        private JsonRepository<EstadoDistribuicao> _repositorio;
        private Dictionary<string, string> _ultimosCaminhos = new Dictionary<string, string>();

        public string CnpjCpf { get; private set; }
        public EstadoDistribuicao Estado { get; private set; }

        public string UltimoEnvio { get; private set; }
        public string UltimoRetorno { get; private set; }
        public string UltimoEnvelopeSoap { get; private set; }

        public string NomeArquivoEstado { get; private set; }

        public bool AguardandoJanela => Estado.ProximaConsultaPermitida.HasValue && Estado.ProximaConsultaPermitida.Value > DateTimeOffset.Now;

        #endregion

        #region Construtores

        public DistribuicaoDemoService(Configuracao configuracao)
        {
            _configuracao = configuracao ?? throw new ArgumentNullException(nameof(configuracao));
            Carregar(configuracao.EmitenteCnpj);
        }

        #endregion

        #region Métodos Públicos

        /// <summary>
        ///     Carrega (ou cria) o estado do interessado no ambiente atual.
        /// </summary>
        public void Carregar(string cnpjCpf)
        {
            CnpjCpf = SomenteNumeros(cnpjCpf);
            var ambiente = _configuracao.Ambiente == TipoAmbiente.Producao ? "prod" : "hom";
            NomeArquivoEstado = $"distribuicao-{(string.IsNullOrEmpty(CnpjCpf) ? "sem-cnpj" : CnpjCpf)}-{ambiente}.json";

            _repositorio = new JsonRepository<EstadoDistribuicao>(NomeArquivoEstado);
            Estado = _repositorio.Load();
            if (Estado.Documentos == null) Estado.Documentos = new List<DocumentoDistribuidoLinha>();
            if (string.IsNullOrEmpty(Estado.UltimoNsu)) Estado.UltimoNsu = "0";
        }

        public void Salvar()
        {
            _repositorio.Save(Estado);
        }

        /// <summary>
        ///     Consulta por último NSU (distNSU). Com <paramref name="ateOFim" />, repete enquanto houver documentos.
        ///     Recusa a consulta se ainda estiver dentro da janela de espera de 1 hora.
        /// </summary>
        public async Task<ResultadoConsultaDistribuicao> ConsultarAsync(string ultimoNsu, bool ateOFim, IProgress<string> progresso, CancellationToken cancelamento)
        {
            if (AguardandoJanela)
                throw new InvalidOperationException($"A SEFAZ pede 1 hora de intervalo depois de uma consulta sem documentos novos. Próxima consulta permitida: {Estado.ProximaConsultaPermitida.Value.LocalDateTime:dd/MM/yyyy HH:mm}.");

            var resultado = new ResultadoConsultaDistribuicao();
            var nsu = string.IsNullOrWhiteSpace(ultimoNsu) ? "0" : SomenteNumeros(ultimoNsu);
            if (nsu.Length == 0) nsu = "0";

            while (true)
            {
                if (cancelamento.IsCancellationRequested)
                {
                    resultado.Cancelado = true;
                    break;
                }

                var numero = resultado.Consultas + 1;
                progresso?.Report($"Consulta {numero}: buscando documentos a partir do NSU {nsu}...");

                var nsuConsulta = nsu;
                var resposta = await ExecutarAsync((service, cnpj) => service.DistribuicaoDFePorUltimoNsu(cnpj, nsuConsulta));

                resultado.Consultas = numero;
                var recebidos = Processar(resposta, resultado, true);

                if (!string.IsNullOrEmpty(resposta.Resultado?.UltNSU)) nsu = resposta.Resultado.UltNSU;

                progresso?.Report($"Consulta {numero}: {recebidos} documento(s) recebido(s). Último NSU {Estado.UltimoNsu} de {Estado.MaxNsu}.");

                if (!ateOFim || !resposta.PossuiMaisDocumentos || resultado.Consultas >= LimiteConsultasPorRodada) break;

                try
                {
                    // Pequena pausa entre as voltas, para não martelar o Ambiente Nacional.
                    await Task.Delay(1000, cancelamento);
                }
                catch (TaskCanceledException)
                {
                    resultado.Cancelado = true;
                    break;
                }
            }

            return resultado;
        }

        /// <summary>
        ///     Consulta um NSU específico (consNSU), para fechar lacunas. Não altera o último NSU da sequência.
        /// </summary>
        public async Task<ResultadoConsultaDistribuicao> ConsultarPorNsuAsync(string nsu)
        {
            var valor = SomenteNumeros(nsu);
            var resposta = await ExecutarAsync((service, cnpj) => service.DistribuicaoDFePorNsu(cnpj, valor));

            var resultado = new ResultadoConsultaDistribuicao {Consultas = 1};
            Processar(resposta, resultado, false);
            return resultado;
        }

        /// <summary>
        ///     Consulta uma NF-e pela chave de acesso (consChNFe). Não altera o último NSU da sequência.
        /// </summary>
        public async Task<ResultadoConsultaDistribuicao> ConsultarPorChaveAsync(string chave)
        {
            var valor = SomenteNumeros(chave);
            var resposta = await ExecutarAsync((service, cnpj) => service.DistribuicaoDFePorChave(cnpj, valor));

            var resultado = new ResultadoConsultaDistribuicao {Consultas = 1};
            Processar(resposta, resultado, false);
            return resultado;
        }

        /// <summary>
        ///     Envia a manifestação do destinatário para a NF-e da linha. Devolve a resposta da lib; a linha só é marcada
        ///     como manifestada quando o evento é registrado (135/136) ou já existia (573).
        /// </summary>
        public async Task<NFeRecepcaoEventoResposta> ManifestarAsync(DocumentoDistribuidoLinha linha, NFeTipoManifestacao tipo, string justificativa)
        {
            if (linha == null) throw new ArgumentNullException(nameof(linha));
            if (!linha.PermiteManifestacao) throw new InvalidOperationException("Selecione um resumo ou uma NF-e completa, com chave de acesso, para manifestar.");

            var chave = linha.Chave;
            var texto = string.IsNullOrWhiteSpace(justificativa) ? null : justificativa.Trim();

            var resposta = await Task.Run(() =>
            {
                using (var service = NFeServiceFactory.Criar(_configuracao))
                    return service.ManifestarDestinatario(CnpjCpf, chave, tipo, texto);
            });

            GuardarUltimaResposta(resposta.XmlEnvio, resposta.XmlRetorno, resposta.EnvelopeSoap);

            var retEvento = resposta.Resultado?.RetEvento?.FirstOrDefault()?.InfEvento;
            if (retEvento != null && (retEvento.CStat == 135 || retEvento.CStat == 136 || retEvento.CStat == 573))
            {
                foreach (var item in Estado.Documentos.Where(x => x.Chave == chave && x.PermiteManifestacao))
                {
                    item.TipoManifestacao = tipo;
                    item.Manifestacao = $"{DescreverManifestacao(tipo)} ({DateTime.Now:dd/MM HH:mm})";
                    AtualizarSituacao(item);
                }

                Salvar();
            }

            return resposta;
        }

        /// <summary>
        ///     Pasta onde a lib grava as NF-e e eventos completos recebidos (Arquivos.Salvar = true).
        /// </summary>
        public string ObterPastaRecebidos(DocumentoDistribuidoLinha linha)
        {
            var data = ObterDataPelaChave(linha?.Chave) ?? DateTime.Today;
            using (var service = NFeServiceFactory.Criar(_configuracao))
                return service.Configuracoes.Arquivos.ObterCaminhoRecebido(data);
        }

        public static string DescreverManifestacao(NFeTipoManifestacao tipo)
        {
            switch (tipo)
            {
                case NFeTipoManifestacao.ConfirmacaoOperacao:
                    return "Confirmação da operação";
                case NFeTipoManifestacao.CienciaOperacao:
                    return "Ciência da operação";
                case NFeTipoManifestacao.DesconhecimentoOperacao:
                    return "Desconhecimento da operação";
                case NFeTipoManifestacao.OperacaoNaoRealizada:
                    return "Operação não realizada";
                default:
                    return tipo.ToString();
            }
        }

        #endregion

        #region Métodos Privados

        private async Task<NFeDistribuicaoDFeResposta> ExecutarAsync(Func<NFeService, string, NFeDistribuicaoDFeResposta> chamada)
        {
            var cnpj = CnpjCpf;
            var resposta = await Task.Run(() =>
            {
                using (var service = NFeServiceFactory.Criar(_configuracao))
                {
                    var retorno = chamada(service, cnpj);
                    var caminhos = ObterCaminhosRecebidos(service, retorno);
                    return Tuple.Create(retorno, caminhos);
                }
            });

            GuardarUltimaResposta(resposta.Item1.XmlEnvio, resposta.Item1.XmlRetorno, resposta.Item1.EnvelopeSoap);
            _ultimosCaminhos = resposta.Item2;
            return resposta.Item1;
        }

        /// <summary>
        ///     Calcula, ainda com o serviço aberto, onde a lib gravou cada procNFe/procEventoNFe (mesma regra de nome da lib).
        /// </summary>
        private static Dictionary<string, string> ObterCaminhosRecebidos(NFeService service, NFeDistribuicaoDFeResposta resposta)
        {
            var caminhos = new Dictionary<string, string>();
            if (!service.Configuracoes.Arquivos.Salvar || resposta?.Documentos == null) return caminhos;

            foreach (var documento in resposta.Documentos)
            {
                if (!string.IsNullOrEmpty(documento.Erro) || string.IsNullOrEmpty(documento.Nsu)) continue;

                var data = ObterDataPelaChave(documento.Chave);
                if (data == null) continue;

                string nome;
                if (documento.Tipo == NFeTipoDocumentoDistribuido.NFe)
                    nome = $"{documento.Chave}-procNFe.xml";
                else if (documento.Tipo == NFeTipoDocumentoDistribuido.Evento)
                    nome = $"{documento.Chave}_{documento.TipoEvento}_{documento.SequencialEvento.GetValueOrDefault(1):00}-procEventoNFe.xml";
                else
                    continue;

                try
                {
                    var caminho = Path.Combine(service.Configuracoes.Arquivos.ObterCaminhoRecebido(data.Value), nome);
                    if (File.Exists(caminho)) caminhos[documento.Nsu] = caminho;
                }
                catch (System.Exception)
                {
                    // Caminho é só conveniência para o botão "Abrir pasta".
                }
            }

            return caminhos;
        }

        private int Processar(NFeDistribuicaoDFeResposta resposta, ResultadoConsultaDistribuicao resultado, bool sequenciaNsu)
        {
            var retorno = resposta.Resultado;

            Estado.UltimaConsulta = DateTimeOffset.Now;
            Estado.UltimoCStat = retorno?.CStat;
            Estado.UltimoMotivo = retorno?.Motivo;

            resultado.CStat = retorno?.CStat ?? 0;
            resultado.Motivo = retorno?.Motivo;
            resultado.PossuiMaisDocumentos = resposta.PossuiMaisDocumentos;

            if (sequenciaNsu && retorno != null)
            {
                if (!string.IsNullOrEmpty(retorno.UltNSU)) Estado.UltimoNsu = retorno.UltNSU;
                if (!string.IsNullOrEmpty(retorno.MaxNSU)) Estado.MaxNsu = retorno.MaxNSU;

                resultado.DeveAguardar = resposta.DeveAguardar;
                Estado.ProximaConsultaPermitida = resposta.DeveAguardar ? DateTimeOffset.Now.AddHours(1) : (DateTimeOffset?) null;
            }
            else if (retorno != null && retorno.CStat == 656)
            {
                // Consumo indevido bloqueia o interessado, qualquer que seja o tipo de consulta.
                resultado.DeveAguardar = true;
                Estado.ProximaConsultaPermitida = DateTimeOffset.Now.AddHours(1);
            }

            var recebidos = 0;
            foreach (var documento in resposta.Documentos ?? Enumerable.Empty<NFeDocumentoDistribuido>())
            {
                Mesclar(CriarLinha(documento));
                recebidos++;
            }

            resultado.DocumentosRecebidos += recebidos;

            OrdenarELimitar();
            Salvar();
            return recebidos;
        }

        private DocumentoDistribuidoLinha CriarLinha(NFeDocumentoDistribuido documento)
        {
            var linha = new DocumentoDistribuidoLinha
            {
                Nsu = documento.Nsu,
                Schema = documento.Schema,
                TipoDocumento = documento.Tipo,
                Chave = documento.Chave,
                Xml = documento.Xml,
                TipoEvento = documento.TipoEvento,
                SequencialEvento = documento.SequencialEvento,
                Erro = documento.Erro
            };

            string caminho;
            if (documento.Nsu != null && _ultimosCaminhos.TryGetValue(documento.Nsu, out caminho)) linha.CaminhoArquivo = caminho;

            if (string.IsNullOrEmpty(documento.Erro))
                try
                {
                    PreencherDados(linha, documento);
                }
                catch (System.Exception ex)
                {
                    linha.Erro = ex.Message;
                }

            linha.Tipo = DescreverTipo(linha.TipoDocumento);
            AtualizarSituacao(linha);
            return linha;
        }

        private static void PreencherDados(DocumentoDistribuidoLinha linha, NFeDocumentoDistribuido documento)
        {
            switch (documento.Tipo)
            {
                case NFeTipoDocumentoDistribuido.ResumoNFe:
                {
                    var resumo = documento.ObterResumoNFe();
                    linha.Emitente = resumo.Nome;
                    linha.CnpjEmitente = string.IsNullOrEmpty(resumo.CNPJ) ? resumo.CPF : resumo.CNPJ;
                    linha.Emissao = resumo.DhEmi.LocalDateTime;
                    linha.Valor = resumo.VNF;
                    linha.SituacaoNFe = resumo.CSitNFe;
                    linha.Cancelada = resumo.CSitNFe == NFeSituacaoResumoNFe.Cancelada;
                    break;
                }
                case NFeTipoDocumentoDistribuido.NFe:
                    PreencherNFe(linha, documento);
                    break;
                case NFeTipoDocumentoDistribuido.ResumoEvento:
                {
                    var resumo = documento.ObterResumoEvento();
                    linha.Emitente = null;
                    linha.CnpjEmitente = string.IsNullOrEmpty(resumo.CNPJ) ? resumo.CPF : resumo.CNPJ;
                    linha.Emissao = resumo.DhEvento.LocalDateTime;
                    linha.DescricaoEvento = resumo.XEvento;
                    break;
                }
                case NFeTipoDocumentoDistribuido.Evento:
                {
                    // Lido direto do XML: ObterEvento() recusa tipos de evento fora de NFeTipoEvento (CT-e, MDF-e...).
                    var raiz = XDocument.Parse(documento.Xml).Root;
                    linha.CnpjEmitente = Valor(raiz, "CNPJ") ?? Valor(raiz, "CPF");
                    linha.DescricaoEvento = Valor(raiz, "descEvento") ?? Valor(raiz, "xEvento");
                    DateTimeOffset dhEvento;
                    if (DateTimeOffset.TryParse(Valor(raiz, "dhEvento"), CultureInfo.InvariantCulture, DateTimeStyles.None, out dhEvento))
                        linha.Emissao = dhEvento.LocalDateTime;
                    break;
                }
            }
        }

        private static void PreencherNFe(DocumentoDistribuidoLinha linha, NFeDocumentoDistribuido documento)
        {
            try
            {
                var proc = documento.ObterNFe();
                var inf = proc.NFe.InfNFe;
                linha.Emitente = inf.Emitente?.XNome;
                linha.CnpjEmitente = string.IsNullOrEmpty(inf.Emitente?.CNPJ) ? inf.Emitente?.CPF : inf.Emitente.CNPJ;
                linha.Emissao = inf.Ide?.DhEmi.LocalDateTime;
                linha.Valor = inf.Total?.IcmsTot?.VNf;
            }
            catch (System.Exception)
            {
                // NF-e de terceiros pode trazer grupos que o modelo da lib não lê; os dados do grid vêm do XML.
                var raiz = XDocument.Parse(documento.Xml).Root;
                var emit = raiz?.Descendants().FirstOrDefault(x => x.Name.LocalName == "emit");
                linha.Emitente = Valor(emit, "xNome");
                linha.CnpjEmitente = Valor(emit, "CNPJ") ?? Valor(emit, "CPF");

                DateTimeOffset dhEmi;
                if (DateTimeOffset.TryParse(Valor(raiz, "dhEmi"), CultureInfo.InvariantCulture, DateTimeStyles.None, out dhEmi))
                    linha.Emissao = dhEmi.LocalDateTime;

                decimal vnf;
                var icmsTot = raiz?.Descendants().FirstOrDefault(x => x.Name.LocalName == "ICMSTot");
                if (decimal.TryParse(Valor(icmsTot, "vNF"), NumberStyles.Number, CultureInfo.InvariantCulture, out vnf))
                    linha.Valor = vnf;
            }
        }

        /// <summary>
        ///     Merge por chave: a NF-e completa substitui o resumo da mesma chave (mantendo a manifestação feita);
        ///     o resumo não rebaixa uma NF-e completa; eventos são únicos por chave + tipo + sequencial.
        /// </summary>
        private void Mesclar(DocumentoDistribuidoLinha nova)
        {
            var documentos = Estado.Documentos;
            DocumentoDistribuidoLinha existente;

            if (!string.IsNullOrEmpty(nova.Erro) || string.IsNullOrEmpty(nova.Chave))
            {
                existente = documentos.FirstOrDefault(x => x.Nsu == nova.Nsu);
                Substituir(existente, nova);
                return;
            }

            if (nova.TipoDocumento == NFeTipoDocumentoDistribuido.ResumoNFe || nova.TipoDocumento == NFeTipoDocumentoDistribuido.NFe)
            {
                existente = documentos.FirstOrDefault(x => x.Chave == nova.Chave && x.PermiteManifestacao);
                if (existente != null)
                {
                    // Resumo chegando depois do XML completo: só atualiza a situação (ex.: cancelada).
                    if (existente.TipoDocumento == NFeTipoDocumentoDistribuido.NFe && nova.TipoDocumento == NFeTipoDocumentoDistribuido.ResumoNFe)
                    {
                        existente.Cancelada = existente.Cancelada || nova.Cancelada;
                        AtualizarSituacao(existente);
                        return;
                    }

                    nova.Manifestacao = existente.Manifestacao;
                    nova.TipoManifestacao = existente.TipoManifestacao;
                    nova.Cancelada = nova.Cancelada || existente.Cancelada;
                    if (string.IsNullOrEmpty(nova.CaminhoArquivo)) nova.CaminhoArquivo = existente.CaminhoArquivo;
                    AtualizarSituacao(nova);
                }

                Substituir(existente, nova);
                AplicarEventos(nova.Chave);
                return;
            }

            if (nova.EhEvento)
            {
                existente = documentos.FirstOrDefault(x => x.EhEvento && x.Chave == nova.Chave && x.TipoEvento == nova.TipoEvento && x.SequencialEvento == nova.SequencialEvento);

                // O evento completo vale mais que o resumo do mesmo evento.
                if (existente != null && existente.TipoDocumento == NFeTipoDocumentoDistribuido.Evento && nova.TipoDocumento == NFeTipoDocumentoDistribuido.ResumoEvento) return;

                Substituir(existente, nova);
                AplicarEventos(nova.Chave);
                return;
            }

            Substituir(documentos.FirstOrDefault(x => x.Nsu == nova.Nsu), nova);
        }

        private void Substituir(DocumentoDistribuidoLinha existente, DocumentoDistribuidoLinha nova)
        {
            var documentos = Estado.Documentos;
            var indice = existente == null ? -1 : documentos.IndexOf(existente);
            if (indice >= 0)
                documentos[indice] = nova;
            else
                documentos.Add(nova);
        }

        /// <summary>
        ///     Aplica os eventos já recebidos de uma chave na NF-e/resumo correspondente (vale nas duas ordens de chegada):
        ///     cancelamento marca a NF-e; manifestação do próprio destinatário atualiza a coluna Manifestação.
        /// </summary>
        private void AplicarEventos(string chave)
        {
            var eventos = Estado.Documentos.Where(x => x.EhEvento && x.Chave == chave).OrderBy(x => x.NsuNumerico).ToList();
            if (eventos.Count == 0) return;

            foreach (var nfe in Estado.Documentos.Where(x => x.Chave == chave && x.PermiteManifestacao))
            {
                foreach (var evento in eventos)
                    switch (evento.TipoEvento)
                    {
                        case "110111":
                        case "110112":
                            nfe.Cancelada = true;
                            break;
                        case "210200":
                            MarcarManifestacao(nfe, NFeTipoManifestacao.ConfirmacaoOperacao);
                            break;
                        case "210210":
                            if (nfe.TipoManifestacao == null) MarcarManifestacao(nfe, NFeTipoManifestacao.CienciaOperacao);
                            break;
                        case "210220":
                            MarcarManifestacao(nfe, NFeTipoManifestacao.DesconhecimentoOperacao);
                            break;
                        case "210240":
                            MarcarManifestacao(nfe, NFeTipoManifestacao.OperacaoNaoRealizada);
                            break;
                    }

                AtualizarSituacao(nfe);
            }
        }

        private static void MarcarManifestacao(DocumentoDistribuidoLinha nfe, NFeTipoManifestacao tipo)
        {
            if (nfe.TipoManifestacao == tipo && !string.IsNullOrEmpty(nfe.Manifestacao)) return;
            nfe.TipoManifestacao = tipo;
            nfe.Manifestacao = DescreverManifestacao(tipo);
        }

        private void OrdenarELimitar()
        {
            var ordenados = Estado.Documentos
                .OrderByDescending(x => x.NsuNumerico)
                .Take(EstadoDistribuicao.LimiteDocumentos)
                .ToList();

            Estado.Documentos = ordenados;
        }

        private static void AtualizarSituacao(DocumentoDistribuidoLinha linha)
        {
            if (!string.IsNullOrEmpty(linha.Erro))
            {
                linha.Situacao = "Erro ao ler o documento";
                return;
            }

            switch (linha.TipoDocumento)
            {
                case NFeTipoDocumentoDistribuido.ResumoNFe:
                    if (linha.Cancelada)
                        linha.Situacao = "NF-e cancelada";
                    else if (linha.SituacaoNFe == NFeSituacaoResumoNFe.Denegada)
                        linha.Situacao = "NF-e denegada";
                    else if (linha.TipoManifestacao == null)
                        linha.Situacao = "Aguardando manifestação";
                    else if (linha.TipoManifestacao == NFeTipoManifestacao.DesconhecimentoOperacao || linha.TipoManifestacao == NFeTipoManifestacao.OperacaoNaoRealizada)
                        linha.Situacao = "Manifestação concluída";
                    else
                        linha.Situacao = "Aguardando XML completo";
                    break;
                case NFeTipoDocumentoDistribuido.NFe:
                    linha.Situacao = linha.Cancelada ? "XML completo – cancelada" : "XML completo";
                    break;
                case NFeTipoDocumentoDistribuido.ResumoEvento:
                    linha.Situacao = $"Evento {linha.TipoEvento} – {DescreverEvento(linha)}";
                    break;
                case NFeTipoDocumentoDistribuido.Evento:
                    linha.Situacao = $"Evento {linha.TipoEvento} – {DescreverEvento(linha)}";
                    break;
                default:
                    linha.Situacao = $"Documento não reconhecido ({linha.Schema})";
                    break;
            }
        }

        private static string DescreverEvento(DocumentoDistribuidoLinha linha)
        {
            string descricao;
            if (linha.TipoEvento != null && EventosConhecidos.TryGetValue(linha.TipoEvento, out descricao)) return descricao;
            return string.IsNullOrEmpty(linha.DescricaoEvento) ? "evento" : linha.DescricaoEvento;
        }

        private static string DescreverTipo(NFeTipoDocumentoDistribuido tipo)
        {
            switch (tipo)
            {
                case NFeTipoDocumentoDistribuido.ResumoNFe:
                    return "Resumo NF-e";
                case NFeTipoDocumentoDistribuido.NFe:
                    return "NF-e";
                case NFeTipoDocumentoDistribuido.ResumoEvento:
                    return "Resumo evento";
                case NFeTipoDocumentoDistribuido.Evento:
                    return "Evento";
                default:
                    return "Desconhecido";
            }
        }

        private void GuardarUltimaResposta(string envio, string retorno, string envelopeSoap)
        {
            UltimoEnvio = envio;
            UltimoRetorno = retorno;
            UltimoEnvelopeSoap = envelopeSoap;
        }

        private static string Valor(XElement raiz, string nome)
        {
            var valor = raiz?.Descendants().FirstOrDefault(x => x.Name.LocalName == nome)?.Value;
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }

        /// <summary>
        ///     AAMM da chave (posições 3 a 6), a mesma regra que a lib usa para a pasta Recebidos.
        /// </summary>
        private static DateTime? ObterDataPelaChave(string chave)
        {
            if (string.IsNullOrEmpty(chave) || chave.Length != 44) return null;

            int ano, mes;
            if (!int.TryParse(chave.Substring(2, 2), out ano) || !int.TryParse(chave.Substring(4, 2), out mes) || mes < 1 || mes > 12) return null;
            return new DateTime(2000 + ano, mes, 1);
        }

        private static string SomenteNumeros(string valor)
        {
            return string.IsNullOrEmpty(valor) ? "" : new string(valor.Where(char.IsDigit).ToArray());
        }

        #endregion
    }
}