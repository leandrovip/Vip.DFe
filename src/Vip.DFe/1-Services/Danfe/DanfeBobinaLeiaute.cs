using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using org.pdfclown.documents.contents.xObjects;
using Vip.DFe.Danfe.Bobina;
using Vip.DFe.Danfe.Enum;
using Vip.DFe.Graphics;
using Vip.DFe.Helpers;
using pcf = org.pdfclown.documents.contents.fonts;

namespace Vip.DFe.Danfe
{
    /// <summary>
    ///     Divisões I a IX do DANFE NFC-e (Manual de Padrões v6.0) e do DANFE Simplificado Tipo 2 (NT 2026.003), que
    ///     compartilham o mesmo leiaute. Diferenças por modelo: texto do cabeçalho, divisão III-A (IBS/CBS/IS, só no
    ///     Tipo 2), identificação "NFC-e"/"NF-e" e DANFE resumido (sem divisão II, só na NFC-e).
    /// </summary>
    internal class DanfeBobinaLeiaute
    {
        #region Fields

        public const float TamanhoQrCode = 28F;

        // Manual DANFE NFC-e 3.1.5 / NT 2026.003 3.4: acima de 25 mm, margem de 10% da dimensão total do QR Code.
        public const float ZonaSilencioQrCode = TamanhoQrCode * 0.1F;
        private const float EspacoColuna = 1.5F;
        private const float LarguraMinimaColunaTexto = 34F;

        private readonly BobinaViewModel _modelo;
        private readonly BobinaComposer _c;
        private readonly XObject _logo;
        private readonly bool _bobina58;

        private readonly Fonte _fNormal;
        private readonly Fonte _fNegrito;
        private readonly Fonte _fPequena;
        private readonly Fonte _fPequenaNegrito;
        private readonly Fonte _fTitulo;
        private readonly Fonte _fDestaque;
        private readonly Fonte _fContingencia;
        private readonly Fonte _fItem;
        private readonly Fonte _fItemNegrito;
        private readonly Fonte _fCreditos;

        private readonly pcf.Font _regular;

        #endregion

        #region Constructors

        public DanfeBobinaLeiaute(BobinaViewModel modelo, BobinaComposer composer, LarguraBobina largura, pcf.Font regular, pcf.Font negrito, pcf.Font italico, XObject logo)
        {
            _modelo = modelo ?? throw new ArgumentNullException(nameof(modelo));
            _c = composer ?? throw new ArgumentNullException(nameof(composer));
            _logo = logo;
            _bobina58 = largura == LarguraBobina.Mm58;
            _regular = regular;

            var tamanho = _bobina58 ? 7F : 7.5F;
            _fNormal = CriarFonte(regular, tamanho);
            _fNegrito = CriarFonte(negrito, tamanho);
            _fPequena = CriarFonte(regular, tamanho - 1);
            _fPequenaNegrito = CriarFonte(negrito, tamanho - 1);
            _fTitulo = CriarFonte(negrito, tamanho + 0.5F);
            _fDestaque = CriarFonte(negrito, tamanho + (_bobina58 ? 1.5F : 2.5F));
            _fContingencia = CriarFonte(negrito, tamanho + 1);
            _fItem = CriarFonte(regular, tamanho - 0.5F);
            _fItemNegrito = CriarFonte(negrito, tamanho - 0.5F);
            _fCreditos = CriarFonte(italico, 5);
        }

        private static Fonte CriarFonte(pcf.Font fonte, float tamanho) => new Fonte(fonte, tamanho) {NormalizarAcentosNaMedicao = true};

        #endregion

        #region Properties

        public PosicaoQrCode PosicaoQrCode { get; set; } = PosicaoQrCode.Lateral;
        public bool ViaEstabelecimento { get; set; }
        public bool ExibirDetalheItens { get; set; } = true;
        public bool ExibirMensagemProtocolo { get; set; } = true;

