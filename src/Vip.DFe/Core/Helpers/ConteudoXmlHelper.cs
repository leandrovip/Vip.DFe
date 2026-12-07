using System.Text;

namespace Vip.DFe.Helpers
{
    /// <summary>
    ///     Limpeza do texto gravado no XML para a faixa aceita pelo tipo TString dos schemas (U+0020 a U+00FF).
    /// </summary>
    internal static class ConteudoXmlHelper
    {
        private const int PrimeiroValido = 0x20; // espaço
        private const int UltimoValido = 0xFF;   // ÿ

        /// <summary>
        ///     Troca os caracteres parecidos fora da faixa U+0020–U+00FF pelo equivalente simples (travessões e o sinal de
        ///     menos por '-', aspas curvas por aspas retas, reticências por "..."), transforma caracteres de controle em
        ///     espaço e remove o que ainda sobrar acima de U+00FF.
        ///     <para>
        ///         Texto válido não muda: quando todos os caracteres já estão na faixa, devolve a mesma instância, sem alocar.
        ///         A função não apara nem junta espaços.
        ///     </para>
        /// </summary>
        /// <param name="texto">Texto a gravar no XML.</param>
        /// <returns>O próprio texto, se já for válido, ou o texto limpo.</returns>
        public static string Limpar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;

            var inicio = 0;
            while (inicio < texto.Length && EhValido(texto[inicio])) inicio++;
            if (inicio == texto.Length) return texto;

            var resultado = new StringBuilder(texto.Length + 8);
            resultado.Append(texto, 0, inicio);

            for (var i = inicio; i < texto.Length; i++)
            {
                var caractere = texto[i];

                if (EhValido(caractere))
                    resultado.Append(caractere);
                else if (caractere < PrimeiroValido)
                    resultado.Append(' ');
                else
                    resultado.Append(Substituto(caractere));
            }

            return resultado.ToString();
        }

        /// <summary>
        ///     Equivalente simples de um caractere acima de U+00FF; vazio quando ele deve ser removido.
        /// </summary>
        private static string Substituto(char caractere)
        {
            switch ((int) caractere)
            {
                case 0x2010: // hífen
                case 0x2011: // hífen inseparável
                case 0x2012: // traço numérico
                case 0x2013: // meia-risca (travessão curto)
                case 0x2014: // travessão
                case 0x2015: // barra horizontal
                case 0x2043: // marcador hífen
                case 0x2212: // sinal de menos
                case 0x2022: // marcador (bullet)
                case 0xFE58: // travessão pequeno
                case 0xFE63: // hífen-menos pequeno
                case 0xFF0D: // hífen-menos de largura total
                    return "-";
                case 0x201C: // aspas duplas de abertura
                case 0x201D: // aspas duplas de fechamento
                case 0x201E: // aspas duplas baixas
                    return "\"";
                case 0x2018: // aspas simples de abertura
                case 0x2019: // aspas simples de fechamento (apóstrofo curvo)
                case 0x201A: // aspas simples baixas
                    return "'";
                case 0x2026: // reticências
                    return "...";
                default:
                    return string.Empty;
            }
        }

        private static bool EhValido(char caractere) => caractere >= PrimeiroValido && caractere <= UltimoValido;
    }
}