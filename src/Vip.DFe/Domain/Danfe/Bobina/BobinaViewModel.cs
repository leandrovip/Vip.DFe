using System;
using System.Collections.Generic;
using System.Text;
using Vip.DFe.Exception;
using Vip.DFe.Helpers;
using Vip.DFe.NFe.Enum;
using Vip.DFe.NFe.NotaFiscal.Pagamento;
using Vip.DFe.NFe.Protocolo;
using Vip.DFe.Shared.Enum;
using NFeNotaFiscal = Vip.DFe.NFe.NotaFiscal.NFe;

namespace Vip.DFe.Danfe.Bobina
{
    /// <summary>
    ///     Dados do DANFE em bobina (DANFE NFC-e e DANFE Simplificado Tipo 2) extraídos do XML e do protocolo de
    ///     autorização, já formatados para impressão.
    /// </summary>
    internal class BobinaViewModel
    {
        #region Constructors

        public BobinaViewModel()
        {
            Itens = new List<BobinaItemViewModel>();
            Pagamentos = new List<BobinaPagamentoViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        ///     <c>true</c> = DANFE NFC-e (modelo 65); <c>false</c> = DANFE Simplificado Tipo 2 (modelo 55, tpImp = 6).
        /// </summary>
        public bool Nfce { get; set; }

        public bool Homologacao { get; set; }

        /// <summary>
        ///     Emissão em contingência off-line (tpEmis = 9).
        /// </summary>
        public bool ContingenciaOffline { get; set; }

        public string EmitenteNome { get; set; }
        public string EmitenteDocumento { get; set; }
        public string EmitenteEndereco { get; set; }

        public List<BobinaItemViewModel> Itens { get; }

        public decimal ValorProdutos { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorFrete { get; set; }
        public decimal ValorSeguro { get; set; }
        public decimal ValorOutros { get; set; }
        public decimal ValorNota { get; set; }
        public decimal ValorTributos { get; set; }

        /// <summary>
        ///     Grupo IBSCBSTot presente no XML (divisão III-A do DANFE Simplificado Tipo 2).
        /// </summary>
        public bool PossuiIbsCbs { get; set; }

        public decimal ValorCbs { get; set; }
        public decimal ValorIbs { get; set; }
        public decimal ValorIs { get; set; }

        public List<BobinaPagamentoViewModel> Pagamentos { get; }
        public decimal ValorTroco { get; set; }

        public string UrlChave { get; set; }
        public string ChaveAcesso { get; set; }
        public string QrCode { get; set; }

        /// <summary>
        ///     Rótulo do consumidor em caixa alta (ex.: "CONSUMIDOR CPF:"), ou "CONSUMIDOR NÃO IDENTIFICADO".
        /// </summary>
        public string ConsumidorRotulo { get; set; }

        public string ConsumidorDocumento { get; set; }
        public string ConsumidorNome { get; set; }
        public string ConsumidorEndereco { get; set; }
        public string EnderecoEntrega { get; set; }

        public long Numero { get; set; }
        public int Serie { get; set; }
        public DateTime DataEmissao { get; set; }

        public string Protocolo { get; set; }
        public DateTime? DataAutorizacao { get; set; }
        public string MensagemSefaz { get; set; }

        public string InformacoesFisco { get; set; }
        public string InformacoesComplementares { get; set; }

        public bool PossuiProtocolo => !string.IsNullOrWhiteSpace(Protocolo);

        #endregion

        #region Methods

        /// <summary>
        ///     Monta o modelo a partir da NF-e/NFC-e e do protocolo (opcional).
        /// </summary>
        /// <exception cref="VipException">NF-e modelo 55 com tpImp diferente de 6 ou documento sem QR Code.</exception>
        public static BobinaViewModel Criar(NFeNotaFiscal nfe, NFeInfProt protocolo)
        {
            if (nfe == null) throw new ArgumentNullException(nameof(nfe));

            var infNFe = nfe.InfNFe;
            var ide = infNFe.Ide;

            Guard.Against<VipException>(ide.Modelo == NFeModelo.NFe && ide.TipoImpressao != TipoImpressao.SimplificadoTipo2,
                "O DANFE em bobina da NF-e modelo 55 só é permitido com tpImp=6 (DANFE Simplificado Tipo 2). Para os demais tipos de impressão use o DanfeService.");

            Guard.Against<VipException>(string.IsNullOrWhiteSpace(nfe.InfNFeSupl?.QrCode),
                "O documento não possui QR Code (infNFeSupl/qrCode). Gere o QR Code (NFe.GerarQrCode) antes de imprimir o DANFE em bobina.");

            var model = new BobinaViewModel
            {
                Nfce = ide.Modelo == NFeModelo.NFCe,
                Homologacao = ide.TpAmb == TipoAmbiente.Homologacao,
                ContingenciaOffline = ide.TipoEmissao == TipoEmissao.OffLine,
                Numero = ide.NumeroNFe,
                Serie = ide.Serie,
                DataEmissao = ide.DhEmi.DateTime,
                QrCode = nfe.InfNFeSupl.QrCode.Trim(),
                UrlChave = nfe.InfNFeSupl.UrlChave?.Trim(),
                ChaveAcesso = string.IsNullOrEmpty(infNFe.Id)
                    ? protocolo?.ChNFe
                    : infNFe.Id.StartsWith("NFe", StringComparison.Ordinal)
                        ? infNFe.Id.Substring(3)
                        : infNFe.Id
            };

            PreencherEmitente(model, nfe);
            PreencherItens(model, nfe);
            PreencherTotais(model, nfe);
            PreencherPagamentos(model, infNFe.Pagamento);
            PreencherConsumidor(model, nfe);

            // Manual do DANFE NFC-e 3.1.7 / NT 2026.003 3.1.8: em contingência o protocolo é suprimido.
            if (protocolo != null && !model.ContingenciaOffline && !string.IsNullOrWhiteSpace(protocolo.NProt))
            {
                model.Protocolo = protocolo.NProt.Trim();
                model.DataAutorizacao = protocolo.DhRecbto.DateTime;
            }

            model.MensagemSefaz = string.IsNullOrWhiteSpace(protocolo?.XMsg) ? null : protocolo.XMsg.Trim();

            var infAdic = infNFe.InformacaoAdicional;
            model.InformacoesFisco = QuebrarLinhas(infAdic?.InformacaoFisco);
            model.InformacoesComplementares = QuebrarLinhas(infAdic?.InformacaoComplementar);

            return model;
        }

        private static void PreencherEmitente(BobinaViewModel model, NFeNotaFiscal nfe)
        {
            var emit = nfe.InfNFe.Emitente;
            model.EmitenteNome = emit.XNome?.Trim();
            model.EmitenteDocumento = !string.IsNullOrWhiteSpace(emit.CNPJ) ? $"CNPJ: {DanfeHelper.FormatarCnpj(emit.CNPJ)}" : $"CPF: {DanfeHelper.FormatarCpf(emit.CPF)}";

            var end = emit.Endereco;
            if (end != null)
                model.EmitenteEndereco = MontarEndereco(end.Logradouro, end.Numero, end.Complemento, end.Bairro, end.Municipio, end.UF, end.CEP);
        }

        private static void PreencherItens(BobinaViewModel model, NFeNotaFiscal nfe)
        {
            foreach (var det in nfe.InfNFe.Detalhe)
            {
                var prod = det.Produto;
                model.Itens.Add(new BobinaItemViewModel
                {
                    Codigo = prod.Codigo?.Trim(),
                    Descricao = prod.XProd?.Trim(),
                    Quantidade = prod.QCom,
                    Unidade = prod.UCom?.Trim(),
                    ValorUnitario = prod.VUnCom,
                    ValorTotal = prod.VProd
                });
            }
        }

        private static void PreencherTotais(BobinaViewModel model, NFeNotaFiscal nfe)
        {
            var total = nfe.InfNFe.Total;
            var icms = total?.IcmsTot;

            if (icms != null)
            {
                model.ValorProdutos = icms.VProd;
                model.ValorDesconto = icms.VDesc;
                model.ValorFrete = icms.VFrete;
                model.ValorSeguro = icms.VSeg;
                model.ValorOutros = icms.VOutro;
                model.ValorNota = icms.VNf;
                model.ValorTributos = icms.VTotTrib;
            }

            var ibsCbs = total?.IbsCbsTot;
            model.ValorCbs = ibsCbs?.Cbs?.VCbs ?? 0;
            model.ValorIbs = ibsCbs?.Ibs?.VIbs ?? 0;
            model.ValorIs = total?.IsTot?.VIS ?? 0;
            model.PossuiIbsCbs = ibsCbs != null || model.ValorIs > 0;
        }

        private static void PreencherPagamentos(BobinaViewModel model, NFePagamento pagamento)
        {
            if (pagamento == null) return;

            foreach (var det in pagamento.DetPag)
                model.Pagamentos.Add(new BobinaPagamentoViewModel(DescricaoPagamento(det), det.VPag));

            model.ValorTroco = pagamento.VTroco;
        }

        private static void PreencherConsumidor(BobinaViewModel model, NFeNotaFiscal nfe)
        {
            var dest = nfe.InfNFe.Destinatario;

            if (!string.IsNullOrWhiteSpace(dest?.CNPJ))
            {
                model.ConsumidorRotulo = "CONSUMIDOR CNPJ:";
                model.ConsumidorDocumento = DanfeHelper.FormatarCnpj(dest.CNPJ);
            }
            else if (!string.IsNullOrWhiteSpace(dest?.CPF))
            {
                model.ConsumidorRotulo = "CONSUMIDOR CPF:";
                model.ConsumidorDocumento = DanfeHelper.FormatarCpf(dest.CPF);
            }
            else if (!string.IsNullOrWhiteSpace(dest?.IdEstrangeiro))
            {
                model.ConsumidorRotulo = "CONSUMIDOR Id. Estrangeiro:";
                model.ConsumidorDocumento = dest.IdEstrangeiro.Trim();
            }

            if (dest != null)
            {
                model.ConsumidorNome = Limpar(dest.Nome);

                var end = dest.Endereco;
                if (end != null && !string.IsNullOrWhiteSpace(end.Logradouro))
                    model.ConsumidorEndereco = MontarEndereco(end.Logradouro, end.Numero, end.Complemento, end.Bairro, end.Municipio, end.UF, end.CEP);
            }

            if (model.ConsumidorRotulo == null && model.ConsumidorNome == null)
                model.ConsumidorRotulo = "CONSUMIDOR NÃO IDENTIFICADO";
            else if (model.ConsumidorRotulo == null)
                model.ConsumidorRotulo = "CONSUMIDOR";

            var entrega = nfe.InfNFe.Entrega;
            if (entrega != null && !string.IsNullOrWhiteSpace(entrega.Logradouro))
                model.EnderecoEntrega = MontarEndereco(entrega.Logradouro, entrega.Numero, entrega.Complemento, entrega.xBairro, entrega.Municipio, entrega.UF, entrega.CEP);
        }

        internal static string DescricaoPagamento(NFeDetPag det)
        {
            if (!string.IsNullOrWhiteSpace(det.XPag)) return det.XPag.Trim();

            switch (det.TPag)
            {
                case MeioPagamento.Dinheiro:                        return "Dinheiro";
                case MeioPagamento.Cheque:                          return "Cheque";
                case MeioPagamento.CartaodeCredito:                 return "Cartão de Crédito";
                case MeioPagamento.CartaodeDebito:                  return "Cartão de Débito";
                case MeioPagamento.CreditoLoja:                     return "Crédito Loja";
                case MeioPagamento.ValeAlimentacao:                 return "Vale Alimentação";
                case MeioPagamento.ValeRefeicao:                    return "Vale Refeição";
                case MeioPagamento.ValePresente:                    return "Vale Presente";
                case MeioPagamento.ValeCombustivel:                 return "Vale Combustível";
                case MeioPagamento.DuplicataMercantil:              return "Duplicata Mercantil";
                case MeioPagamento.BoletoBancario:                  return "Boleto Bancário";
                case MeioPagamento.DepositoBancario:                return "Depósito Bancário";
                case MeioPagamento.PagamentoInstantaneo:            return "PIX";
                case MeioPagamento.TransferenciaBancaria:           return "Transferência Bancária";
                case MeioPagamento.ProgramaFidelidade:              return "Programa de Fidelidade";
                case MeioPagamento.PagamentoInstantaneoEstatico:    return "PIX";
                case MeioPagamento.CreditoEmLoja:                   return "Crédito em Loja";
                case MeioPagamento.PagamentoEletronicoNaoInformado: return "Pagamento Eletrônico";
                case MeioPagamento.PagamentoInstantaneoAutomatico:  return "PIX Automático";
                case MeioPagamento.TefBookTransfer:                 return "TEF";
                case MeioPagamento.SemPagamento:                    return "Sem Pagamento";
                case MeioPagamento.PagamentoPosterior:              return "Pagamento Posterior";
                default:                                            return "Outros";
            }
        }

        private static string MontarEndereco(string logradouro, string numero, string complemento, string bairro, string municipio, string uf, string cep)
        {
            var sb = new StringBuilder(DanfeHelper.FormatarEnderecoLinha1(logradouro, numero, complemento));

            void Anexar(string parte)
            {
                if (string.IsNullOrWhiteSpace(parte)) return;
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(parte.Trim());
            }

            Anexar(bairro);
            Anexar(DanfeHelper.FormatarMunicipioUf(municipio, uf));
            if (!string.IsNullOrWhiteSpace(cep)) Anexar("CEP " + DanfeHelper.FormatarCEP(cep));

            return sb.ToString();
        }

        private static string Limpar(string texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

        /// <summary>
        ///     ';' é a convenção de quebra de linha dos campos de texto livre do XML (o DANFE A4 faz o mesmo).
        /// </summary>
        private static string QuebrarLinhas(string texto) => Limpar(texto)?.Replace(';', (char) 10);

        #endregion
    }
}