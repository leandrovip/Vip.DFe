using System.Linq;
using Vip.DFe.Exception;
using Vip.DFe.NFe;
using Vip.DFe.NFe.Enum;
using Vip.DFe.Shared.Enum;
using Xunit;

namespace Vip.DFe.Tests.NFe
{
    public class NFeConfigWebServiceTests
    {
        [Theory]
        [InlineData(NFeModelo.NFe)]
        [InlineData(NFeModelo.NFCe)]
        public void Configurar_ContingenciaOffLine_UsaAutorizadoraNormal(NFeModelo modelo)
        {
            var config = new NFeService().Configuracoes;
            config.Modelo = modelo;
            config.Ambiente = TipoAmbiente.Homologacao;
            config.Webservices.UF = CodigoUF.SP;

            config.TipoEmissao = TipoEmissao.Normal;
            config.Webservices.Configurar();
            var normal = config.Webservices.Enderecos.Select(e => e.Url).OrderBy(u => u).ToList();

            config.TipoEmissao = TipoEmissao.OffLine;
            config.Webservices.Configurar();
            var offline = config.Webservices.Enderecos.Select(e => e.Url).OrderBy(u => u).ToList();

            Assert.NotEmpty(offline);
            Assert.Equal(normal, offline);
        }

        [Theory]
        [InlineData(TipoAmbiente.Homologacao, CodigoUF.SP, TipoEmissao.Normal, NFeModelo.NFe, "https://hom1.nfe.fazenda.gov.br/NFeDistribuicaoDFe/NFeDistribuicaoDFe.asmx")]
        [InlineData(TipoAmbiente.Producao, CodigoUF.SP, TipoEmissao.Normal, NFeModelo.NFe, "https://www1.nfe.fazenda.gov.br/NFeDistribuicaoDFe/NFeDistribuicaoDFe.asmx")]
        [InlineData(TipoAmbiente.Producao, CodigoUF.MG, TipoEmissao.Normal, NFeModelo.NFe, "https://www1.nfe.fazenda.gov.br/NFeDistribuicaoDFe/NFeDistribuicaoDFe.asmx")]
        [InlineData(TipoAmbiente.Homologacao, CodigoUF.MA, TipoEmissao.SVCRS, NFeModelo.NFe, "https://hom1.nfe.fazenda.gov.br/NFeDistribuicaoDFe/NFeDistribuicaoDFe.asmx")]
        [InlineData(TipoAmbiente.Producao, CodigoUF.SP, TipoEmissao.SVCAN, NFeModelo.NFe, "https://www1.nfe.fazenda.gov.br/NFeDistribuicaoDFe/NFeDistribuicaoDFe.asmx")]
        [InlineData(TipoAmbiente.Producao, CodigoUF.PR, TipoEmissao.Normal, NFeModelo.NFCe, "https://www1.nfe.fazenda.gov.br/NFeDistribuicaoDFe/NFeDistribuicaoDFe.asmx")]
        public void ObterUrlAmbienteNacional_Distribuicao_IndependeDeUfContingenciaEModelo(TipoAmbiente ambiente, CodigoUF uf, TipoEmissao tipoEmissao, NFeModelo modelo, string esperada)
        {
            var config = new NFeService().Configuracoes;
            config.Ambiente = ambiente;
            config.Webservices.UF = uf;
            config.TipoEmissao = tipoEmissao;
            config.Modelo = modelo;
            config.Webservices.Configurar();

            Assert.Equal(esperada, config.Webservices.ObterUrlAmbienteNacional(NFeTipoServico.NFeDistribuicaoDFe));
        }

        [Theory]
        [InlineData(TipoAmbiente.Homologacao, CodigoUF.SP, "https://hom1.nfe.fazenda.gov.br/NFeRecepcaoEvento4/NFeRecepcaoEvento4.asmx")]
        [InlineData(TipoAmbiente.Producao, CodigoUF.RS, "https://www.nfe.fazenda.gov.br/NFeRecepcaoEvento4/NFeRecepcaoEvento4.asmx")]
        public void ObterUrlAmbienteNacional_RecepcaoEvento_NaoColideComEventoDaUf(TipoAmbiente ambiente, CodigoUF uf, string esperada)
        {
            var config = new NFeService().Configuracoes;
            config.Ambiente = ambiente;
            config.Webservices.UF = uf;
            config.Webservices.Configurar();

            Assert.Equal(esperada, config.Webservices.ObterUrlAmbienteNacional(NFeTipoServico.RecepcaoEvento));
        }

        [Fact]
        public void ObterUrlAmbienteNacional_ServicoInexistente_DeveLancarVipException()
        {
            var config = new NFeService().Configuracoes;

            Assert.Throws<VipException>(() => config.Webservices.ObterUrlAmbienteNacional(NFeTipoServico.NFCeUrlQrCode));
        }

        [Fact]
        public void Configurar_SvcAn_UsaAutorizadoraDeContingencia()
        {
            var config = new NFeService().Configuracoes;
            config.Modelo = NFeModelo.NFe;
            config.Ambiente = TipoAmbiente.Homologacao;
            config.Webservices.UF = CodigoUF.SP;
            config.TipoEmissao = TipoEmissao.SVCAN;

            config.Webservices.Configurar();

            Assert.NotEmpty(config.Webservices.Enderecos);
            Assert.All(config.Webservices.Enderecos, e => Assert.Equal("SVC-AN", e.Autorizadora));
        }
    }
}