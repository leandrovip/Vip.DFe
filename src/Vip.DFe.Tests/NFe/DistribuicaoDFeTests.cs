using System;
using System.IO;
using System.Linq;
using System.Text;
using Vip.DFe.Exception;
using Vip.DFe.Helpers;
using Vip.DFe.NFe;
using Vip.DFe.NFe.Enum;
using Vip.DFe.NFe.ServDistribuicaoDFe;
using Vip.DFe.Shared.Enum;
using Vip.DFe.Tests.Serializer;
using Xunit;

namespace Vip.DFe.Tests.NFe
{
    public class DistribuicaoDFeTests
    {
        private const string ChaveNumerica = "35160810873538000245550010000000111504749126";
        private const string CnpjAlfa = "12ABC34501DE35";
        private const string Ns = "http://www.portalfiscal.inf.br/nfe";

        private static string CaminhoSchema(string nome) => Path.Combine(SerializerTestHelper.CaminhoBase, "schemas", nome);

        private static string[] Validar(string xml, string schema)
        {
            SchemaHelper.ValidarXml(xml, CaminhoSchema(schema), out var erros, out _);
            return erros;
        }

        private static string ChaveAlfa => ChaveDFe.Gerar(CodigoUF.SP, new DateTime(2026, 7, 1), CnpjAlfa, 55, 1, 11, TipoEmissao.Normal, 50474912).Chave;

        private static string Doc(string nsu, string schema, string xml) => $"<docZip NSU=\"{nsu}\" schema=\"{schema}\">{CompressaoHelper.CompactarGZipBase64(xml)}</docZip>";

        private static string ResNFe(string chave) => $"<resNFe xmlns=\"{Ns}\" versao=\"1.01\"><chNFe>{chave}</chNFe><CNPJ>10873538000245</CNPJ><xNome>EMPRESA TESTE</xNome><IE>111222333444</IE>" +
                                                      "<dhEmi>2026-07-01T10:00:00-03:00</dhEmi><tpNF>1</tpNF><vNF>123.45</vNF><digVal>abcdefghijklmnopqrstuvwxyz1=</digVal>" +
                                                      "<dhRecbto>2026-07-01T10:01:00-03:00</dhRecbto><nProt>135260000000001</nProt><cSitNFe>1</cSitNFe></resNFe>";

        private static string ResEvento(string chave, string tpEvento) => $"<resEvento xmlns=\"{Ns}\" versao=\"1.01\"><cOrgao>91</cOrgao><CNPJ>10873538000245</CNPJ><chNFe>{chave}</chNFe>" +
                                                                          $"<dhEvento>2026-07-01T11:00:00-03:00</dhEvento><tpEvento>{tpEvento}</tpEvento><nSeqEvento>1</nSeqEvento><xEvento>Evento Teste</xEvento>" +
                                                                          "<dhRecbto>2026-07-01T11:01:00-03:00</dhRecbto><nProt>135260000000002</nProt></resEvento>";

        private static string ProcNFe(string chave) => $"<nfeProc xmlns=\"{Ns}\" versao=\"4.00\"><NFe><infNFe Id=\"NFe{chave}\" versao=\"4.00\"/></NFe><protNFe versao=\"4.00\"><infProt><chNFe>{chave}</chNFe></infProt></protNFe></nfeProc>";

        private static string ProcEvento(string chave, string tpEvento) =>
            $"<procEventoNFe xmlns=\"{Ns}\" versao=\"1.00\"><evento versao=\"1.00\"><infEvento Id=\"ID{tpEvento}{chave}01\"><chNFe>{chave}</chNFe><tpEvento>{tpEvento}</tpEvento><nSeqEvento>1</nSeqEvento></infEvento></evento></procEventoNFe>";