        /// <summary>
        ///     Posição efetiva do QR Code: na bobina de 58 mm a coluna ao lado do QR Code fica estreita demais e ele é
        ///     sempre centralizado.
        /// </summary>
        public PosicaoQrCode PosicaoQrCodeEfetiva => PosicaoQrCode == PosicaoQrCode.Lateral && _c.LarguraUtil - TamanhoQrCode - 2 >= LarguraMinimaColunaTexto ? PosicaoQrCode.Lateral : PosicaoQrCode.Centralizado;

        /// <summary>
        ///     Detalhe dos itens em duas linhas (descrição em cima, quantidade e valores embaixo).
        /// </summary>
        public bool ItensEmDuasLinhas { get; private set; }

        #endregion

        #region Methods

        public void Montar(BobinaQrCode qrCode)
        {
            if (qrCode == null) throw new ArgumentNullException(nameof(qrCode));

            DivisaoCabecalho();

            if (_modelo.ContingenciaOffline)
            {
                _c.Espaco(1.5F);
                MensagemContingencia();
            }

            if (ExibirDetalheItens)
            {
                _c.LinhaTracejada();
                DivisaoItens();
            }

            _c.LinhaTracejada();
            DivisaoTotais();

            _c.LinhaTracejada();
            DivisaoConsultaChave();

            _c.LinhaTracejada();
            DivisaoQrCodeConsumidorIdentificacao(qrCode);

            DivisaoMensagemFiscal();
            DivisaoMensagemContribuinte();

            _c.Espaco(2);
            _c.Texto(DanfeConstantes.TextoCreditos, _fCreditos, AlinhamentoHorizontal.Centro);
        }

        #endregion

        #region Divisões

        /// <summary>
        ///     Divisão I: CNPJ/CPF, razão social, endereço e o texto do documento. Logotipo opcional à esquerda.
        /// </summary>
        private void DivisaoCabecalho()
        {
            var ladoLogo = _bobina58 ? 12F : 16F;
            var temLogo = _logo != null;
            var x = temLogo ? _c.Esquerda + ladoLogo + 2 : _c.Esquerda;
            var largura = _c.LarguraUtil - (x - _c.Esquerda);
            var alinhamento = temLogo ? AlinhamentoHorizontal.Esquerda : AlinhamentoHorizontal.Centro;

            var titulo = _modelo.Nfce ? "Documento Auxiliar da Nota Fiscal de Consumidor Eletrônica" : "DANFE Simplificado Tipo 2";

            var y0 = _c.Y;
            var altura = _c.TextoEm(_modelo.EmitenteNome, _fTitulo, alinhamento, x, y0, largura);
            altura += _c.TextoEm(_modelo.EmitenteDocumento, _fPequena, alinhamento, x, y0 + altura, largura);
            altura += _c.TextoEm(_modelo.EmitenteEndereco, _fPequena, alinhamento, x, y0 + altura, largura);
            altura += 0.5F;
            altura += _c.TextoEm(titulo, _fNegrito, alinhamento, x, y0 + altura, largura);

            if (temLogo)
            {
                var yLogo = y0 + Math.Max(0, (altura - ladoLogo) / 2F);
                _c.Imagem(_logo, new RectangleF(_c.Esquerda, yLogo, ladoLogo, ladoLogo));
                altura = Math.Max(altura, ladoLogo);
            }

            _c.Y = y0 + altura;
        }

