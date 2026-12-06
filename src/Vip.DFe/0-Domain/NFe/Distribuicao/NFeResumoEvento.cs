using System;
using System.ComponentModel;
using Vip.DFe.Attributes;
using Vip.DFe.Document;
using Vip.DFe.Enum;
using Vip.DFe.Extensions;
using Vip.DFe.Serializer;
using Vip.DFe.Shared.Enum;

namespace Vip.DFe.NFe.Distribuicao
{
    /// <summary>
    ///     resEvento - Resumo de evento da NF-e gerado pelo Ambiente Nacional (Distribuição DF-e, resEvento_v1.01.xsd).
    /// </summary>
    [DFeRoot("resEvento", Namespace = "http://www.portalfiscal.inf.br/nfe")]
    public sealed class NFeResumoEvento : DFeDocument<NFeResumoEvento>, INotifyPropertyChanged
    {
        #region Events

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Properties

        /// <summary>
        ///     Versão do leiaute do resumo (ex.: "1.01").
        /// </summary>
        [DFeAttribute(TipoCampo.Str, "versao", Min = 1, Max = 4, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string Versao { get; set; }

        /// <summary>
        ///     Código do órgão de recepção do evento (91 para o Ambiente Nacional)
        /// </summary>
        [DFeElement(TipoCampo.Enum, "cOrgao", Min = 2, Max = 2, Ocorrencia = Ocorrencia.Obrigatoria)]
        public CodigoUF COrgao { get; set; }

        /// <summary>
        ///     CNPJ do emitente
        /// </summary>
        [DFeElement(TipoCampo.StrAlfaNumFill, "CNPJ", Min = 14, Max = 14, Ocorrencia = Ocorrencia.NaoObrigatoria)]
        public string CNPJ { get; set; }

        /// <summary>
        ///     CPF do emitente
        /// </summary>
        [DFeElement(TipoCampo.StrNumberFill, "CPF", Min = 11, Max = 11, Ocorrencia = Ocorrencia.NaoObrigatoria)]
        public string CPF { get; set; }

        /// <summary>
        ///     Chave de acesso da NF-e
        /// </summary>
        [DFeElement(TipoCampo.StrAlfaNumFill, "chNFe", Min = 44, Max = 44, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string Chave { get; set; }

        /// <summary>
        ///     Data e hora do evento
        /// </summary>
        [DFeElement(TipoCampo.DatHorTz, "dhEvento", Min = 19, Max = 19, Ocorrencia = Ocorrencia.Obrigatoria)]
        public DateTimeOffset DhEvento { get; set; }

        /// <summary>
        ///     Tipo do evento (6 dígitos). Mantido como texto para nunca falhar com eventos desconhecidos.
        /// </summary>
        [DFeElement(TipoCampo.Str, "tpEvento", Min = 6, Max = 6, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string TpEvento { get; set; }

        /// <summary>
        ///     Sequencial do evento
        /// </summary>
        [DFeElement(TipoCampo.Int, "nSeqEvento", Min = 1, Max = 2, Ocorrencia = Ocorrencia.Obrigatoria)]
        public int NSeqEvento { get; set; }

        /// <summary>
        ///     Descrição do evento
        /// </summary>
        [DFeElement(TipoCampo.Str, "xEvento", Min = 5, Max = 60, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string XEvento { get; set; }

        /// <summary>
        ///     Data e hora de autorização do evento
        /// </summary>
        [DFeElement(TipoCampo.DatHorTz, "dhRecbto", Min = 19, Max = 19, Ocorrencia = Ocorrencia.Obrigatoria)]
        public DateTimeOffset DhRecbto { get; set; }

        /// <summary>
        ///     Número do protocolo do evento
        /// </summary>
        [DFeElement(TipoCampo.StrNumber, "nProt", Min = 15, Max = 15, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string NProt { get; set; }

        #endregion

        #region Methods

        private bool ShouldSerializeCNPJ() => CNPJ.IsNotNullOrEmpty();

        private bool ShouldSerializeCPF() => CPF.IsNotNullOrEmpty();

        #endregion
    }
}