using Vip.DFe.Helpers;
using Xunit;

namespace Vip.DFe.Tests.Core
{
    public class CompressaoHelperTests
    {
        [Fact]
        public void CompactarEDescompactar_DevemSerReversiveis_ComAcentos()
        {
            const string texto = "<resNFe><xNome>Indústria e Comércio Ltda - ção</xNome></resNFe>";

            var base64 = CompressaoHelper.CompactarGZipBase64(texto);

            Assert.Equal(texto, CompressaoHelper.DescompactarGZipBase64(base64));
        }

        [Fact]
        public void Descompactar_ComQuebrasDeLinhaNoBase64_DeveFuncionar()
        {
            var base64 = CompressaoHelper.CompactarGZipBase64(new string('x', 500));
            var comQuebras = base64.Insert(10, "\r\n").Insert(30, "\n");

            Assert.Equal(new string('x', 500), CompressaoHelper.DescompactarGZipBase64(comQuebras));
        }

        [Fact]
        public void Descompactar_ComConteudoInvalido_DeveLancarExcecao()
        {
            Assert.ThrowsAny<System.Exception>(() => CompressaoHelper.DescompactarGZipBase64("isto nao e base64!"));
        }
    }
}