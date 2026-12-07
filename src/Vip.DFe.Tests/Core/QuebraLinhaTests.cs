using System.Linq;
using Vip.DFe.Extensions;
using Vip.DFe.Tests.Serializer;
using Xunit;

namespace Vip.DFe.Tests.Core
{
    /// <summary>
    ///     Quebra de linha nos campos de texto livre (infCpl, infAdFisco, infAdProd, xCorrecao): cada quebra vira um único
    ///     ';'.
    /// </summary>
    public class QuebraLinhaTests
    {
        private static readonly string Crlf = Texto(13, 10);
        private static readonly string Cr = Texto(13);
        private static readonly string Lf = Texto(10);

        private static string Texto(params int[] codigos) => new string(codigos.Select(c => (char) c).ToArray());

        [Fact]
        public void RemoveBreakline_QuebraWindows_ViraUmUnicoPontoEVirgula()
        {
            Assert.Equal("LINHA 1;LINHA 2", ("LINHA 1" + Crlf + "LINHA 2").RemoveBreakline());
        }

        [Fact]
        public void RemoveBreakline_CrOuLfSozinhos_ViramPontoEVirgula()
        {
            Assert.Equal("A;B;C", ("A" + Lf + "B" + Cr + "C").RemoveBreakline());
        }

        [Fact]
        public void RemoveBreakline_LinhaEmBranco_PreservaDuasQuebras()
        {
            Assert.Equal("A;;B", ("A" + Crlf + Crlf + "B").RemoveBreakline());
        }

        [Fact]
        public void RemoveBreakline_SemQuebra_NaoAltera()
        {
            Assert.Equal("PEDIDO 123 - ENTREGA AMANHA", "PEDIDO 123 - ENTREGA AMANHA".RemoveBreakline());
        }

        [Fact]
        public void Serializacao_InfCplEInfAdProdComQuebraWindows_GeraPontoEVirgulaUnico()
        {
            var nfe = SerializerTestHelper.CarregarNFeModelo();
            nfe.InfNFe.InformacaoAdicional.InformacaoComplementar = "PEDIDO 123" + Crlf + "ENTREGA AMANHA";
            nfe.InfNFe.Detalhe[0].InfAdProd = "LOTE 10" + Crlf + "VALIDADE 12/2027";

            var xml = nfe.GetXml();

            Assert.Contains("<infCpl>PEDIDO 123;ENTREGA AMANHA</infCpl>", xml);
            Assert.Contains("<infAdProd>LOTE 10;VALIDADE 12/2027</infAdProd>", xml);
        }
    }
}