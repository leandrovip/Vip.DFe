namespace Vip.DFe.Danfe.Enum
{
    /// <summary>
    ///     Largura do papel em bobina usado pelo <see cref="DanfeBobinaService" />.
    /// </summary>
    public enum LarguraBobina
    {
        /// <summary>
        ///     Bobina de 80 mm (área útil padrão de 72 mm).
        /// </summary>
        Mm80,

        /// <summary>
        ///     Bobina de 58 mm (área útil padrão de 48 mm). O detalhe dos itens é impresso em duas linhas e o QR Code é
        ///     sempre centralizado.
        /// </summary>
        Mm58
    }
}