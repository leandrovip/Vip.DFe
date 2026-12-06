using System.ServiceModel;
using Vip.DFe.NFe.ServDistribuicaoDFe;

namespace Vip.DFe.NFe.Interfaces
{
    [ServiceContract(Name = "NFeDistribuicaoDFeSoap12", Namespace = "http://www.portalfiscal.inf.br/nfe/wsdl/NFeDistribuicaoDFe")]
    public interface INFeDistribuicaoDFe
    {
        [XmlSerializerFormat(SupportFaults = true)]
        [OperationContract(Name = "nfeDistDFeInteresse", Action = "http://www.portalfiscal.inf.br/nfe/wsdl/NFeDistribuicaoDFe/nfeDistDFeInteresse", ReplyAction = "*")]
        DistribuicaoDFeResponse DistribuicaoDFe(DistribuicaoDFeRequest request);
    }
}