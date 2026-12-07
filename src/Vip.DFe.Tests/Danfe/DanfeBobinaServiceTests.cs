using System;
using System.IO;
using System.Linq;
using Vip.DFe.Danfe;
using Vip.DFe.Danfe.Bobina;
using Vip.DFe.Danfe.Enum;
using Vip.DFe.Exception;
using Vip.DFe.NFe.NotaFiscal;
using Vip.DFe.NFe.Protocolo;
using Vip.DFe.Shared.Enum;
using Xunit;
using NFeDoc = Vip.DFe.NFe.NotaFiscal.NFe;

namespace Vip.DFe.Tests.Danfe
{
    /// <summary>
    ///     DANFE em bobina: DANFE NFC-e (Manual de Padrões v6.0) e DANFE Simplificado Tipo 2 (NT 2026.003).
    /// </summary>
    public class DanfeBobinaServiceTests
    {
        private static readonly string DiretorioGolden = Path.Combine(AppContext.BaseDirectory, "Fixtures", "golden");
        private const string UrlQrCode = "https://www.homologacao.nfce.fazenda.sp.gov.br/NFCeConsultaPublica/Paginas/ConsultaQRCode.aspx?p=";
        private const string UrlChave = "https://www.homologacao.nfce.fazenda.sp.gov.br/consulta";

        public enum Cenario
        {
            OnlineProducao,
            OnlineHomologacao,
            OnlineComAlerta,
            Offline,
            OfflineViaEstabelecimento,
            SemProtocolo
        }

        [WindowsFact]
        public void Gerar_NFCeESimplificadoTipo2_80e58mm_TodosOsCenarios_DeveConcluirSemErro()
        {
            foreach (var nfce in new[] {true, false})
            foreach (var largura in new[] {LarguraBobina.Mm80, LarguraBobina.Mm58})
            foreach (var cenario in System.Enum.GetValues(typeof(Cenario)).Cast<Cenario>())
            {
                using var danfe = CriarServico(nfce, cenario);
                danfe.Largura = largura;

                var pdf = danfe.ObterPdfBytes();

                var contexto = $"nfce={nfce} {largura} {cenario}";
                Assert.True(pdf.Length > 1000, contexto);
                Assert.Equal(largura == LarguraBobina.Mm58 ? 58F : 80F, danfe.LarguraPagina);
                Assert.True(danfe.AlturaPagina > 80F, contexto);
            }
        }

        [WindowsFact]
        public void Gerar_Bobina58_DeveUsarItensEmDuasLinhasEQrCodeCentralizado()
        {
            using var danfe = CriarServico(true, Cenario.OnlineHomologacao);
            danfe.Largura = LarguraBobina.Mm58;
            danfe.Gerar();

            Assert.True(danfe.Leiaute.ItensEmDuasLinhas);
            Assert.Equal(PosicaoQrCode.Centralizado, danfe.Leiaute.PosicaoQrCodeEfetiva);
        }

        [WindowsFact]
        public void Gerar_Bobina80_DeveUsarQrCodeLateralPorPadrao()
        {
            using var danfe = CriarServico(false, Cenario.OnlineProducao);
            danfe.Gerar();

            Assert.False(danfe.Leiaute.ItensEmDuasLinhas);
            Assert.Equal(PosicaoQrCode.Lateral, danfe.Leiaute.PosicaoQrCodeEfetiva);

            using var centralizado = CriarServico(false, Cenario.OnlineProducao);
            centralizado.PosicaoQrCode = PosicaoQrCode.Centralizado;
            centralizado.Gerar();

            Assert.Equal(PosicaoQrCode.Centralizado, centralizado.Leiaute.PosicaoQrCodeEfetiva);
            Assert.True(centralizado.AlturaPagina > danfe.AlturaPagina);
        }

        [WindowsFact]
        public void Gerar_NFCeResumida_DeveSerMenorQueACompleta()
        {
            using var completa = CriarServico(true, Cenario.OnlineProducao);
            completa.Gerar();

            using var resumida = CriarServico(true, Cenario.OnlineProducao);
            resumida.ExibirDetalheItens = false;
            resumida.Gerar();

            Assert.True(resumida.AlturaPagina < completa.AlturaPagina);
        }

        [WindowsFact]
        public void Gerar_SimplificadoTipo2Resumido_DeveLancarVipException()
        {
            using var danfe = CriarServico(false, Cenario.OnlineProducao);
            danfe.ExibirDetalheItens = false;

            Assert.Throws<VipException>(() => danfe.Gerar());
        }

