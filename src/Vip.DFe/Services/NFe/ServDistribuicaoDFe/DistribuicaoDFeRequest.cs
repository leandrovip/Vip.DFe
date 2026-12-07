using System.ServiceModel;
using System.Xml;

namespace Vip.DFe.NFe.ServDistribuicaoDFe
{
    /// <summary>
    ///     Envelope da Distribuição DF-e. Diferente dos demais serviços, o WSDL do Ambiente Nacional usa o elemento
    ///     wrapper (nfeDistDFeInteresse) contendo nfeDadosMsg, por isso não herda de RequestBase.
    /// </summary>
    [MessageContract(WrapperName = "nfeDistDFeInteresse", WrapperNamespace = Namespace, IsWrapped = true)]
    public class DistribuicaoDFeRequest
    {
        internal const string Namespace = "http://www.portalfiscal.inf.br/nfe/wsdl/NFeDistribuicaoDFe";

        #region Constructor

        public DistribuicaoDFeRequest() { }

        public DistribuicaoDFeRequest(XmlNode mensagem)
        {
            Mensagem = mensagem;
        }

        #endregion

        [MessageBodyMember(Name = "nfeDadosMsg", Namespace = Namespace, Order = 0)]
        public XmlNode Mensagem;
    }
}