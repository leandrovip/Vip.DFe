using System;
using Newtonsoft.Json;
using Vip.DFe.NFe.Enum;

namespace Vip.DFe.Demo.Models
{
    /// <summary>
    ///     Linha do grid da Distribuição DF-e (um documento recebido, já resumido para exibição).
    /// </summary>
    public class DocumentoDistribuidoLinha
    {
        #region Exibição

        public string Nsu { get; set; }
        public string Tipo { get; set; }
        public string Emitente { get; set; }
        public string CnpjEmitente { get; set; }
        public string Chave { get; set; }
        public DateTime? Emissao { get; set; }
        public decimal? Valor { get; set; }
        public string Situacao { get; set; }
        public string Manifestacao { get; set; }

        #endregion

        #region Controle

        public NFeTipoDocumentoDistribuido TipoDocumento { get; set; }
        public NFeSituacaoResumoNFe? SituacaoNFe { get; set; }
        public NFeTipoManifestacao? TipoManifestacao { get; set; }
        public string TipoEvento { get; set; }
        public int? SequencialEvento { get; set; }
        public string DescricaoEvento { get; set; }
        public bool Cancelada { get; set; }
        public string Erro { get; set; }
        public string Schema { get; set; }
        public string Xml { get; set; }
        public string CaminhoArquivo { get; set; }

        #endregion

        #region Métodos Públicos

        /// <summary>
        ///     Resumo ou NF-e completa, com chave válida: aceita manifestação do destinatário.
        /// </summary>
        [JsonIgnore]
        public bool PermiteManifestacao => string.IsNullOrEmpty(Erro) &&
                                           !string.IsNullOrEmpty(Chave) && Chave.Length == 44 &&
                                           (TipoDocumento == NFeTipoDocumentoDistribuido.ResumoNFe || TipoDocumento == NFeTipoDocumentoDistribuido.NFe);

        [JsonIgnore] public bool EhEvento => TipoDocumento == NFeTipoDocumentoDistribuido.Evento || TipoDocumento == NFeTipoDocumentoDistribuido.ResumoEvento;

        [JsonIgnore] public long NsuNumerico => long.TryParse(Nsu, out var valor) ? valor : 0;

        #endregion
    }
}