        private static string Retorno(int cStat, string ultNsu, string maxNsu, string dhResp, string lote = null) => $"<retDistDFeInt xmlns=\"{Ns}\" versao=\"1.01\"><tpAmb>2</tpAmb><verAplic>1.7.5</verAplic><cStat>{cStat}</cStat><xMotivo>Teste</xMotivo>" +
                                                                                                                     $"<dhResp>{dhResp}</dhResp><ultNSU>{ultNsu}</ultNSU><maxNSU>{maxNsu}</maxNSU>{(lote == null ? "" : $"<loteDistDFeInt>{lote}</loteDistDFeInt>")}</retDistDFeInt>";

        private static NFeDistribuicaoDFeResposta Resposta(string retorno) => new NFeDistribuicaoDFeResposta("", retorno, "", "");

        #region Envio

        [Fact]
        public void DistNsu_DeveSerValidoNoXsd()
        {
            var xml = NFeServDistribuicaoDFe.MontarDistDFeInt(TipoAmbiente.Homologacao, CodigoUF.SP, "10873538000245", "123", null, null);

            Assert.Contains("versao=\"1.01\"", xml);
            Assert.Contains("<ultNSU>000000000000123</ultNSU>", xml);
            Assert.Contains("<cUFAutor>35</cUFAutor>", xml);
            Assert.Empty(Validar(xml, "distDFeInt_v1.01.xsd"));
        }

        [Fact]
        public void ConsNsu_DeveSerValidoNoXsd()
        {
            var xml = NFeServDistribuicaoDFe.MontarDistDFeInt(TipoAmbiente.Producao, CodigoUF.SP, "10873538000245", null, "45", null);

            Assert.Contains("<consNSU><NSU>000000000000045</NSU></consNSU>", xml);
            Assert.Empty(Validar(xml, "distDFeInt_v1.01.xsd"));
        }

        [Fact]
        public void ConsChNFe_ComCnpjAlfanumerico_DeveSerValidoNoXsd()
        {
            var xml = NFeServDistribuicaoDFe.MontarDistDFeInt(TipoAmbiente.Homologacao, CodigoUF.SP, "12.abc.345/01de-35", null, null, ChaveAlfa);

            Assert.Contains($"<CNPJ>{CnpjAlfa}</CNPJ>", xml);
            Assert.Contains($"<consChNFe><chNFe>{ChaveAlfa}</chNFe></consChNFe>", xml);
            Assert.Empty(Validar(xml, "distDFeInt_v1.01.xsd"));
        }

        [Fact]
        public void DistNsu_ComCpf_DeveSerValidoNoXsd()
        {
            var xml = NFeServDistribuicaoDFe.MontarDistDFeInt(TipoAmbiente.Homologacao, CodigoUF.SP, "123.456.789-09", "0", null, null);

            Assert.Contains("<CPF>12345678909</CPF>", xml);
            Assert.Empty(Validar(xml, "distDFeInt_v1.01.xsd"));
        }

        [Theory]
        [InlineData(CodigoUF.AN)]
        [InlineData(CodigoUF.EX)]
        [InlineData(CodigoUF.SU)]
        public void CUFAutor_DeveSerOmitidoParaCodigosForaDaTabelaDeUf(CodigoUF uf)
        {
            var xml = NFeServDistribuicaoDFe.MontarDistDFeInt(TipoAmbiente.Homologacao, uf, "10873538000245", "0", null, null);

            Assert.DoesNotContain("cUFAutor", xml);
            Assert.Empty(Validar(xml, "distDFeInt_v1.01.xsd"));
        }

        [Theory]
        [InlineData("DistribuicaoDFePorUltimoNsu", "abc")]
        [InlineData("DistribuicaoDFePorUltimoNsu", "1234567890123456")]
        [InlineData("DistribuicaoDFePorNsu", "")]
        [InlineData("DistribuicaoDFePorNsu", "12x")]
        public void Consulta_ComNsuInvalido_DeveLancarArgumentException(string metodo, string nsu)
        {
            var service = new NFeService();
            service.Configuracoes.CNPJ = "10873538000245";

            Func<object> chamada = metodo == "DistribuicaoDFePorNsu" ? () => service.DistribuicaoDFePorNsu(null, nsu) : () => service.DistribuicaoDFePorUltimoNsu(null, nsu);

            Assert.ThrowsAny<ArgumentException>(chamada);
        }

