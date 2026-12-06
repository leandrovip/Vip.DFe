using System;
using System.ComponentModel;
using Vip.DFe.Attributes;
using Vip.DFe.Document;
using Vip.DFe.Enum;
using Vip.DFe.Extensions;
using Vip.DFe.NFe.Enum;
using Vip.DFe.Serializer;

namespace Vip.DFe.NFe.Distribuicao
{
    /// <summary>
    ///     resNFe - Resumo da NF-e gerado pelo Ambiente Nacional (Distribuição DF-e, resNFe_v1.01.xsd).
    /// </summary>
    [DFeRoot("resNFe", Namespace = "http://www.portalfiscal.inf.br/nfe")]
    public sealed class NFeResumoNFe : DFeDocument<NFeResumoNFe>, INotifyPropertyChanged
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
        ///     Chave de acesso da NF-e
        /// </summary>
        [DFeElement(TipoCampo.StrAlfaNumFill, "chNFe", Min = 44, Max = 44, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string Chave { get; set; }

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
        ///     Razão social ou nome do emitente
        /// </summary>
        [DFeElement(TipoCampo.Str, "xNome", Min = 2, Max = 60, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string Nome { get; set; }

        /// <summary>
        ///     Inscrição estadual do emitente
        /// </summary>
        [DFeElement(TipoCampo.Str, "IE", Min = 2, Max = 14, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string IE { get; set; }

        /// <summary>
        ///     Data e hora de emissão
        /// </summary>
        [DFeElement(TipoCampo.DatHorTz, "dhEmi", Min = 19, Max = 19, Ocorrencia = Ocorrencia.Obrigatoria)]
        public DateTimeOffset DhEmi { get; set; }

        /// <summary>
        ///     Tipo do documento fiscal (0 - entrada; 1 - saída)
        /// </summary>
        [DFeElement(TipoCampo.Enum, "tpNF", Min = 1, Max = 1, Ocorrencia = Ocorrencia.Obrigatoria)]
        public NFeTipo TpNF { get; set; }

        /// <summary>
        ///     Valor total da NF-e
        /// </summary>
        [DFeElement(TipoCampo.De2, "vNF", Min = 1, Max = 15, Ocorrencia = Ocorrencia.Obrigatoria)]
        public decimal VNF { get; set; }

        /// <summary>
        ///     Digest Value da NF-e processada
        /// </summary>
        [DFeElement(TipoCampo.Str, "digVal", Min = 1, Max = 28, Ocorrencia = Ocorrencia.NaoObrigatoria)]
        public string DigVal { get; set; }

        /// <summary>
        ///     Data e hora de autorização da NF-e
        /// </summary>
        [DFeElement(TipoCampo.DatHorTz, "dhRecbto", Min = 19, Max = 19, Ocorrencia = Ocorrencia.Obrigatoria)]
        public DateTimeOffset DhRecbto { get; set; }

        /// <summary>
        ///     Número do protocolo de status da NF-e
        /// </summary>
        [DFeElement(TipoCampo.StrNumber, "nProt", Min = 15, Max = 15, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string NProt { get; set; }

        /// <summary>
        ///     Situação da NF-e (1 - autorizada; 2 - denegada; 3 - cancelada)
        /// </summary>
        [DFeElement(TipoCampo.Enum, "cSitNFe", Min = 1, Max = 1, Ocorrencia = Ocorrencia.Obrigatoria)]
        public NFeSituacaoResumoNFe CSitNFe { get; set; }

        #endregion

        #region Methods

        private bool ShouldSerializeCNPJ() => CNPJ.IsNotNullOrEmpty();

        private bool ShouldSerializeCPF() => CPF.IsNotNullOrEmpty();

        private bool ShouldSerializeDigVal() => DigVal.IsNotNullOrEmpty();

        #endregion
    }
}