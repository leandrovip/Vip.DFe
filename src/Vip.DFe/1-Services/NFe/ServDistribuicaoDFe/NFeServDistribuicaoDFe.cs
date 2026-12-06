using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using Vip.DFe.Extensions;
using Vip.DFe.NFe.Configuration;
using Vip.DFe.NFe.Enum;
using Vip.DFe.NFe.Interfaces;
using Vip.DFe.NFe.ServBase;
using Vip.DFe.Shared.Enum;

namespace Vip.DFe.NFe.ServDistribuicaoDFe
{
    /// <summary>
    ///     Serviço NFeDistribuicaoDFe do Ambiente Nacional (NT 2014.002). Independe da UF configurada.
    /// </summary>
    public class NFeServDistribuicaoDFe : NFeServBase<INFeDistribuicaoDFe>
    {
        #region Constants

        internal const string VersaoLeiaute = "1.01";

        // O lote tem até 50 docZip (GZip + Base64); o padrão do WCF (64 KB) não comporta.
        private const int TamanhoMaximoMensagem = 20 * 1024 * 1024;

        #endregion

        #region Constructor

        public NFeServDistribuicaoDFe(NFeConfig config, X509Certificate2 certificado = null) :
            base(config, config.Webservices.ObterUrlAmbienteNacional(NFeTipoServico.NFeDistribuicaoDFe), certificado)
        {
            Schema = NFeSchema.DistDFeInt;
            ArquivoEnvio = "env-dist";
            ArquivoResposta = "ret-dist";
            ConfigurarLimitesMensagem(TamanhoMaximoMensagem);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Consulta os documentos a partir do último NSU recebido (distNSU).
        /// </summary>
        public NFeDistribuicaoDFeResposta ConsultarPorUltimoNsu(string cnpjCpf, string ultimoNsu)
        {
            return Consultar(MontarDistDFeInt(Configuracoes.Ambiente, Configuracoes.Webservices.UF, cnpjCpf, ultimoNsu, null, null));
        }

        /// <summary>
        ///     Consulta um documento por NSU específico (consNSU).
        /// </summary>
        public NFeDistribuicaoDFeResposta ConsultarPorNsu(string cnpjCpf, string nsu)
        {
            return Consultar(MontarDistDFeInt(Configuracoes.Ambiente, Configuracoes.Webservices.UF, cnpjCpf, null, nsu, null));
        }

        /// <summary>
        ///     Consulta uma NF-e pela chave de acesso (consChNFe).
        /// </summary>
        public NFeDistribuicaoDFeResposta ConsultarPorChave(string cnpjCpf, string chave)
        {
            return Consultar(MontarDistDFeInt(Configuracoes.Ambiente, Configuracoes.Webservices.UF, cnpjCpf, null, null, chave));
        }

        /// <summary>
        ///     Monta o XML distDFeInt (versão 1.01). Informe apenas um entre ultNsu, nsu e chave.
        /// </summary>
        internal static string MontarDistDFeInt(TipoAmbiente ambiente, CodigoUF ufAutor, string cnpjCpf, string ultNsu, string nsu, string chave)
        {
            cnpjCpf = cnpjCpf.SomenteAlfanumerico().ToUpper();

            var request = new StringBuilder();
            request.Append($"<distDFeInt xmlns=\"http://www.portalfiscal.inf.br/nfe\" versao=\"{VersaoLeiaute}\">");
            request.Append($"<tpAmb>{ambiente.GetDFeValue()}</tpAmb>");

            // TCodUfIBGE não aceita AN (91), exterior (00) nem Suframa (99).
            if (!ufAutor.IsIn(CodigoUF.AN, CodigoUF.EX, CodigoUF.SU)) request.Append($"<cUFAutor>{ufAutor.GetDFeValue()}</cUFAutor>");

            request.Append(cnpjCpf.Length == 11 ? $"<CPF>{cnpjCpf}</CPF>" : $"<CNPJ>{cnpjCpf.PadLeft(14, '0')}</CNPJ>");

            if (chave.IsNotNullOrEmpty())
                request.Append($"<consChNFe><chNFe>{chave}</chNFe></consChNFe>");
            else if (nsu.IsNotNullOrEmpty())
                request.Append($"<consNSU><NSU>{FormatarNsu(nsu)}</NSU></consNSU>");
            else
                request.Append($"<distNSU><ultNSU>{FormatarNsu(ultNsu)}</ultNSU></distNSU>");

            request.Append("</distDFeInt>");
            return request.ToString();
        }

        internal static string FormatarNsu(string nsu)
        {
            var numeros = nsu.OnlyNumbers();
            return (numeros.IsNullOrEmpty() ? "0" : numeros).PadLeft(15, '0');
        }

        private NFeDistribuicaoDFeResposta Consultar(string dadosMsg)
        {
            lock (serviceLock)
            {
                ValidateMessage(dadosMsg);

                var doc = new XmlDocument();
                doc.LoadXml(dadosMsg);

                var returnValue = Channel.DistribuicaoDFe(new DistribuicaoDFeRequest(doc));
                var mensagem = returnValue.Mensagem;

                // Tolera o retorno com ou sem o elemento wrapper (nfeDistDFeInteresseResult).
                var retorno = mensagem.LocalName == "retDistDFeInt" ? mensagem : mensagem.SelectSingleNode("//*[local-name()='retDistDFeInt']");
                var resposta = new NFeDistribuicaoDFeResposta(dadosMsg, (retorno ?? mensagem).OuterXml, EnvelopeSoap, RetornoWS);

                GravarRecebidos(resposta);
                return resposta;
            }
        }

        /// <summary>
        ///     Grava (se <c>Arquivos.Salvar</c>) as NF-e completas e os eventos completos recebidos, no XML original
        ///     (preserva a assinatura). Resumos não são gravados. Falha de IO em um documento não derruba a resposta.
        /// </summary>
        internal void GravarRecebidos(NFeDistribuicaoDFeResposta resposta)
        {
            if (!Configuracoes.Arquivos.Salvar) return;

            foreach (var documento in resposta.Documentos)
            {
                if (documento.Erro.IsNotNullOrEmpty() || documento.Chave.IsNullOrEmpty() || documento.Chave.Length != 44) continue;

                string nomeArquivo;
                switch (documento.Tipo)
                {
                    case NFeTipoDocumentoDistribuido.NFe:
                        nomeArquivo = $"{documento.Chave}-procNFe.xml";
                        break;
                    case NFeTipoDocumentoDistribuido.Evento:
                        nomeArquivo = $"{documento.Chave}_{documento.TipoEvento}_{documento.SequencialEvento.GetValueOrDefault(1):00}-procEventoNFe.xml";
                        break;
                    default:
                        continue;
                }

                try
                {
                    // Pasta pelo AAMM da chave (posições 3 a 6).
                    if (!int.TryParse(documento.Chave.Substring(2, 2), out var ano) || !int.TryParse(documento.Chave.Substring(4, 2), out var mes) || mes < 1 || mes > 12) continue;
                    var data = new DateTime(2000 + ano, mes, 1);
                    var utf8 = new UTF8Encoding(false);

                    File.WriteAllText(Path.Combine(Configuracoes.Arquivos.ObterCaminhoRecebido(data), nomeArquivo), documento.Xml, utf8);

                    if (Configuracoes.Arquivos.DiretorioAutorizadasBackup.IsNotNullOrEmpty())
                        File.WriteAllText(Path.Combine(Configuracoes.Arquivos.ObterCaminhoRecebido(data, Configuracoes.Arquivos.DiretorioAutorizadasBackup), nomeArquivo), documento.Xml, utf8);
                }
                catch (System.Exception)
                {
                    // Erro de IO em um documento não deve derrubar a resposta da consulta.
                }
            }
        }

        #endregion
    }
}