        [Fact]
        public void ConsultaPorChave_ComChaveInvalida_DeveLancarExcecao()
        {
            var service = new NFeService();
            Assert.ThrowsAny<ArgumentException>(() => service.DistribuicaoDFePorChave("10873538000245", "123"));
        }

        [Fact]
        public void Consulta_SemDocumento_DeveLancarExcecao()
        {
            var service = new NFeService();
            Assert.ThrowsAny<ArgumentException>(() => service.DistribuicaoDFePorUltimoNsu("", "0"));
        }

        #endregion

        #region Retorno

        [Fact]
        public void Retorno_DeveLerCabecalhoEOsQuatroTiposDeDocumento()
        {
            var chave = ChaveAlfa;
            var lote = Doc("000000000000001", "resNFe_v1.01.xsd", ResNFe(ChaveNumerica)) +
                       Doc("000000000000002", "procNFe_v4.00.xsd", ProcNFe(chave)) +
                       Doc("000000000000003", "resEvento_v1.01.xsd", ResEvento(ChaveNumerica, "210210")) +
                       Doc("000000000000004", "procEventoNFe_v1.00.xsd", ProcEvento(chave, "110111")) +
                       Doc("000000000000005", "resEvento_v1.01.xsd", ResEvento(ChaveNumerica, "999999"));

            var resposta = Resposta(Retorno(138, "000000000000005", "000000000000005", "2026-07-01T12:00:00-03:00", lote));

            Assert.Equal(138, resposta.Resultado.CStat);
            Assert.Equal("1.01", resposta.Resultado.Versao);
            Assert.Equal(TipoAmbiente.Homologacao, resposta.Resultado.Ambiente);
            Assert.Equal("000000000000005", resposta.Resultado.UltNSU);
            Assert.Equal(5, resposta.Documentos.Count);
            Assert.All(resposta.Documentos, d => Assert.Null(d.Erro));

            var docs = resposta.Documentos;
            Assert.Equal(NFeTipoDocumentoDistribuido.ResumoNFe, docs[0].Tipo);
            Assert.Equal("000000000000001", docs[0].Nsu);
            Assert.Equal(ChaveNumerica, docs[0].Chave);
            var resumo = docs[0].ObterResumoNFe();
            Assert.Equal(123.45m, resumo.VNF);
            Assert.Equal(NFeSituacaoResumoNFe.Autorizada, resumo.CSitNFe);
            Assert.Equal(NFeTipo.Saida, resumo.TpNF);
            Assert.Equal("EMPRESA TESTE", resumo.Nome);

            Assert.Equal(NFeTipoDocumentoDistribuido.NFe, docs[1].Tipo);
            Assert.Equal(chave, docs[1].Chave);
            Assert.Equal(ProcNFe(chave), docs[1].Xml);

            Assert.Equal(NFeTipoDocumentoDistribuido.ResumoEvento, docs[2].Tipo);
            Assert.Equal("210210", docs[2].TipoEvento);
            Assert.Equal("210210", docs[2].ObterResumoEvento().TpEvento);
            Assert.Equal(CodigoUF.AN, docs[2].ObterResumoEvento().COrgao);

            Assert.Equal(NFeTipoDocumentoDistribuido.Evento, docs[3].Tipo);
            Assert.Equal("110111", docs[3].TipoEvento);
            Assert.Equal(1, docs[3].SequencialEvento);
            Assert.Equal(chave, docs[3].Chave);

            // tpEvento desconhecido não quebra o resumo.
            Assert.Equal("999999", docs[4].TipoEvento);
            Assert.Equal("999999", docs[4].ObterResumoEvento().TpEvento);
        }

