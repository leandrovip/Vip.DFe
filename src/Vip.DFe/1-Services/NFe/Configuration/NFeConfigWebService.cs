using System;
using System.Collections.Generic;
using System.Linq;
using Vip.DFe.Exception;
using Vip.DFe.Extensions;
using Vip.DFe.NFe.Enum;
using Vip.DFe.Shared.Enum;

namespace Vip.DFe.NFe.Configuration
{
    public sealed class NFeConfigWebService
    {
        #region Properties

        internal NFeConfig Parent { get; }
        public CodigoUF UF { get; set; }
        public List<NFeEndereco> Enderecos { get; set; }
        public TimeSpan? Timeout { get; set; }
        public int NumeroTentativas { get; set; }
        public int IntervaloTentativas { get; set; }

        #endregion

        #region Constructors

        internal NFeConfigWebService(NFeConfig parent)
        {
            Parent = parent;
            UF = CodigoUF.SP;
            Enderecos = new List<NFeEndereco>();
            Timeout = new TimeSpan(0, 5, 0);
            NumeroTentativas = 3;
            IntervaloTentativas = 1000;
        }

        #endregion

        #region Methods

        public void Configurar()
        {
            var valor = NFeEnderecoCollection.listaAutorizadora.FirstOrDefault(x => x.Item1 == UF.GetDescription() && x.Item4 == Parent.Modelo);
            // Contingência off-line (tpEmis = 9) transmite à autorizadora normal; só as demais contingências usam a SVC.
            var autorizadora = Parent.TipoEmissao != TipoEmissao.Normal && Parent.TipoEmissao != TipoEmissao.OffLine ? valor?.Item3 : valor?.Item2;

            Enderecos = NFeEnderecoCollection.listaEnderecos
                .Where(x => x.Autorizadora == autorizadora &&
                            x.Modelo == Parent.Modelo &&
                            x.Versao == Parent.Versao &&
                            x.Ambiente == Parent.Ambiente)
                .ToList();
        }

        /// <summary>
        ///     Retorna a URL de um serviço do Ambiente Nacional (autorizadora "AN"), independente da UF configurada
        ///     e da contingência. Usa o modelo NF-e, a versão e o ambiente da configuração.
        /// </summary>
        internal string ObterUrlAmbienteNacional(NFeTipoServico tipo)
        {
            var endereco = NFeEnderecoCollection.listaEnderecos.FirstOrDefault(x => x.Autorizadora == "AN" &&
                                                                                    x.Modelo == NFeModelo.NFe &&
                                                                                    x.Versao == Parent.Versao &&
                                                                                    x.Ambiente == Parent.Ambiente &&
                                                                                    x.TipoServico == tipo);
            if (endereco == null) throw new VipException($"Endereço do serviço {tipo} não encontrado no Ambiente Nacional para a versão {Parent.Versao} e ambiente {Parent.Ambiente}.");
            return endereco.Url;
        }

        public string ObterUrlQrCode()
        {
            var endereco = NFeEnderecoCollection.listaEnderecos.FirstOrDefault(x => x.Autorizadora == UF.GetDescription() && x.Modelo == Parent.Modelo && x.Versao == Parent.Versao && x.Ambiente == Parent.Ambiente && x.TipoServico == NFeTipoServico.NFCeUrlQrCode);
            return endereco.IsNull() ? "" : endereco.Url;
        }

        public string ObterUrlQrCode(NFeModelo modelo)
        {
            var endereco = NFeEnderecoCollection.listaEnderecos.FirstOrDefault(x => x.Autorizadora == UF.GetDescription() && x.Modelo == modelo && x.Versao == Parent.Versao && x.Ambiente == Parent.Ambiente && x.TipoServico == NFeTipoServico.NFCeUrlQrCode);
            return endereco.IsNull() ? "" : endereco.Url;
        }

        public string ObterUrlChave(NFeModelo modelo)
        {
            var endereco = NFeEnderecoCollection.listaEnderecos.FirstOrDefault(x => x.Autorizadora == UF.GetDescription() && x.Modelo == modelo && x.Versao == Parent.Versao && x.Ambiente == Parent.Ambiente && x.TipoServico == NFeTipoServico.NFCeUrlChave);
            return endereco.IsNull() ? "" : endereco.Url;
        }

        public string ObterUrlChave()
        {
            var endereco = NFeEnderecoCollection.listaEnderecos.FirstOrDefault(x => x.Autorizadora == UF.GetDescription() && x.Modelo == Parent.Modelo && x.Versao == Parent.Versao && x.Ambiente == Parent.Ambiente && x.TipoServico == NFeTipoServico.NFCeUrlChave);
            return endereco.IsNull() ? "" : endereco.Url;
        }

        #endregion
    }
}