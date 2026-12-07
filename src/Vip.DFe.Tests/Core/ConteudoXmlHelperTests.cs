using System;
using System.IO;
using System.Linq;
using Vip.DFe.Enum;
using Vip.DFe.Helpers;
using Vip.DFe.Shared.Enum;
using Vip.DFe.Tests.Serializer;
using Xunit;

namespace Vip.DFe.Tests.Core
{
    /// <summary>
    ///     Issue #29: o XML gerado só pode conter caracteres da faixa do TString (U+0020 a U+00FF).
    /// </summary>
    public class ConteudoXmlHelperTests
    {
        private static string Texto(params int[] codigos) => new string(codigos.Select(c => (char) c).ToArray());

        [Fact]
        public void Limpar_CadaCaractereDaFaixaValida_NaoAlteraEDevolveAMesmaInstancia()
        {
            for (var codigo = 0x20; codigo <= 0xFF; codigo++)
            {
                var texto = "A" + (char) codigo + "B";

                var resultado = ConteudoXmlHelper.Limpar(texto);

                Assert.Same(texto, resultado);
            }
        }

        [Fact]
        public void Limpar_TextoComTodaAFaixaValida_DevolveAMesmaInstancia()
        {
            var texto = new string(Enumerable.Range(0x20, 0xFF - 0x20 + 1).Select(c => (char) c).ToArray());

            Assert.Same(texto, ConteudoXmlHelper.Limpar(texto));
        }

        [Fact]
        public void Limpar_EspacosDuplosENasBordas_NaoApara()
        {
            const string texto = "  FILTRO  DE   LINHA  ";

            Assert.Same(texto, ConteudoXmlHelper.Limpar(texto));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Limpar_NuloOuVazio_DevolveOMesmoValor(string texto)
        {
            Assert.Same(texto, ConteudoXmlHelper.Limpar(texto));
        }

        [Theory]
        [InlineData(0x2010)]
        [InlineData(0x2011)]
        [InlineData(0x2012)]
        [InlineData(0x2013)]
        [InlineData(0x2014)]
        [InlineData(0x2015)]
        [InlineData(0x2043)]
        [InlineData(0x2212)]
        [InlineData(0x2022)]
        [InlineData(0xFE58)]
        [InlineData(0xFE63)]
        [InlineData(0xFF0D)]
        public void Limpar_TracosESinalDeMenos_TrocaPorHifen(int codigo)
        {
            Assert.Equal("A - B", ConteudoXmlHelper.Limpar("A " + (char) codigo + " B"));
        }

        [Theory]
        [InlineData(0x201C, "\"")]
        [InlineData(0x201D, "\"")]
        [InlineData(0x201E, "\"")]
        [InlineData(0x2018, "'")]
        [InlineData(0x2019, "'")]
        [InlineData(0x201A, "'")]
        [InlineData(0x2026, "...")]
        public void Limpar_AspasCurvasEReticencias_TrocaPeloEquivalenteSimples(int codigo, string esperado)
        {
            Assert.Equal("A" + esperado + "B", ConteudoXmlHelper.Limpar("A" + (char) codigo + "B"));
        }

        [Theory]
        [InlineData(0x00)]
        [InlineData(0x09)]
        [InlineData(0x0A)]
        [InlineData(0x0D)]
        [InlineData(0x1F)]
        public void Limpar_CaractereDeControle_TrocaPorEspaco(int codigo)
        {
            Assert.Equal("A B", ConteudoXmlHelper.Limpar("A" + (char) codigo + "B"));
        }

        [Fact]
        public void Limpar_QuebraDeLinhaWindows_ViraDoisEspacos()
        {
            Assert.Equal("LINHA 1  LINHA 2", ConteudoXmlHelper.Limpar("LINHA 1" + Texto(0x0D, 0x0A) + "LINHA 2"));
        }

        [Theory]
        [InlineData(0x0100)] // Ā
        [InlineData(0x20AC)] // euro
        [InlineData(0x4E2D)] // ideograma
        [InlineData(0x2122)] // marca registrada (TM)
        public void Limpar_CaractereAcimaDaFaixaSemEquivalente_Remove(int codigo)
        {
            Assert.Equal("AB", ConteudoXmlHelper.Limpar("A" + (char) codigo + "B"));
        }

        [Fact]
        public void Limpar_Emoji_RemoveOParSubstituto()
        {
            Assert.Equal("OK", ConteudoXmlHelper.Limpar("O" + Texto(0xD83D, 0xDE00) + "K"));
        }

        [Fact]
        public void Limpar_TextoMisto_PreservaOsValidosETrocaOsDemais()
        {
            var texto = "Ação " + Texto(0x201C) + "Especial" + Texto(0x201D) + " " + Texto(0x2013) + " 10" + Texto(0x2026);

            Assert.Equal("Ação \"Especial\" - 10...", ConteudoXmlHelper.Limpar(texto));
        }

        /// <summary>
        ///     Caso da origem (vipsolucoes/viperp#940): xProd com meia-risca e destinatário com aspas curvas devem
        ///     gerar XML válido no XSD. Produção, porque em homologação o xProd do item 1 e o xNome do destinatário são
        ///     mascarados.
        /// </summary>
        [Fact]
        [Obsolete("Obsolete")]
        public void NFe_XProdComMeiaRiscaEDestinatarioComAspasCurvas_DeveSerValidaNoXsd()
        {
            var nfe = SerializerTestHelper.CarregarNFeModelo();
            nfe.InfNFe.Ide.TpAmb = TipoAmbiente.Producao;
            nfe.InfNFe.Detalhe[0].Produto.XProd = "FILTRO DE LINHA C/ 4 TOMADAS " + Texto(0x2013) + " F.C";
            nfe.InfNFe.Destinatario.Nome = "COMERCIO " + Texto(0x201C) + "BOA VISTA" + Texto(0x201D) + " LTDA";

            using var cert = NFeValidacaoXsdTests.CriarCertificadoAutoassinado();
            nfe.Assinar(cert, SaveOptions.DisableFormatting);
            var xml = nfe.GetXml();

            SchemaHelper.ValidarXml(xml, Path.Combine(SerializerTestHelper.CaminhoBase, "schemas", "nfe_v4.00.xsd"), out var erros, out _);

            Assert.True(erros.Length == 0, string.Join(Environment.NewLine, erros));
            Assert.Contains("<xProd>FILTRO DE LINHA C/ 4 TOMADAS - F.C</xProd>", xml);
            Assert.Contains("<xNome>COMERCIO \"BOA VISTA\" LTDA</xNome>", xml);
            Assert.True(nfe.ValidarAssinatura());
        }
    }
}