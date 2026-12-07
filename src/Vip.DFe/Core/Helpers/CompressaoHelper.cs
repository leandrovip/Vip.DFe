using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Vip.DFe.Helpers
{
    /// <summary>
    ///     Compactação GZip + Base64 usada nos documentos da Distribuição DF-e (tag docZip).
    /// </summary>
    internal static class CompressaoHelper
    {
        /// <summary>
        ///     Converte o Base64 e descompacta o GZip, retornando o texto em UTF-8.
        /// </summary>
        public static string DescompactarGZipBase64(string conteudoBase64)
        {
            var bytes = Convert.FromBase64String(conteudoBase64);
            using (var entrada = new MemoryStream(bytes))
            using (var gzip = new GZipStream(entrada, CompressionMode.Decompress))
            using (var saida = new MemoryStream())
            {
                gzip.CopyTo(saida);
                return Encoding.UTF8.GetString(saida.ToArray());
            }
        }

        /// <summary>
        ///     Compacta o texto (UTF-8) em GZip e converte para Base64.
        /// </summary>
        public static string CompactarGZipBase64(string texto)
        {
            var bytes = Encoding.UTF8.GetBytes(texto);
            using (var saida = new MemoryStream())
            {
                using (var gzip = new GZipStream(saida, CompressionMode.Compress, true))
                    gzip.Write(bytes, 0, bytes.Length);

                return Convert.ToBase64String(saida.ToArray());
            }
        }
    }
}