using System;
using System.IO;
using Vip.DFe.Enum;
using Vip.DFe.Extensions;
using Vip.DFe.Helpers;
using Vip.DFe.NFe;
using Vip.DFe.NFe.Enum;
using Vip.DFe.NFe.Evento;
using Vip.DFe.Shared.Enum;
using Vip.DFe.Tests.Serializer;
using Xunit;

namespace Vip.DFe.Tests.NFe
{
    public class ManifestacaoDestinatarioTests
    {
        private const string ChaveNumerica = "35160810873538000245550010000000111504749126";
        private const string CnpjNumerico = "10873538000245";
        private const string CnpjAlfa = "12ABC34501DE35";

        private static string ChaveAlfa => ChaveDFe.Gerar(CodigoUF.SP, new DateTime(2026, 7, 1), CnpjAlfa, 55, 1, 11, TipoEmissao.Normal, 50474912).Chave;

        private static NFeService Servico()
        {
            var service = new NFeService();
            service.Configuracoes.CNPJ = CnpjNumerico;
            return service;
        }

        [Obsolete("Obsolete")]
        private static string[] ValidarEnvio(NFeEvento evento)
        {
            using var cert = NFeValidacaoXsdTests.CriarCertificadoAutoassinado();
            var opcoes = SaveOptions.DisableFormatting | SaveOptions.OmitDeclaration;
            evento.Assinar(cert, opcoes);
            var envio = "<envEvento xmlns=\"http://www.portalfiscal.inf.br/nfe\" versao=\"1.00\"><idLote>1</idLote>" + evento.GetXml(opcoes) + "</envEvento>";

            SchemaHelper.ValidarXml(envio, Path.Combine(SerializerTestHelper.CaminhoBase, "schemas", "envConfRecebto_v1.00.xsd"), out var erros, out _);
            return erros;
        }

        [Theory]
        [Obsolete("Obsolete")]
        [InlineData(NFeTipoManifestacao.CienciaOperacao, null, "210210", "Ciencia da Operacao")]
        [InlineData(NFeTipoManifestacao.ConfirmacaoOperacao, null, "210200", "Confirmacao da Operacao")]
        [InlineData(NFeTipoManifestacao.DesconhecimentoOperacao, null, "210220", "Desconhecimento da Operacao")]
        [InlineData(NFeTipoManifestacao.DesconhecimentoOperacao, "Operacao nao reconhecida pelo destinatario", "210220", "Desconhecimento da Operacao")]
        [InlineData(NFeTipoManifestacao.OperacaoNaoRealizada, "Mercadoria recusada no recebimento", "210240", "Operacao nao Realizada")]
        public void Evento_ComCnpjNumerico_DeveSerValidoNoXsd(NFeTipoManifestacao tipo, string justificativa, string tpEvento, string descEvento)
        {
            var evento = Servico().CriarEventoManifestacao(null, ChaveNumerica, tipo, justificativa, 1);

            Assert.Equal(CodigoUF.AN, evento.InfEvento.COrgao);
            Assert.Equal(tpEvento, evento.InfEvento.TpEvento.GetDFeValue());
            Assert.Equal(descEvento, evento.InfEvento.DetEvento.DescEvento);

            var erros = ValidarEnvio(evento);
            Assert.True(erros.Length == 0, string.Join(Environment.NewLine, erros));
        }

        [Fact]
        [Obsolete("Obsolete")]
        public void Evento_ComCnpjEChaveAlfanumericos_DeveSerValidoNoXsd()
        {
            var evento = Servico().CriarEventoManifestacao(CnpjAlfa, ChaveAlfa, NFeTipoManifestacao.OperacaoNaoRealizada, "Mercadoria recusada no recebimento", 1);

            var erros = ValidarEnvio(evento);

            Assert.True(erros.Length == 0, string.Join(Environment.NewLine, erros));
            Assert.StartsWith("ID210240" + ChaveAlfa, evento.InfEvento.Id);
        }

        [Fact]
        [Obsolete("Obsolete")]
        public void Evento_ComCpf_DeveSerValidoNoXsd()
        {
            var evento = Servico().CriarEventoManifestacao("123.456.789-09", ChaveNumerica, NFeTipoManifestacao.CienciaOperacao, null, 1);

            Assert.Equal("12345678909", evento.InfEvento.CPF);
            var erros = ValidarEnvio(evento);
            Assert.True(erros.Length == 0, string.Join(Environment.NewLine, erros));
        }

        [Fact]
        public void Ciencia_DeveIgnorarJustificativa()
        {
            var evento = Servico().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.CienciaOperacao, "texto ignorado pelo tipo de evento", 1);

            Assert.Null(evento.InfEvento.DetEvento.XJust);
            Assert.DoesNotContain("xJust", evento.GetXml());
        }

        [Fact]
        public void NomeDoArquivo_NaoDeveTerEspacos()
        {
            var evento = Servico().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.OperacaoNaoRealizada, "Mercadoria recusada no recebimento", 1);

            Assert.Equal($"{ChaveNumerica}-eve-operacaonaorealizada.xml", evento.ObterNomeXml());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("curta demais")]
        public void OperacaoNaoRealizada_ComJustificativaAusenteOuCurta_DeveLancarExcecao(string justificativa)
        {
            Assert.ThrowsAny<ArgumentException>(() => Servico().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.OperacaoNaoRealizada, justificativa, 1));
        }

        [Fact]
        public void Desconhecimento_ComJustificativaCurta_DeveLancarExcecao()
        {
            Assert.ThrowsAny<ArgumentException>(() => Servico().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.DesconhecimentoOperacao, "curta", 1));
        }

        [Fact]
        public void Justificativa_ComMaisDe255Caracteres_DeveLancarExcecao()
        {
            Assert.ThrowsAny<ArgumentException>(() => Servico().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.OperacaoNaoRealizada, new string('a', 256), 1));
        }

        [Fact]
        public void ChaveInvalida_DeveLancarExcecao()
        {
            Assert.ThrowsAny<ArgumentException>(() => Servico().CriarEventoManifestacao(null, "123", NFeTipoManifestacao.CienciaOperacao, null, 1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(100)]
        public void SequencialInvalido_DeveLancarExcecao(int sequencial)
        {
            Assert.ThrowsAny<ArgumentException>(() => Servico().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.CienciaOperacao, null, sequencial));
        }

        [Fact]
        public void SemDocumento_DeveLancarExcecao()
        {
            Assert.ThrowsAny<ArgumentException>(() => new NFeService().CriarEventoManifestacao(null, ChaveNumerica, NFeTipoManifestacao.CienciaOperacao, null, 1));
        }
    }
}