using System.ComponentModel;
using Vip.DFe.Attributes;

namespace Vip.DFe.NFe.Enum
{
    /// <summary>
    ///     cSitNFe - Situação da NF-e no resumo (resNFe) da Distribuição DF-e.
    /// </summary>
    public enum NFeSituacaoResumoNFe
    {
        [DFeEnum("1")] [Description("1 - Uso autorizado")]
        Autorizada = 1,

        [DFeEnum("2")] [Description("2 - Uso denegado")]
        Denegada = 2,

        [DFeEnum("3")] [Description("3 - NF-e cancelada")]
        Cancelada = 3
    }
}