        [Fact]
        public void Documento_ComTpEventoDesconhecido_ObterEventoDeveLancarVipException()
        {
            var lote = Doc("000000000000001", "procEventoNFe_v1.00.xsd", ProcEvento(ChaveNumerica, "999999"));
            var resposta = Resposta(Retorno(138, "000000000000001", "000000000000001", "2026-07-01T12:00:00-03:00", lote));

            var ex = Assert.Throws<VipException>(() => resposta.Documentos[0].ObterEvento());
            Assert.Contains("999999", ex.Message);
        }

        [Fact]
        public void Documento_ComTipoErrado_DeveLancarVipException()
        {
            var lote = Doc("000000000000001", "resNFe_v1.01.xsd", ResNFe(ChaveNumerica));
            var resposta = Resposta(Retorno(138, "000000000000001", "000000000000002", "2026-07-01T12:00:00-03:00", lote));

            Assert.Throws<VipException>(() => resposta.Documentos[0].ObterNFe());
        }

        [Fact]
        public void DocZipInvalido_DeveMarcarErroSemLancarExcecao()
        {
            var lote = "<docZip NSU=\"000000000000001\" schema=\"resNFe_v1.01.xsd\">naoebase64gzip!!</docZip>" +
                       Doc("000000000000002", "resNFe_v1.01.xsd", ResNFe(ChaveNumerica));

            var resposta = Resposta(Retorno(138, "000000000000002", "000000000000002", "2026-07-01T12:00:00-03:00", lote));

            Assert.Equal(2, resposta.Documentos.Count);
            Assert.NotNull(resposta.Documentos[0].Erro);
            Assert.Null(resposta.Documentos[1].Erro);
        }

        [Fact]
        public void SchemaDesconhecido_DeveSerTipoDesconhecido()
        {
            var lote = Doc("000000000000001", "outro_v1.00.xsd", "<outro/>");
            var resposta = Resposta(Retorno(138, "000000000000001", "000000000000002", "2026-07-01T12:00:00-03:00", lote));

            Assert.Equal(NFeTipoDocumentoDistribuido.Desconhecido, resposta.Documentos[0].Tipo);
        }

        [Fact]
        public void RetornoSemLote_DeveTerDocumentosVazio()
        {
            var resposta = Resposta(Retorno(137, "000000000000000", "000000000000000", "2026-07-01T12:00:00-03:00"));

            Assert.Empty(resposta.Documentos);
        }

        #endregion

        #region Regras de consulta

        [Fact]
        public void Status138ComUltNsuMenorQueMax_PossuiMaisDocumentos_NaoAguarda()
        {
            var resposta = Resposta(Retorno(138, "000000000000050", "000000000000120", "2026-07-01T12:00:00-03:00"));

            Assert.True(resposta.PossuiMaisDocumentos);
            Assert.False(resposta.DeveAguardar);
            Assert.Null(resposta.ProximaConsultaPermitida);
        }

        [Fact]
        public void Status138ComUltNsuIgualAoMax_NaoPossuiMais_DeveAguardarUmaHora()
        {
            var resposta = Resposta(Retorno(138, "000000000000120", "000000000000120", "2026-07-01T12:00:00-03:00"));

            Assert.False(resposta.PossuiMaisDocumentos);
            Assert.True(resposta.DeveAguardar);
            Assert.Equal(new DateTimeOffset(2026, 7, 1, 13, 0, 0, TimeSpan.FromHours(-3)), resposta.ProximaConsultaPermitida);
        }

        [Theory]
        [InlineData(137)]
        [InlineData(656)]
        public void Status137Ou656_DeveAguardarUmaHora(int cStat)
        {
            var resposta = Resposta(Retorno(cStat, "000000000000010", "000000000000010", "2026-07-01T12:30:00-03:00"));

            Assert.False(resposta.PossuiMaisDocumentos);
            Assert.True(resposta.DeveAguardar);
            Assert.Equal(new DateTimeOffset(2026, 7, 1, 13, 30, 0, TimeSpan.FromHours(-3)), resposta.ProximaConsultaPermitida);
        }