        /// <summary>
        ///     Divisão II: código, descrição, quantidade, unidade, valor unitário e valor total.
        /// </summary>
        private void DivisaoItens()
        {
            const float folga = 0.6F;
            var textos = _modelo.Itens.Select(i => new
            {
                CodigoDescricao = string.IsNullOrWhiteSpace(i.Codigo) ? i.Descricao : $"{i.Codigo} {i.Descricao}",
                Qtde = $"{i.Quantidade.ToString(DanfeHelper.FormatoNumero, DanfeHelper.Cultura)} {i.Unidade}".Trim(),
                Unit = i.ValorUnitario.ToString(DanfeHelper.FormatoMoeda, DanfeHelper.Cultura),
                Total = Moeda(i.ValorTotal)
            }).ToList();

            var wQtde = Math.Max(_fItemNegrito.MedirLarguraTexto("Qtde UN"), textos.Select(t => _fItem.MedirLarguraTexto(t.Qtde)).DefaultIfEmpty(0).Max()) + folga;
            var wUnit = Math.Max(_fItemNegrito.MedirLarguraTexto("Vl Unit"), textos.Select(t => _fItem.MedirLarguraTexto(t.Unit)).DefaultIfEmpty(0).Max()) + folga;
            var wTotal = Math.Max(_fItemNegrito.MedirLarguraTexto("Vl Total"), textos.Select(t => _fItem.MedirLarguraTexto(t.Total)).DefaultIfEmpty(0).Max()) + folga;

            var xTotal = _c.Esquerda + _c.LarguraUtil - wTotal;
            var xUnit = xTotal - EspacoColuna - wUnit;
            var xQtde = xUnit - EspacoColuna - wQtde;
            var wDescricao = xQtde - EspacoColuna - _c.Esquerda;
            var alturaLinha = BobinaComposer.AlturaLinha(_fItem);

            // 80 mm: código e descrição numa coluna à esquerda (quebra por palavra) e quantidade/valores na mesma linha.
            // 58 mm (ou coluna estreita demais): "código descrição" em toda a largura e, abaixo, quantidade e valores.
            ItensEmDuasLinhas = _bobina58 || wDescricao < 24F;

            if (!ItensEmDuasLinhas)
            {
                _c.TextoEm("Código Descrição", _fItemNegrito, AlinhamentoHorizontal.Esquerda, _c.Esquerda, _c.Y, wDescricao);
                Colunas("Qtde UN", "Vl Unit", "Vl Total", _fItemNegrito);
                _c.Y += alturaLinha + 0.4F;

                foreach (var t in textos)
                {
                    var hDescricao = _c.TextoEm(t.CodigoDescricao, _fItem, AlinhamentoHorizontal.Esquerda, _c.Esquerda, _c.Y, wDescricao);
                    Colunas(t.Qtde, t.Unit, t.Total, _fItem);
                    _c.Y += Math.Max(hDescricao, alturaLinha) + 0.5F;
                }

                return;
            }

            _c.TextoEm("Código Descrição", _fItemNegrito, AlinhamentoHorizontal.Esquerda, _c.Esquerda, _c.Y, _c.LarguraUtil);
            _c.Y += alturaLinha;
            Colunas("Qtde UN", "Vl Unit", "Vl Total", _fItemNegrito);
            _c.Y += alturaLinha + 0.4F;

            foreach (var t in textos)
            {
                _c.Y += Math.Max(_c.TextoEm(t.CodigoDescricao, _fItem, AlinhamentoHorizontal.Esquerda, _c.Esquerda, _c.Y, _c.LarguraUtil), alturaLinha);
                Colunas(t.Qtde, t.Unit, t.Total, _fItem);
                _c.Y += alturaLinha + 0.6F;
            }

            void Colunas(string qtde, string unit, string total, Fonte fonte)
            {
                _c.TextoEm(qtde, fonte, AlinhamentoHorizontal.Direita, xQtde, _c.Y, wQtde);
                _c.TextoEm(unit, fonte, AlinhamentoHorizontal.Direita, xUnit, _c.Y, wUnit);
                _c.TextoEm(total, fonte, AlinhamentoHorizontal.Direita, xTotal, _c.Y, wTotal);
            }
        }

