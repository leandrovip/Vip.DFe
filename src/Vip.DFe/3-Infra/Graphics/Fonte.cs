using System;
using System.Globalization;
using System.Text;
using Vip.DFe.Extensions;
using pcf = org.pdfclown.documents.contents.fonts;

namespace Vip.DFe.Graphics
{
    /// <summary>
    ///     Define uma fonte do PDF Clown e um tamanho.
    /// </summary>
    internal class Fonte
    {
        private float _Tamanho;

        /// <summary>
        ///     Fonte do PDF Clown.
        /// </summary>
        public pcf.Font FonteInterna { get; private set; }

        public Fonte(pcf.Font font, float tamanho)
        {
            FonteInterna = font ?? throw new ArgumentNullException(nameof(font));
            Tamanho = tamanho;
        }

        /// <summary>
        ///     Tamanho da fonte.
        /// </summary>
        public float Tamanho
        {
            get => _Tamanho;
            set
            {
                if (value <= 0) throw new InvalidOperationException("O tamanho deve ser maior que zero.");
                _Tamanho = value;
            }
        }

        /// <summary>
        ///     Mede a largura ocupada por uma string.
        /// </summary>
        /// <param name="str">String</param>
        /// <returns>Largura em mm.</returns>
        public float MedirLarguraTexto(string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            if (NormalizarAcentosNaMedicao) str = RemoverAcentos(str);
            return (float) FonteInterna.GetWidth(str, Tamanho).ToMm();
        }

        /// <summary>
        ///     Mese a largura ocupada por um Char.
        /// </summary>
        /// <param name="c">Char</param>
        /// <returns>Largura em mm.</returns>
        public float MedirLarguraChar(char c) => NormalizarAcentosNaMedicao ? MedirLarguraTexto(c.ToString()) : (float) FonteInterna.GetWidth(c, Tamanho).ToMm();

        /// <summary>
        ///     Mede letras acentuadas pela letra base. O PDF Clown devolve larguras erradas para os acentos das fontes
        ///     padrão (ex.: "ã" menor e "é" maior que o real); nas fontes Helvetica/Times a letra acentuada tem a mesma
        ///     largura da letra base. Desligado por padrão para não alterar o DANFE A4.
        /// </summary>
        public bool NormalizarAcentosNaMedicao { get; set; }

        private static string RemoverAcentos(string str)
        {
            var ascii = true;
            foreach (var c in str)
                if (c > 127)
                {
                    ascii = false;
                    break;
                }

            if (ascii) return str;

            var sb = new StringBuilder(str.Length);
            foreach (var c in str.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                switch (c)
                {
                    case '\u00BA': sb.Append('r'); break;
                    case '\u00AA': sb.Append('r'); break;
                    case '\u00A0': sb.Append(' '); break;
                    default: sb.Append(c); break;
                }
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Medida da altura da linha.
        /// </summary>
        public float AlturaLinha => (float) FonteInterna.GetLineHeight(Tamanho).ToMm();

        public Fonte Clonar() => new Fonte(FonteInterna, Tamanho) {NormalizarAcentosNaMedicao = NormalizarAcentosNaMedicao};
    }
}