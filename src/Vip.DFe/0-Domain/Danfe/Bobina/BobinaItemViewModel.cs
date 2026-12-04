namespace Vip.DFe.Danfe.Bobina
{
    /// <summary>
    ///     Item da divisão II (detalhe de produtos/serviços) do DANFE em bobina.
    /// </summary>
    internal class BobinaItemViewModel
    {
        #region Properties

        public string Codigo { get; set; }
        public string Descricao { get; set; }
        public decimal Quantidade { get; set; }
        public string Unidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal { get; set; }

        #endregion
    }
}