        /// <summary>
        ///     Divisão III (totais e pagamento) e, no Simplificado Tipo 2, a divisão III-A (IBS/CBS/IS).
        /// </summary>
        private void DivisaoTotais()
        {
            var m = _modelo;

            _c.LinhaValor("Qtde. total de itens", m.Itens.Count.ToString(DanfeHelper.Cultura), _fNormal);
            _c.LinhaValor("Valor total R$", Moeda(m.ValorProdutos), _fNormal);

            if (m.ValorDesconto > 0) _c.LinhaValor("Desconto R$", "-" + Moeda(m.ValorDesconto), _fNormal);
            if (m.ValorFrete > 0) _c.LinhaValor("Frete R$", Moeda(m.ValorFrete), _fNormal);
            if (m.ValorSeguro > 0) _c.LinhaValor("Seguro R$", Moeda(m.ValorSeguro), _fNormal);
            if (m.ValorOutros > 0) _c.LinhaValor("Outras despesas R$", Moeda(m.ValorOutros), _fNormal);

            var divisaoIbsCbs = !m.Nfce && m.PossuiIbsCbs;
            if (divisaoIbsCbs)
            {
                _c.LinhaTracejada(0.8F);
                _c.LinhaValor("(+) CBS R$", Moeda(m.ValorCbs), _fNormal);
                _c.LinhaValor("(+) IBS R$", Moeda(m.ValorIbs), _fNormal);
                if (m.ValorIs > 0) _c.LinhaValor("(+) IS R$", Moeda(m.ValorIs), _fNormal);
                _c.LinhaTracejada(0.8F);
            }

            // "Valor a Pagar" só quando há acréscimo/desconto (vNF diferente da soma dos itens) ou divisão III-A.
            if (m.ValorNota != m.ValorProdutos || divisaoIbsCbs)
                _c.LinhaValor("Valor a Pagar R$", Moeda(m.ValorNota), _fTitulo);

            _c.Espaco(1.2F);
            _c.LinhaValor("FORMA PAGAMENTO", "VALOR PAGO R$", _fPequenaNegrito);

            foreach (var pagamento in m.Pagamentos)
                _c.LinhaValor(pagamento.Descricao, Moeda(pagamento.Valor), _fNormal);

            _c.LinhaValor("Troco R$", Moeda(m.ValorTroco), _fNormal);
        }

        /// <summary>
        ///     Divisão IV: "Consulte pela Chave de Acesso em", URL (urlChave) e a chave em 11 blocos de 4 dígitos.
        /// </summary>
        private void DivisaoConsultaChave()
        {
            _c.Texto("Consulte pela Chave de Acesso em", _fNegrito, AlinhamentoHorizontal.Centro);

            // URL numa linha se couber com até 5 pt; senão quebra na fonte pequena.
            if (!string.IsNullOrWhiteSpace(_modelo.UrlChave))
                _c.Texto(_modelo.UrlChave, FonteQueCabe(_modelo.UrlChave, _fPequena.Tamanho, 5F) ?? _fPequena, AlinhamentoHorizontal.Centro);

            var chave = DanfeHelper.FormatarChaveAcesso(_modelo.ChaveAcesso ?? string.Empty);

            // Uma linha com a maior fonte que couber (mínimo 6 pt); senão, duas linhas (6 + 5 blocos).
            var fonteChave = FonteQueCabe(chave, _fNormal.Tamanho, 6F);
            if (fonteChave != null)
            {
                _c.Texto(chave, fonteChave, AlinhamentoHorizontal.Centro);
                return;
            }

            var blocos = chave.Split(' ');
            _c.Texto(string.Join(" ", blocos.Take(6)), _fNormal, AlinhamentoHorizontal.Centro);
            _c.Texto(string.Join(" ", blocos.Skip(6)), _fNormal, AlinhamentoHorizontal.Centro);
        }

