using System;
using System.Linq;
using System.Xml.Linq;
using Vip.DFe.Exception;
using Vip.DFe.Extensions;
using Vip.DFe.Helpers;
using Vip.DFe.NFe.Distribuicao;
using Vip.DFe.NFe.Enum;
using Vip.DFe.NFe.Evento;
using Vip.DFe.NFe.NotaFiscal;

namespace Vip.DFe.NFe.ServDistribuicaoDFe
{
    /// <summary>
    ///     Documento (docZip) retornado no lote da Distribuição DF-e, já descompactado (GZip + Base64).
    ///     O tipo é decidido pelo prefixo do atributo schema (resNFe, procNFe, resEvento, procEventoNFe).
    /// </summary>
    public sealed class NFeDocumentoDistribuido
    {
        #region Constructors

        internal NFeDocumentoDistribuido(string nsu, string schema, string conteudoBase64)
        {
            Nsu = nsu;
            Schema = schema;
            Tipo = ObterTipo(schema);

            try
            {
                Xml = CompressaoHelper.DescompactarGZipBase64(conteudoBase64?.Trim())?.TrimStart((char) 0xFEFF);
                LerIdentificacao();
            }
            catch (System.Exception ex)
            {
                Erro = $"Não foi possível ler o documento distribuído (NSU {nsu}): {ex.Message}";
            }
        }

        #endregion

        #region Properties

        /// <summary>
        ///     NSU do documento (atributo NSU do docZip).
        /// </summary>
        public string Nsu { get; }

        /// <summary>
        ///     Identificação do schema do documento (atributo schema do docZip). Ex.: resNFe_v1.01.xsd.
        /// </summary>
        public string Schema { get; }

        /// <summary>
        ///     Tipo do documento, identificado pelo prefixo do schema.
        /// </summary>
        public NFeTipoDocumentoDistribuido Tipo { get; }

        /// <summary>
        ///     XML do documento, descompactado e sem nenhuma alteração (preserva a assinatura).
        /// </summary>
        public string Xml { get; }

        /// <summary>
        ///     Chave de acesso da NF-e (do documento ou do evento).
        /// </summary>
        public string Chave { get; private set; }

        /// <summary>
        ///     Tipo do evento (6 dígitos), para <see cref="NFeTipoDocumentoDistribuido.Evento" /> e
        ///     <see cref="NFeTipoDocumentoDistribuido.ResumoEvento" />. Texto, para nunca falhar com evento desconhecido.
        /// </summary>
        public string TipoEvento { get; private set; }

        /// <summary>
        ///     Sequencial do evento, quando for evento ou resumo de evento.
        /// </summary>
        public int? SequencialEvento { get; private set; }

        /// <summary>
        ///     Preenchido quando o docZip não pôde ser descompactado ou lido. Nesse caso o item é mantido na lista, sem lançar
        ///     exceção.
        /// </summary>
        public string Erro { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        ///     Converte o XML em resumo de NF-e (resNFe).
        /// </summary>
        public NFeResumoNFe ObterResumoNFe()
        {
            ValidarTipo(NFeTipoDocumentoDistribuido.ResumoNFe);
            return NFeResumoNFe.Load(Xml);
        }

        /// <summary>
        ///     Converte o XML em NF-e processada (procNFe).
        /// </summary>
        public NFeProc ObterNFe()
        {
            ValidarTipo(NFeTipoDocumentoDistribuido.NFe);
            return NFeProc.Load(Xml);
        }

        /// <summary>
        ///     Converte o XML em resumo de evento (resEvento).
        /// </summary>
        public NFeResumoEvento ObterResumoEvento()
        {
            ValidarTipo(NFeTipoDocumentoDistribuido.ResumoEvento);
            return NFeResumoEvento.Load(Xml);
        }

        /// <summary>
        ///     Converte o XML em evento processado (procEventoNFe). Lança <see cref="VipException" /> se o tipo do evento
        ///     não existir em <see cref="NFeTipoEvento" />; nesse caso use <see cref="Xml" /> e <see cref="TipoEvento" />.
        /// </summary>
        public NFeProcEvento ObterEvento()
        {
            ValidarTipo(NFeTipoDocumentoDistribuido.Evento);
            Guard.Against<VipException>(!int.TryParse(TipoEvento, out var tipo) || !System.Enum.IsDefined(typeof(NFeTipoEvento), tipo),
                $"O tipo de evento {TipoEvento} não é suportado por NFeTipoEvento. Utilize a propriedade Xml.");
            return NFeProcEvento.Load(Xml);
        }

        private void ValidarTipo(NFeTipoDocumentoDistribuido esperado)
        {
            Guard.Against<VipException>(Erro.IsNotNullOrEmpty(), Erro);
            Guard.Against<VipException>(Tipo != esperado, $"O documento distribuído é do tipo {Tipo} (schema {Schema}), e não {esperado}.");
        }

        private void LerIdentificacao()
        {
            var raiz = XDocument.Parse(Xml).Root;
            if (raiz == null) return;

            string Valor(string nome) => raiz.DescendantsAndSelf().FirstOrDefault(x => x.Name.LocalName == nome)?.Value.TrimVip();

            Chave = Valor("chNFe");
            if (Chave.IsNullOrEmpty())
            {
                var id = raiz.DescendantsAndSelf().FirstOrDefault(x => x.Name.LocalName == "infNFe")?.Attribute("Id")?.Value;
                if (id.IsNotNullOrEmpty() && id.Length >= 47) Chave = id.Substring(3);
            }

            if (Tipo != NFeTipoDocumentoDistribuido.Evento && Tipo != NFeTipoDocumentoDistribuido.ResumoEvento) return;

            TipoEvento = Valor("tpEvento");
            if (int.TryParse(Valor("nSeqEvento"), out var seq)) SequencialEvento = seq;
        }

        private static NFeTipoDocumentoDistribuido ObterTipo(string schema)
        {
            if (schema.IsNullOrEmpty()) return NFeTipoDocumentoDistribuido.Desconhecido;
            if (schema.StartsWith("resNFe", StringComparison.OrdinalIgnoreCase)) return NFeTipoDocumentoDistribuido.ResumoNFe;
            if (schema.StartsWith("procNFe", StringComparison.OrdinalIgnoreCase)) return NFeTipoDocumentoDistribuido.NFe;
            if (schema.StartsWith("resEvento", StringComparison.OrdinalIgnoreCase)) return NFeTipoDocumentoDistribuido.ResumoEvento;
            if (schema.StartsWith("procEventoNFe", StringComparison.OrdinalIgnoreCase)) return NFeTipoDocumentoDistribuido.Evento;
            return NFeTipoDocumentoDistribuido.Desconhecido;
        }

        #endregion
    }
}