        #endregion

        #region Gravação

        private static NFeServDistribuicaoDFe CriarServico(string diretorio, string backup = null, NFeModelo modelo = NFeModelo.NFe)
        {
            var config = new NFeService().Configuracoes;
            config.CNPJ = CnpjAlfa;
            config.Modelo = modelo;
            config.Arquivos.Diretorio = diretorio;
            config.Arquivos.DiretorioAutorizadasBackup = backup;
            return new NFeServDistribuicaoDFe(config);
        }

        [Fact]
        public void GravarRecebidos_DeveGravarSomenteNFeEEventoNoXmlOriginal()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "vipdfe-" + Guid.NewGuid().ToString("N"));
            try
            {
                var chave = ChaveAlfa;
                var xmlNfe = ProcNFe(chave);
                var xmlEvento = ProcEvento(chave, "110111");
                var lote = Doc("000000000000001", "resNFe_v1.01.xsd", ResNFe(ChaveNumerica)) +
                           Doc("000000000000002", "procNFe_v4.00.xsd", xmlNfe) +
                           Doc("000000000000003", "procEventoNFe_v1.00.xsd", xmlEvento) +
                           Doc("000000000000004", "resEvento_v1.01.xsd", ResEvento(ChaveNumerica, "210210"));
                var resposta = Resposta(Retorno(138, "000000000000004", "000000000000004", "2026-07-01T12:00:00-03:00", lote));

                // Modelo NFC-e na configuração: a pasta continua sendo NFe.
                CriarServico(raiz, modelo: NFeModelo.NFCe).GravarRecebidos(resposta);

                var pasta = Path.Combine(raiz, CnpjAlfa, "NFe", "Recebidos", "202607");
                var arquivos = Directory.GetFiles(pasta).Select(Path.GetFileName).OrderBy(x => x).ToArray();
                Assert.Equal(new[] {$"{chave}-procNFe.xml", $"{chave}_110111_01-procEventoNFe.xml"}.OrderBy(x => x).ToArray(), arquivos);
                Assert.Equal(xmlNfe, File.ReadAllText(Path.Combine(pasta, $"{chave}-procNFe.xml"), Encoding.UTF8));
            }
            finally
            {
                if (Directory.Exists(raiz)) Directory.Delete(raiz, true);
            }
        }

        [Fact]
        public void GravarRecebidos_ComSalvarDesligado_NaoDeveGravar()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "vipdfe-" + Guid.NewGuid().ToString("N"));
            var servico = CriarServico(raiz);
            servico.Configuracoes.Arquivos.Salvar = false;
            var lote = Doc("000000000000001", "procNFe_v4.00.xsd", ProcNFe(ChaveNumerica));
            var resposta = Resposta(Retorno(138, "000000000000001", "000000000000001", "2026-07-01T12:00:00-03:00", lote));

            servico.GravarRecebidos(resposta);

            Assert.False(Directory.Exists(raiz));
        }

        [Fact]
        public void GravarRecebidos_ComBackup_DeveGravarTambemNoBackup()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "vipdfe-" + Guid.NewGuid().ToString("N"));
            var backup = Path.Combine(Path.GetTempPath(), "vipdfe-bkp-" + Guid.NewGuid().ToString("N"));
            try
            {
                var lote = Doc("000000000000001", "procNFe_v4.00.xsd", ProcNFe(ChaveNumerica));
                var resposta = Resposta(Retorno(138, "000000000000001", "000000000000001", "2026-07-01T12:00:00-03:00", lote));

                CriarServico(raiz, backup).GravarRecebidos(resposta);

                Assert.True(File.Exists(Path.Combine(backup, CnpjAlfa, "NFe", "Recebidos", "201608", $"{ChaveNumerica}-procNFe.xml")));
            }
            finally
            {
                if (Directory.Exists(raiz)) Directory.Delete(raiz, true);
                if (Directory.Exists(backup)) Directory.Delete(backup, true);
            }
        }

        #endregion
    }
}