        /// <summary>
        ///     Divisões V (QR Code), VI (consumidor) e VII (identificação e protocolo), com o QR Code à esquerda ou
        ///     centralizado abaixo.
        /// </summary>
        private void DivisaoQrCodeConsumidorIdentificacao(BobinaQrCode qrCode)
        {
            _c.Espaco(0.5F);

            if (PosicaoQrCodeEfetiva == PosicaoQrCode.Lateral)
            {
                var y0 = _c.Y;
                var xColuna = _c.Esquerda + TamanhoQrCode + 2;
                var larguraColuna = _c.LarguraUtil - TamanhoQrCode - 2;

                var altura = ConsumidorEIdentificacao(xColuna, y0 + ZonaSilencioQrCode, larguraColuna, AlinhamentoHorizontal.Esquerda) + ZonaSilencioQrCode;
                var xQr = _c.Esquerda;
                var yQr = y0 + Math.Max(0, (altura - TamanhoQrCode) / 2F);
                _c.Adicionar(g => qrCode.Desenhar(g, xQr, yQr, TamanhoQrCode, ZonaSilencioQrCode));

                _c.Y = y0 + Math.Max(altura, TamanhoQrCode);
                return;
            }

            _c.Y += ConsumidorEIdentificacao(_c.Esquerda, _c.Y, _c.LarguraUtil, AlinhamentoHorizontal.Centro);
            _c.Espaco(0.5F);

            var x = _c.Esquerda + (_c.LarguraUtil - TamanhoQrCode) / 2F;
            var y = _c.Y;
            _c.Adicionar(g => qrCode.Desenhar(g, x, y, TamanhoQrCode, ZonaSilencioQrCode));
            _c.Y += TamanhoQrCode;
        }

        private float ConsumidorEIdentificacao(float x, float y, float largura, AlinhamentoHorizontal alinhamento)
        {
            var m = _modelo;
            var fonte = _fItem;
            var negrito = _fItemNegrito;
            var y0 = y;

            // Divisão VI
            var consumidor = new List<TrechoTexto> {new TrechoTexto(m.ConsumidorRotulo, negrito)};
            if (!string.IsNullOrWhiteSpace(m.ConsumidorDocumento)) consumidor.Add(new TrechoTexto(m.ConsumidorDocumento, fonte));
            if (!string.IsNullOrWhiteSpace(m.ConsumidorNome)) consumidor.Add(new TrechoTexto("- " + m.ConsumidorNome, fonte));
            y += _c.TrechosEm(consumidor, alinhamento, x, y, largura);

            if (!string.IsNullOrWhiteSpace(m.ConsumidorEndereco) && string.IsNullOrWhiteSpace(m.EnderecoEntrega))
                y += _c.TextoEm(m.ConsumidorEndereco, fonte, alinhamento, x, y, largura);

            if (!string.IsNullOrWhiteSpace(m.EnderecoEntrega))
                y += _c.TrechosEm(new[] {new TrechoTexto("Entrega:", negrito), new TrechoTexto(m.EnderecoEntrega, fonte)}, alinhamento, x, y, largura);

            y += 1.2F;

            // Divisão VII
            var identificacao = new[]
            {
                new TrechoTexto(m.Nfce ? "NFC-e" : "NF-e", negrito),
                new TrechoTexto($"nº {m.Numero:000000000}", negrito),
                new TrechoTexto($"Série {m.Serie:000}", negrito)
            };
            y += _c.TrechosEm(identificacao, alinhamento, x, y, largura);

            var emissao = new List<TrechoTexto> {new TrechoTexto(m.DataEmissao.ToString("dd/MM/yyyy HH:mm:ss", DanfeHelper.Cultura), fonte, false)};
            var via = ViaEstabelecimento ? "Via do Estabelecimento" : m.ContingenciaOffline ? "Via Consumidor" : null;
            if (via != null) emissao.Add(new TrechoTexto("- " + via, negrito, false));
            y += _c.TrechosEm(emissao, alinhamento, x, y, largura);

            if (m.PossuiProtocolo)
            {
                y += 0.8F;
                y += _c.TrechosEm(new[] {new TrechoTexto("Protocolo de autorização:", negrito), new TrechoTexto(m.Protocolo, fonte, false)}, alinhamento, x, y, largura);

                if (m.DataAutorizacao.HasValue)
                    y += _c.TrechosEm(new[] {new TrechoTexto("Data de autorização:", negrito), new TrechoTexto(m.DataAutorizacao.Value.ToString("dd/MM/yyyy HH:mm:ss", DanfeHelper.Cultura), fonte, false)}, alinhamento, x, y, largura);
            }

            if (m.ContingenciaOffline)
            {
                y += 1.2F;
                y += _c.TextoEm("EMITIDA EM CONTINGÊNCIA", _fContingencia, alinhamento, x, y, largura);
                y += _c.TextoEm("Pendente de autorização", _fNormal, alinhamento, x, y, largura);
            }

            return y - y0;
        }

