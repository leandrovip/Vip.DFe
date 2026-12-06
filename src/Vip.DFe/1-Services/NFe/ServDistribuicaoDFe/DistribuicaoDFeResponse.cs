using System.ServiceModel;
using System.Xml;

namespace Vip.DFe.NFe.ServDistribuicaoDFe
{
    /// <summary>
    ///     Resposta da Distribuição DF-e (nfeDistDFeInteresseResponse / nfeDistDFeInteresseResult).
    /// </summary>
    [MessageContract(WrapperName = "nfeDistDFeInteresseResponse", WrapperNamespace = DistribuicaoDFeRequest.Namespace, IsWrapped = true)]
    public class DistribuicaoDFeResponse
    {
        [MessageBodyMember(Name = "nfeDistDFeInteresseResult", Namespace = DistribuicaoDFeRequest.Namespace, Order = 0)]
        public XmlNode Mensagem;
    }
}