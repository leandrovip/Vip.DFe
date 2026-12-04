using System;
using Vip.DFe.Graphics;

namespace Vip.DFe.Danfe.Bobina
{
    /// <summary>
    ///     Trecho de texto com fonte própria, usado para compor linhas com rótulo em negrito e valor normal.
    /// </summary>
    internal class TrechoTexto
    {
        #region Constructors

        public TrechoTexto(string texto, Fonte fonte, bool quebravel = true)
        {
            Texto = texto ?? string.Empty;
            Fonte = fonte ?? throw new ArgumentNullException(nameof(fonte));
            Quebravel = quebravel;
        }

        #endregion

        #region Properties

        public string Texto { get; }
        public Fonte Fonte { get; }

        /// <summary>
        ///     <c>false</c> mantém o trecho inteiro na mesma linha (ex.: data e hora).
        /// </summary>
        public bool Quebravel { get; }

        #endregion
    }
}