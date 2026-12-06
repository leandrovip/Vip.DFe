using System.ComponentModel;
using Vip.DFe.Attributes;

namespace Vip.DFe.NFe.Enum
{
    public enum NFeTipoEvento
    {
        /// <summary>
        ///     110110 - Carta de Correção
        /// </summary>
        [DFeEnum("110110")] [Description("CCe")]
        CartaCorrecao = 110110,

        /// <summary>
        ///     110111 - Cancelamento
        /// </summary>
        [DFeEnum("110111")] [Description("Cancelamento")]
        Cancelamento = 110111,

        /// <summary>
        ///     110112 - Cancelamento Substituição
        /// </summary>
        [DFeEnum("110112")] [Description("Cancelamento-ST")]
        CancelamentoST = 110112,

        /// <summary>
        ///     110113 - EPEC
        /// </summary>
        [DFeEnum("110113")] [Description("EPEC")]
        EPEC = 110113,

        /// <summary>
        ///     210200 - Confirmação da Operação (Manifestação do Destinatário)
        /// </summary>
        [DFeEnum("210200")] [Description("Confirmacao")]
        ConfirmacaoOperacao = 210200,

        /// <summary>
        ///     210210 - Ciência da Operação (Manifestação do Destinatário)
        /// </summary>
        [DFeEnum("210210")] [Description("Ciencia")]
        CienciaOperacao = 210210,

        /// <summary>
        ///     210220 - Desconhecimento da Operação (Manifestação do Destinatário)
        /// </summary>
        [DFeEnum("210220")] [Description("Desconhecimento")]
        DesconhecimentoOperacao = 210220,

        /// <summary>
        ///     210240 - Operação não Realizada (Manifestação do Destinatário)
        /// </summary>
        [DFeEnum("210240")] [Description("OperacaoNaoRealizada")]
        OperacaoNaoRealizada = 210240,
    }
}