        /// <summary>
        ///     Divisão VIII: homologação, documento sem protocolo, infAdFisco e xMsg do protocolo.
        /// </summary>
        private void DivisaoMensagemFiscal()
        {
            var m = _modelo;
            var semAutorizacao = !m.PossuiProtocolo && !m.ContingenciaOffline;
            var mensagemSefaz = ExibirMensagemProtocolo ? m.MensagemSefaz : null;

            if (!m.Homologacao && !semAutorizacao && m.InformacoesFisco == null && mensagemSefaz == null) return;

            _c.LinhaTracejada();

            var avisos = new List<TrechoTexto>();
            if (m.Homologacao) avisos.Add(new TrechoTexto("EMITIDA EM AMBIENTE DE HOMOLOGAÇÃO - SEM VALOR FISCAL", _fNegrito));
            if (semAutorizacao) avisos.Add(new TrechoTexto("DOCUMENTO SEM AUTORIZAÇÃO DE USO - SEM VALOR FISCAL", _fNegrito));

            if (avisos.Count > 0)
            {
                _c.Destaque(avisos);
                _c.Espaco(0.8F);
            }

            if (m.InformacoesFisco != null) _c.Texto(m.InformacoesFisco, _fPequena, AlinhamentoHorizontal.Centro);
            if (mensagemSefaz != null) _c.Texto(mensagemSefaz, _fPequena, AlinhamentoHorizontal.Centro);
        }

        /// <summary>
        ///     Divisão IX: tributos da Lei 12.741/2012 (vTotTrib) e infCpl.
        /// </summary>
        private void DivisaoMensagemContribuinte()
        {
            var m = _modelo;
            if (m.ValorTributos <= 0 && m.InformacoesComplementares == null) return;

            _c.LinhaTracejada();

            if (m.ValorTributos > 0)
                _c.Texto($"Tributos Totais Incidentes (Lei Federal 12.741/2012): R$ {Moeda(m.ValorTributos)}", _fPequena, AlinhamentoHorizontal.Centro);

            if (m.InformacoesComplementares != null)
                _c.Texto(m.InformacoesComplementares, _fPequena, AlinhamentoHorizontal.Centro);
        }

        /// <summary>
        ///     "EMITIDA EM CONTINGÊNCIA / Pendente de autorização" em destaque abaixo do cabeçalho.
        /// </summary>
        private void MensagemContingencia()
        {
            _c.Destaque(new[] {new TrechoTexto("EMITIDA EM CONTINGÊNCIA", _fDestaque), new TrechoTexto("Pendente de autorização", _fNormal)});
        }

        /// <summary>
        ///     Maior fonte regular, entre <paramref name="maximo" /> e <paramref name="minimo" />, em que o texto cabe numa
        ///     linha da largura útil; <c>null</c> se não couber.
        /// </summary>
        private Fonte FonteQueCabe(string texto, float maximo, float minimo)
        {
            for (var tamanho = maximo; tamanho >= minimo; tamanho -= 0.25F)
            {
                var fonte = CriarFonte(_regular, tamanho);
                if (fonte.MedirLarguraTexto(texto) <= _c.LarguraUtil) return fonte;
            }

            return null;
        }

        private static string Moeda(decimal valor) => valor.ToString("#,0.00", DanfeHelper.Cultura);

        #endregion
    }
}