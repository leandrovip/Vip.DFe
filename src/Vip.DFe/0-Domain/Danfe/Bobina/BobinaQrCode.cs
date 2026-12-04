using System;
using QRCoder;
using Vip.DFe.Graphics;

namespace Vip.DFe.Danfe.Bobina
{
    /// <summary>
    ///     QR Code do DANFE NFC-e / Simplificado Tipo 2 desenhado como retângulos vetoriais no PDF.
    ///     Manual do DANFE NFC-e item 4.5: nível de correção M e caracteres UTF-8.
    /// </summary>
    internal class BobinaQrCode
    {
        #region Constructors

        public BobinaQrCode(string conteudo)
        {
            if (string.IsNullOrWhiteSpace(conteudo)) throw new ArgumentException("O conteúdo do QR Code não pode ser vazio.", nameof(conteudo));

            Conteudo = conteudo.Trim();
            Modulos = GerarMatriz(Conteudo);
        }

        #endregion

        #region Properties

        /// <summary>
        ///     Texto codificado (infNFeSupl/qrCode).
        /// </summary>
        public string Conteudo { get; }

        /// <summary>
        ///     Matriz de módulos sem a zona de silêncio: <c>true</c> = módulo escuro.
        /// </summary>
        public bool[,] Modulos { get; }

        /// <summary>
        ///     Quantidade de módulos por lado (sem a zona de silêncio).
        /// </summary>
        public int Lado => Modulos.GetLength(0);

        #endregion

        #region Methods

        /// <summary>
        ///     Gera a matriz de módulos com o QRCoder (nível M, UTF-8) e remove a zona de silêncio que ele inclui.
        /// </summary>
        internal static bool[,] GerarMatriz(string conteudo)
        {
            using var gerador = new QRCodeGenerator();
            using var dados = gerador.CreateQrCode(conteudo, QRCodeGenerator.ECCLevel.M, true);

            var matriz = dados.ModuleMatrix;
            var lado = 21 + 4 * (dados.Version - 1);
            var zona = (matriz.Count - lado) / 2;

            var modulos = new bool[lado, lado];
            for (int linha = 0; linha < lado; linha++)
            for (int coluna = 0; coluna < lado; coluna++)
                modulos[linha, coluna] = matriz[linha + zona][coluna + zona];

            return modulos;
        }

        /// <summary>
        ///     Desenha o QR Code em um quadrado de <paramref name="tamanho" /> mm (zona de silêncio incluída).
        ///     Módulos escuros consecutivos da mesma linha viram um único retângulo.
        /// </summary>
        public void Desenhar(Gfx gfx, float x, float y, float tamanho, float zonaSilencio)
        {
            if (gfx == null) throw new ArgumentNullException(nameof(gfx));

            var modulo = (tamanho - 2 * zonaSilencio) / Lado;
            var x0 = x + zonaSilencio;
            var y0 = y + zonaSilencio;

            // Leve sobreposição vertical evita filetes brancos entre as linhas em alguns visualizadores.
            var altura = modulo * 1.02F;

            for (int linha = 0; linha < Lado; linha++)
            {
                int coluna = 0;
                while (coluna < Lado)
                {
                    if (!Modulos[linha, coluna])
                    {
                        coluna++;
                        continue;
                    }

                    int inicio = coluna;
                    while (coluna < Lado && Modulos[linha, coluna]) coluna++;

                    var alturaLinha = linha == Lado - 1 ? modulo : altura;
                    gfx.DrawRectangle(x0 + inicio * modulo, y0 + linha * modulo, (coluna - inicio) * modulo, alturaLinha);
                }
            }

            gfx.Fill();
        }

        #endregion
    }
}