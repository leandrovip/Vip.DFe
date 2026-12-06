namespace Vip.DFe.Demo.Services
{
    /// <summary>
    ///     Resumo de uma rodada de consultas da Distribuição DF-e (uma ou várias chamadas ao Ambiente Nacional).
    /// </summary>
    public class ResultadoConsultaDistribuicao
    {
        #region Propriedades

        public int Consultas { get; set; }
        public int DocumentosRecebidos { get; set; }
        public int CStat { get; set; }
        public string Motivo { get; set; }
        public bool Cancelado { get; set; }
        public bool DeveAguardar { get; set; }
        public bool PossuiMaisDocumentos { get; set; }

        /// <summary>
        ///     138 (documentos localizados) e 137 (nenhum documento) são respostas normais; o resto é rejeição.
        /// </summary>
        public bool Rejeitado => Consultas > 0 && CStat != 137 && CStat != 138;

        #endregion
    }
}