        [WindowsFact]
        public void Gerar_SemMensagemProtocolo_DeveOmitirXMsg()
        {
            using var comMensagem = CriarServico(true, Cenario.OnlineComAlerta);
            comMensagem.Gerar();

            using var semMensagem = CriarServico(true, Cenario.OnlineComAlerta);
            semMensagem.ExibirMensagemProtocolo = false;
            semMensagem.Gerar();

            Assert.True(semMensagem.AlturaPagina < comMensagem.AlturaPagina);
        }

        [WindowsFact]
        public void CriarDeStringXml_NFeProcENFe_DeveGerar()
        {
            var proc = ComProtocolo(CriarNFCe());

            using (var danfe = DanfeBobinaService.CriarDeStringXml(proc.GetXml()))
            {
                Assert.True(danfe.Modelo.PossuiProtocolo);
                Assert.True(danfe.ObterPdfBytes().Length > 0);
            }

            using (var danfe = DanfeBobinaService.CriarDeStringXml(CriarNFCe().GetXml()))
            {
                Assert.False(danfe.Modelo.PossuiProtocolo);
                Assert.True(danfe.ObterPdfBytes().Length > 0);
            }
        }

        [Theory]
        [InlineData(TipoImpressao.NormalRetrato)]
        [InlineData(TipoImpressao.NormalPaisagem)]
        [InlineData(TipoImpressao.Simplificado)]
        public void Modelo55SemTpImp6_DeveLancarVipException(TipoImpressao tipoImpressao)
        {
            var nfe = CriarSimplificadoTipo2();
            nfe.InfNFe.Ide.TipoImpressao = tipoImpressao;

            var ex = Assert.Throws<VipException>(() => new DanfeBobinaService(nfe));
            Assert.Contains("DanfeService", ex.Message);
        }

        [Fact]
        public void SemQrCode_DeveLancarVipException()
        {
            var nfe = CriarNFCe();
            nfe.InfNFeSupl.QrCode = null;

            Assert.Throws<VipException>(() => new DanfeBobinaService(nfe));
        }

        [Fact]
        public void QrCode_DeveGerarMatrizNivelMSemZonaDeSilencio()
        {
            var qr = new BobinaQrCode(UrlQrCode + "35160810873538000245650010000000111504749126|3|2");

            Assert.True(qr.Lado >= 21);
            Assert.Equal(0, (qr.Lado - 21) % 4);

            // Padrão localizador 7x7 no canto superior esquerdo: borda escura, anel claro e centro 3x3 escuro.
            for (int i = 0; i < 7; i++)
            {
                Assert.True(qr.Modulos[0, i]);
                Assert.True(qr.Modulos[6, i]);
                Assert.True(qr.Modulos[i, 0]);
                Assert.True(qr.Modulos[i, 6]);
            }

            Assert.False(qr.Modulos[1, 1]);
            Assert.True(qr.Modulos[3, 3]);
            Assert.False(qr.Modulos[0, 7]);
        }

        [Fact]
        public void Modelo_Offline_DeveSuprimirProtocolo()
        {
            var nfe = CriarNFCe();
            nfe.InfNFe.Ide.TipoEmissao = TipoEmissao.OffLine;
            var proc = ComProtocolo(nfe);

            var model = BobinaViewModel.Criar(proc.NFe, proc.ProtNFe.InfProt);

            Assert.True(model.ContingenciaOffline);
            Assert.False(model.PossuiProtocolo);
        }

        [Fact]
        public void Modelo_Online_DeveTrazerProtocoloEXMsg()
        {
            var proc = ComProtocolo(CriarNFCe(), "Rejeicao contornada: alerta de teste");

            var model = BobinaViewModel.Criar(proc.NFe, proc.ProtNFe.InfProt);

            Assert.Equal("135160000000001", model.Protocolo);
            Assert.Equal(new DateTime(2016, 8, 1, 10, 0, 5), model.DataAutorizacao);
            Assert.Equal("Rejeicao contornada: alerta de teste", model.MensagemSefaz);
            Assert.True(model.Homologacao);
            Assert.Equal("CONSUMIDOR CNPJ:", model.ConsumidorRotulo);
            Assert.Equal("27.076.697/0001-30", model.ConsumidorDocumento);
            Assert.Equal("FISCO TESTE", model.InformacoesFisco);
            Assert.Equal("OBS TESTE", model.InformacoesComplementares);
        }

