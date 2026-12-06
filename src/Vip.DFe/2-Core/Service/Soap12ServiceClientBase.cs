using System;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Vip.DFe.Service
{
    public abstract class Soap12ServiceClientBase<T> : ServiceClientBase<T> where T : class
    {
        #region Constructor

        /// <summary>
        ///     Inicializa uma nova instancia da classe <see cref="Soap12ServiceClientBase{T}" />.
        /// </summary>
        /// <param name="url">URL que o serviço irá utilizar</param>
        /// <param name="timeOut">Timeout</param>
        /// <param name="certificado">Certificado digital</param>
        protected Soap12ServiceClientBase(string url, TimeSpan? timeOut = null, X509Certificate2 certificado = null) : base(url, timeOut, certificado)
        {
            var custom = new CustomBinding(Endpoint.Binding);
            var version = custom.Elements.Find<TextMessageEncodingBindingElement>();
            version.MessageVersion = MessageVersion.CreateVersion(EnvelopeVersion.Soap12, AddressingVersion.None);

            Endpoint.Binding = custom;
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Amplia os limites de tamanho da mensagem (padrão do WCF: 64 KB / 8 KB por string), necessário em serviços
        ///     que retornam lotes grandes, como a Distribuição DF-e. Deve ser chamado antes da primeira chamada ao serviço.
        /// </summary>
        /// <param name="tamanhoMaximo">Tamanho máximo, em bytes, da mensagem recebida.</param>
        protected void ConfigurarLimitesMensagem(int tamanhoMaximo)
        {
            if (!(Endpoint?.Binding is CustomBinding binding)) return;

            var http = binding.Elements.Find<HttpTransportBindingElement>();
            if (http != null)
            {
                http.MaxReceivedMessageSize = tamanhoMaximo;
                http.MaxBufferSize = tamanhoMaximo;
            }

            var encoding = binding.Elements.Find<TextMessageEncodingBindingElement>();
            if (encoding != null)
            {
                encoding.ReaderQuotas.MaxStringContentLength = tamanhoMaximo;
                encoding.ReaderQuotas.MaxArrayLength = tamanhoMaximo;
                encoding.ReaderQuotas.MaxDepth = 64;
            }
        }

        #endregion
    }
}