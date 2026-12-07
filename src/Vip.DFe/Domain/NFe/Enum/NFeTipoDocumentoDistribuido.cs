namespace Vip.DFe.NFe.Enum
{
    /// <summary>
    ///     Tipo do documento retornado no lote da Distribuição DF-e (identificado pelo atributo schema do docZip).
    /// </summary>
    public enum NFeTipoDocumentoDistribuido
    {
        /// <summary>
        ///     Schema não reconhecido.
        /// </summary>
        Desconhecido,

        /// <summary>
        ///     resNFe - resumo da NF-e.
        /// </summary>
        ResumoNFe,

        /// <summary>
        ///     procNFe - NF-e completa com protocolo.
        /// </summary>
        NFe,

        /// <summary>
        ///     resEvento - resumo de evento.
        /// </summary>
        ResumoEvento,

        /// <summary>
        ///     procEventoNFe - evento completo com protocolo.
        /// </summary>
        Evento
    }
}