        [Fact]
        public void Modelo_InformacoesComPontoEVirgula_DeveQuebrarLinhaComoNoA4()
        {
            var nfe = CriarNFCe();
            nfe.InfNFe.InformacaoAdicional.InformacaoComplementar = "PEDIDO 123;ENTREGA AMANHA";
            nfe.InfNFe.InformacaoAdicional.InformacaoFisco = "FISCO 1;FISCO 2";

            var model = BobinaViewModel.Criar(nfe, null);

            Assert.Equal(new[] {"PEDIDO 123", "ENTREGA AMANHA"}, model.InformacoesComplementares.Split((char) 10));
            Assert.Equal(new[] {"FISCO 1", "FISCO 2"}, model.InformacoesFisco.Split((char) 10));
        }

        [Fact]
        public void Modelo_SemDestinatario_DeveImprimirConsumidorNaoIdentificado()
        {
            var nfe = CriarNFCe();
            var dest = nfe.InfNFe.Destinatario;
            dest.CNPJ = null;
            dest.Nome = null;
            dest.Endereco = null;

            var model = BobinaViewModel.Criar(nfe, null);

            Assert.Equal("CONSUMIDOR NÃO IDENTIFICADO", model.ConsumidorRotulo);
            Assert.Null(model.ConsumidorDocumento);
        }

        [Fact]
        public void Modelo_SimplificadoTipo2_DeveTrazerTotaisIbsCbs()
        {
            var model = BobinaViewModel.Criar(CriarSimplificadoTipo2(), null);

            Assert.False(model.Nfce);
            Assert.True(model.PossuiIbsCbs);
            Assert.Equal(0.9M, model.ValorCbs);
            Assert.Equal(0.1M, model.ValorIbs);
        }

        #region Helpers

        private static DanfeBobinaService CriarServico(bool nfce, Cenario cenario)
        {
            var nfe = nfce ? CriarNFCe() : CriarSimplificadoTipo2();
            var ide = nfe.InfNFe.Ide;

            ide.TpAmb = cenario == Cenario.OnlineProducao ? TipoAmbiente.Producao : TipoAmbiente.Homologacao;

            switch (cenario)
            {
                case Cenario.Offline:
                case Cenario.OfflineViaEstabelecimento:
                    ide.TipoEmissao = TipoEmissao.OffLine;
                    return new DanfeBobinaService(nfe) {ViaEstabelecimento = cenario == Cenario.OfflineViaEstabelecimento};
                case Cenario.SemProtocolo:
                    return new DanfeBobinaService(nfe);
                case Cenario.OnlineComAlerta:
                    return new DanfeBobinaService(ComProtocolo(nfe, "Autorizado com alerta: mensagem de teste da SEFAZ"));
                default:
                    return new DanfeBobinaService(ComProtocolo(nfe));
            }
        }

        private static NFeDoc CriarNFCe()
        {
            var nfe = NFeDoc.Load(LerGolden("nfce-modelo65.xml"));
            DefinirQrCode(nfe);
            return nfe;
        }

        private static NFeDoc CriarSimplificadoTipo2()
        {
            var nfe = NFeDoc.Load(LerGolden("nfe-modelo55.xml"));
            nfe.InfNFe.Ide.TipoImpressao = TipoImpressao.SimplificadoTipo2;
            DefinirQrCode(nfe);
            return nfe;
        }

        private static void DefinirQrCode(NFeDoc nfe)
        {
            nfe.InfNFeSupl ??= new infNFeSupl();
            nfe.InfNFeSupl.QrCode = $"{UrlQrCode}{nfe.InfNFe.Id.Substring(3)}|3|2";
            nfe.InfNFeSupl.UrlChave = UrlChave;
        }

        private static NFeProc ComProtocolo(NFeDoc nfe, string xMsg = null) => new NFeProc
        {
            NFe = nfe,
            ProtNFe = new NFeProtNFe
            {
                InfProt = new NFeInfProt
                {
                    ChNFe = nfe.InfNFe.Id.Substring(3),
                    NProt = "135160000000001",
                    DhRecbto = new DateTimeOffset(2016, 8, 1, 10, 0, 5, TimeSpan.FromHours(-3)),
                    CStat = string.IsNullOrEmpty(xMsg) ? 100 : 150,
                    Motivo = "Autorizado o uso da NF-e",
                    XMsg = xMsg
                }
            }
        };

        private static string LerGolden(string arquivo) => File.ReadAllText(Path.Combine(DiretorioGolden, arquivo));

        #endregion
    }
}