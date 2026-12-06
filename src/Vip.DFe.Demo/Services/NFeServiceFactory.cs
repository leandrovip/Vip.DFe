using System;
using Vip.DFe.Demo.Models;
using Vip.DFe.NFe;

namespace Vip.DFe.Demo.Services
{
    /// <summary>
    ///     Monta um <see cref="NFeService" /> a partir da configuração da Demo. Cada operação cria o seu
    ///     serviço e o descarta ao final (o serviço não é thread-safe e a lib ajusta o ServicePointManager global).
    /// </summary>
    public static class NFeServiceFactory
    {
        #region Métodos Públicos

        public static NFeService Criar(Configuracao configuracao)
        {
            if (configuracao == null) throw new ArgumentNullException(nameof(configuracao));

            var service = new NFeService();

            service.Configuracoes.CNPJ = configuracao.EmitenteCnpj;
            service.Configuracoes.Ambiente = configuracao.Ambiente;
            service.Configuracoes.TipoEmissao = configuracao.TipoEmissao;
            service.Configuracoes.Modelo = configuracao.Modelo;
            service.Configuracoes.Versao = configuracao.Versao;

            service.Configuracoes.NFCeIdToken = configuracao.IdToken;
            service.Configuracoes.NFCeCSC = configuracao.CscToken;
            service.Configuracoes.NFCeVersaoQrCode = configuracao.NFCeVersaoQrCode;

            service.Configuracoes.RemoverAcentos = configuracao.RemoverAcentos;
            service.Configuracoes.RemoverEspacos = configuracao.RemoverEspacos;
            service.Configuracoes.ExibeErrosSchema = configuracao.ExibirErroSchema;
            service.Configuracoes.EnviarModoSincrono = configuracao.EnviarModoSincrono;

            service.Configuracoes.Certificado.Certificado = configuracao.CertificadoNumeroSerie;
            service.Configuracoes.Certificado.Senha = configuracao.CertificadoSenha;
            service.Configuracoes.Certificado.ManterEmCache = configuracao.CertificadoManterCache;

            service.Configuracoes.Arquivos.Salvar = configuracao.SalvarArquivos;
            service.Configuracoes.Arquivos.Diretorio = configuracao.DiretorioArquivos;
            service.Configuracoes.Arquivos.DiretorioSchemas = configuracao.DiretorioSchemas;

            service.Configuracoes.Webservices.UF = configuracao.Estado;
            service.Configuracoes.Webservices.IntervaloTentativas = configuracao.IntervaloTentativas;
            service.Configuracoes.Webservices.NumeroTentativas = configuracao.NumeroTentativas;
            service.Configuracoes.Webservices.Timeout = new TimeSpan(0, 0, configuracao.Timeout);
            service.Configuracoes.Webservices.Configurar();

            return service;
        }

        #endregion
    }
}