using System;
using System.Collections.Generic;

namespace Vip.DFe.Demo.Models
{
    /// <summary>
    ///     Estado da Distribuição DF-e de um interessado (CNPJ/CPF) em um ambiente. Persistido em
    ///     <c>distribuicao-{cnpj}-{hom|prod}.json</c>, porque a sequência de NSU é por CNPJ e por ambiente.
    /// </summary>
    public class EstadoDistribuicao
    {
        #region Constantes

        public const int LimiteDocumentos = 500;

        #endregion

        #region Propriedades

        public string UltimoNsu { get; set; } = "0";
        public string MaxNsu { get; set; }
        public DateTimeOffset? UltimaConsulta { get; set; }
        public DateTimeOffset? ProximaConsultaPermitida { get; set; }
        public int? UltimoCStat { get; set; }
        public string UltimoMotivo { get; set; }
        public List<DocumentoDistribuidoLinha> Documentos { get; set; } = new List<DocumentoDistribuidoLinha>();

        #endregion
    }
}