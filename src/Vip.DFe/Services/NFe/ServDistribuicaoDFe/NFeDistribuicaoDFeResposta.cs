using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Vip.DFe.Extensions;
using Vip.DFe.NFe.ServDistribuicaoDFe.Domain;
using Vip.DFe.Service;

namespace Vip.DFe.NFe.ServDistribuicaoDFe
{
    /// <summary>
    ///     Resposta da Distribuição DF-e.
    ///     <para>Regras da NT 2014.002 que o consumidor deve respeitar (a biblioteca não bloqueia nem repete chamadas):</para>
    ///     <list type="bullet">
    ///         <item>
    ///             <description>
    ///                 Cada consulta retorna no máximo 50 documentos; continue a partir de <c>UltNSU</c> enquanto
    ///                 <see cref="PossuiMaisDocumentos" />.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 Com cStat 137 (nenhum documento localizado), 656 (consumo indevido) ou quando <c>UltNSU</c>
    ///                 alcançar <c>MaxNSU</c>, aguarde 1 hora antes de nova consulta (<see cref="ProximaConsultaPermitida" />
    ///                 );
    ///                 repetir a consulta dentro da janela reinicia o bloqueio.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 Há limite de 20 consultas por hora por NSU/chave, e a consulta por NSU zero ou muito antigo
    ///                 retorna apenas os documentos dos últimos 90 dias.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>Persistir o último NSU é responsabilidade de quem consome a biblioteca.</description>
    ///         </item>
    ///     </list>
    /// </summary>
    public class NFeDistribuicaoDFeResposta : RespostaBase<NFeDistribuicaoDFeResult>
    {
        #region Constructor

        public NFeDistribuicaoDFeResposta(string xmlEnvio, string xmlRetorno, string envelopeSoap, string respostaWs) : base(xmlEnvio, xmlRetorno, envelopeSoap, respostaWs)
        {
            Documentos = LerDocumentos(xmlRetorno);
        }

        #endregion

        #region Properties

        /// <summary>
        ///     Documentos do lote (docZip), já descompactados.
        /// </summary>
        public IReadOnlyList<NFeDocumentoDistribuido> Documentos { get; }

        /// <summary>
        ///     Há mais documentos a consultar: cStat 138 e último NSU menor que o maior NSU.
        /// </summary>
        public bool PossuiMaisDocumentos => Resultado != null && Resultado.CStat == 138 && ObterNsu(Resultado.UltNSU) < ObterNsu(Resultado.MaxNSU);

        /// <summary>
        ///     O consumidor deve aguardar 1 hora antes de nova consulta: cStat 137 ou 656, ou cStat 138 com último NSU igual ao
        ///     maior NSU.
        /// </summary>
        public bool DeveAguardar => Resultado != null && (Resultado.CStat == 137 || Resultado.CStat == 656 || (Resultado.CStat == 138 && ObterNsu(Resultado.UltNSU) == ObterNsu(Resultado.MaxNSU)));

        /// <summary>
        ///     Momento a partir do qual nova consulta é permitida (dhResp + 1 hora), quando <see cref="DeveAguardar" />.
        /// </summary>
        public DateTimeOffset? ProximaConsultaPermitida => DeveAguardar ? Resultado.DhResp.AddHours(1) : (DateTimeOffset?) null;

        #endregion

        #region Methods

        private static long ObterNsu(string nsu) => long.TryParse(nsu.OnlyNumbers(), out var valor) ? valor : 0;

        private static IReadOnlyList<NFeDocumentoDistribuido> LerDocumentos(string xmlRetorno)
        {
            var lista = new List<NFeDocumentoDistribuido>();
            if (xmlRetorno.IsNullOrEmpty()) return lista;

            var raiz = XDocument.Parse(xmlRetorno).Root;
            if (raiz == null) return lista;

            foreach (var docZip in raiz.DescendantsAndSelf().Where(x => x.Name.LocalName == "docZip"))
            {
                var nsu = docZip.Attribute("NSU")?.Value;
                var schema = docZip.Attribute("schema")?.Value;
                lista.Add(new NFeDocumentoDistribuido(nsu, schema, docZip.Value));
            }

            return lista;
        }

        #endregion
    }
}