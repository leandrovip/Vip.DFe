namespace Vip.DFe.Danfe.Enum
{
    /// <summary>
    ///     Posição do QR Code (divisão V) no DANFE em bobina, conforme as figuras 4 e 5 do Manual do DANFE NFC-e e
    ///     5 e 6 da NT 2026.003.
    /// </summary>
    public enum PosicaoQrCode
    {
        /// <summary>
        ///     QR Code à esquerda das informações do consumidor e da identificação (divisões VI e VII).
        /// </summary>
        Lateral,

        /// <summary>
        ///     QR Code centralizado, abaixo das divisões VI e VII.
        /// </summary>
        Centralizado
    }
}