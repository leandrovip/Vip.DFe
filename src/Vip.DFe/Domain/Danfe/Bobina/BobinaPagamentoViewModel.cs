namespace Vip.DFe.Danfe.Bobina
{
    /// <summary>
    ///     Forma de pagamento (tPag) e valor pago (vPag) impressos na divisão III.
    /// </summary>
    internal class BobinaPagamentoViewModel
    {
        #region Constructors

        public BobinaPagamentoViewModel(string descricao, decimal valor)
        {
            Descricao = descricao;
            Valor = valor;
        }

        #endregion

        #region Properties

        public string Descricao { get; }
        public decimal Valor { get; }

        #endregion
    }
}