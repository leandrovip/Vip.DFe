using System;
using System.ComponentModel;
using Vip.DFe.Attributes;
using Vip.DFe.Document;
using Vip.DFe.Enum;
using Vip.DFe.Serializer;
using Vip.DFe.Shared.Enum;

namespace Vip.DFe.NFe.ServDistribuicaoDFe.Domain
{
    /// <summary>
    ///     retDistDFeInt - Cabeçalho do retorno da Distribuição DF-e (retDistDFeInt_v1.01.xsd).
    ///     <para>
    ///         O lote (loteDistDFeInt/docZip) não é mapeado aqui, porque o serializer não suporta texto de elemento com
    ///         atributos; ele é lido pela <see cref="NFeDistribuicaoDFeResposta" /> (propriedade Documentos).
    ///     </para>
    /// </summary>
    [DFeRoot("retDistDFeInt", Namespace = "http://www.portalfiscal.inf.br/nfe")]
    public class NFeDistribuicaoDFeResult : DFeDocument<NFeDistribuicaoDFeResult>, INotifyPropertyChanged
    {
        #region Events

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Properties

        /// <summary>
        ///     Versão do leiaute (1.01). Mantido como texto: o valor não faz parte de <c>NFeVersao</c>.
        /// </summary>
        [DFeAttribute(TipoCampo.Str, "versao", Min = 1, Max = 4, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string Versao { get; set; }

        /// <summary>
        ///     Identificação do ambiente
        /// </summary>
        [DFeElement(TipoCampo.Enum, "tpAmb", Min = 1, Max = 1, Ocorrencia = Ocorrencia.Obrigatoria)]
        public TipoAmbiente Ambiente { get; set; }

        /// <summary>
        ///     Versão do Web Service NFeDistribuicaoDFe
        /// </summary>
        [DFeElement(TipoCampo.Str, "verAplic", Min = 1, Max = 20, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string VersaoAplicacao { get; set; }

        /// <summary>
        ///     Código do status de processamento da requisição (137 = nenhum documento; 138 = documento localizado;
        ///     656 = consumo indevido)
        /// </summary>
        [DFeElement(TipoCampo.Int, "cStat", Min = 1, Max = 4, Ocorrencia = Ocorrencia.Obrigatoria)]
        public int CStat { get; set; }

        /// <summary>
        ///     Descrição literal do status
        /// </summary>
        [DFeElement(TipoCampo.Str, "xMotivo", Min = 1, Max = 255, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string Motivo { get; set; }

        /// <summary>
        ///     Data e hora de processamento da requisição
        /// </summary>
        [DFeElement(TipoCampo.DatHorTz, "dhResp", Min = 19, Max = 19, Ocorrencia = Ocorrencia.Obrigatoria)]
        public DateTimeOffset DhResp { get; set; }

        /// <summary>
        ///     Último NSU pesquisado no Ambiente Nacional (15 dígitos)
        /// </summary>
        [DFeElement(TipoCampo.Str, "ultNSU", Min = 1, Max = 15, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string UltNSU { get; set; }

        /// <summary>
        ///     Maior NSU existente no Ambiente Nacional para o CNPJ/CPF informado (15 dígitos)
        /// </summary>
        [DFeElement(TipoCampo.Str, "maxNSU", Min = 1, Max = 15, Ocorrencia = Ocorrencia.Obrigatoria)]
        public string MaxNSU { get; set; }

        #endregion
    }
}