namespace Vip.DFe.NFe.Enum
{
    /// <summary>
    ///     Tipos de Manifestação do Destinatário (NT 2020.001). Cada valor corresponde a um <see cref="NFeTipoEvento" />.
    /// </summary>
    public enum NFeTipoManifestacao
    {
        /// <summary>
        ///     210200 - Confirmação da Operação
        /// </summary>
        ConfirmacaoOperacao,

        /// <summary>
        ///     210210 - Ciência da Operação
        /// </summary>
        CienciaOperacao,

        /// <summary>
        ///     210220 - Desconhecimento da Operação
        /// </summary>
        DesconhecimentoOperacao,

        /// <summary>
        ///     210240 - Operação não Realizada (exige justificativa)
        /// </summary>
        OperacaoNaoRealizada
    }
}