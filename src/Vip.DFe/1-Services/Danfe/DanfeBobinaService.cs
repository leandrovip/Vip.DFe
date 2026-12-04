using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using org.pdfclown.documents;
using org.pdfclown.documents.contents.composition;
using org.pdfclown.documents.contents.fonts;
using org.pdfclown.documents.contents.xObjects;
using org.pdfclown.files;
using org.pdfclown.objects;
using Vip.DFe.Danfe.Bobina;
using Vip.DFe.Danfe.Enum;
using Vip.DFe.Exception;
using Vip.DFe.Extensions;
using Vip.DFe.Graphics;
using Vip.DFe.NFe.NotaFiscal;
using Vip.DFe.NFe.Protocolo;
using File = org.pdfclown.files.File;
using Image = org.pdfclown.documents.contents.entities.Image;
using NFeNotaFiscal = Vip.DFe.NFe.NotaFiscal.NFe;

namespace Vip.DFe.Danfe
{
    /// <summary>
    ///     Gera em PDF, no formato bobina (80 mm ou 58 mm de largura e altura contínua, em página única), o DANFE NFC-e
    ///     (modelo 65, Manual de Padrões do DANFE NFC-e v6.0) e o DANFE Simplificado Tipo 2 (NF-e modelo 55 com tpImp = 6,
    ///     NT 2026.003).
    ///     <para>Para o DANFE da NF-e em A4 use o <see cref="DanfeService" />.</para>
    /// </summary>
    public class DanfeBobinaService : IDisposable
    {
        #region Fields

        private const float MargemVertical = 3F;
        private const float MargemLateralMinima = 2F;

        private readonly File _file;
        private XObject _logo;
        private bool _gerado;
        private float? _margemLateral;

        #endregion

        #region Constructors

        /// <summary>
        ///     DANFE a partir do XML processado (nfeProc), com o protocolo de autorização.
        /// </summary>
        /// <exception cref="VipException">NF-e modelo 55 com tpImp diferente de 6 ou documento sem QR Code.</exception>
        public DanfeBobinaService(NFeProc procNFe) : this(procNFe?.NFe, procNFe?.ProtNFe?.InfProt) { }

        /// <summary>
        ///     DANFE a partir da NF-e/NFC-e sem protocolo (contingência off-line ou documento ainda não autorizado).
        /// </summary>
        /// <exception cref="VipException">NF-e modelo 55 com tpImp diferente de 6 ou documento sem QR Code.</exception>
        public DanfeBobinaService(NFeNotaFiscal nfe) : this(nfe, null) { }

        /// <summary>
        ///     DANFE a partir da NF-e/NFC-e e do protocolo de autorização (opcional).
        /// </summary>
        /// <exception cref="VipException">NF-e modelo 55 com tpImp diferente de 6 ou documento sem QR Code.</exception>
        public DanfeBobinaService(NFeNotaFiscal nfe, NFeInfProt protocolo)
        {
            if (nfe == null) throw new ArgumentNullException(nameof(nfe));

            Modelo = BobinaViewModel.Criar(nfe, protocolo);
            QrCode = new BobinaQrCode(Modelo.QrCode);

            _file = new File();
            PdfDocument = _file.Document;
        }

        #endregion

        #region Properties

        internal org.pdfclown.documents.Document PdfDocument { get; }
        internal BobinaQrCode QrCode { get; }
        internal BobinaViewModel Modelo { get; }

        internal DanfeBobinaLeiaute Leiaute { get; private set; }

        /// <summary>
        ///     Largura do papel. Padrão: 80 mm.
        /// </summary>
        public LarguraBobina Largura { get; set; } = LarguraBobina.Mm80;

        /// <summary>
        ///     Posição do QR Code. Padrão: lateral (à esquerda do consumidor e da identificação). Na bobina de 58 mm o QR
        ///     Code é sempre centralizado.
        /// </summary>
        public PosicaoQrCode PosicaoQrCode { get; set; } = PosicaoQrCode.Lateral;

        /// <summary>
        ///     Imprime "Via do Estabelecimento" ao lado da data e hora de emissão (2ª via exigida na contingência off-line).
        ///     Na contingência, a 1ª via recebe "Via Consumidor".
        /// </summary>
        public bool ViaEstabelecimento { get; set; }

        /// <summary>
        ///     Imprime o detalhe dos itens (divisão II). Padrão: <c>true</c>.
        ///     <para>
        ///         <c>false</c> gera o DANFE NFC-e resumido, permitido só quando a legislação da UF admite e o consumidor
        ///         solicita. O DANFE Simplificado Tipo 2 não tem versão resumida.
        ///     </para>
        /// </summary>
        public bool ExibirDetalheItens { get; set; } = true;

        /// <summary>
        ///     Imprime na divisão de mensagem fiscal o <c>xMsg</c> do protocolo de autorização (autorização com alerta,
        ///     cStat 120). Padrão: <c>true</c>.
        ///     <para>
        ///         O Manual do DANFE NFC-e admite essa impressão "a critério da UF" e a NT 2026.003 não a prevê para o DANFE
        ///         Simplificado Tipo 2: desligue se a UF do emitente não aceitar.
        ///     </para>
        /// </summary>
        public bool ExibirMensagemProtocolo { get; set; } = true;

        /// <summary>
        ///     Margem lateral em mm (mínimo 2 mm). Padrão: 4 mm na bobina de 80 mm (área útil de 72 mm) e 5 mm na de 58 mm
        ///     (área útil de 48 mm).
        /// </summary>
        public float MargemLateral
        {
            get => _margemLateral ?? (Largura == LarguraBobina.Mm58 ? 5F : 4F);
            set
            {
                if (value < MargemLateralMinima) throw new ArgumentOutOfRangeException(nameof(value), "A margem lateral do DANFE em bobina deve ter no mínimo 2 mm.");
                _margemLateral = value;
            }
        }

        /// <summary>
        ///     Largura da página em mm.
        /// </summary>
        public float LarguraPagina => Largura == LarguraBobina.Mm58 ? 58F : 80F;

        /// <summary>
        ///     Altura da página em mm, conhecida após <see cref="Gerar" />.
        /// </summary>
        public float AlturaPagina { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        ///     Cria o serviço a partir de um arquivo XML (nfeProc ou NFe).
        /// </summary>
        public static DanfeBobinaService CriarDeArquivoXml(string caminho)
        {
            if (string.IsNullOrWhiteSpace(caminho)) throw new ArgumentException(nameof(caminho));
            return CriarDeStringXml(System.IO.File.ReadAllText(caminho, Encoding.UTF8));
        }

        /// <summary>
        ///     Cria o serviço a partir de um XML (nfeProc ou NFe) contido num stream.
        /// </summary>
        public static DanfeBobinaService CriarDeArquivoXml(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            if (stream.CanSeek) stream.Position = 0;

            using var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, true);
            return CriarDeStringXml(reader.ReadToEnd());
        }

        /// <summary>
        ///     Cria o serviço a partir do conteúdo XML (nfeProc ou NFe).
        /// </summary>
        public static DanfeBobinaService CriarDeStringXml(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) throw new XmlException("O conteúdo Xml não foi informado.");

            switch (ObterNomeRaiz(xml))
            {
                case "nfeProc":
                    return new DanfeBobinaService(NFeProc.Load(xml));
                case "NFe":
                    return new DanfeBobinaService(NFeNotaFiscal.Load(xml));
                default:
                    throw new XmlException("Documento raiz não suportado para geração do DANFE em bobina (esperado nfeProc ou NFe).");
            }
        }

        /// <summary>
        ///     Monta o PDF. Chamado automaticamente por <see cref="Salvar(string)" /> e <see cref="ObterPdfBytes" /> se
        ///     ainda não tiver sido.
        /// </summary>
        public void Gerar()
        {
            if (_gerado) throw new InvalidOperationException("O Danfe já foi gerado.");

            Guard.Against<VipException>(!Modelo.Nfce && !ExibirDetalheItens,
                "O DANFE Simplificado Tipo 2 não possui versão resumida: o detalhe dos itens (divisão II) é obrigatório (NT 2026.003).");

            var regular = new StandardType1Font(PdfDocument, StandardType1Font.FamilyEnum.Helvetica, false, false);
            var negrito = new StandardType1Font(PdfDocument, StandardType1Font.FamilyEnum.Helvetica, true, false);
            var italico = new StandardType1Font(PdfDocument, StandardType1Font.FamilyEnum.Helvetica, false, true);

            var composer = new BobinaComposer(LarguraPagina, MargemLateral, MargemVertical);
            Leiaute = new DanfeBobinaLeiaute(Modelo, composer, Largura, regular, negrito, italico, _logo)
            {
                PosicaoQrCode = PosicaoQrCode,
                ViaEstabelecimento = ViaEstabelecimento,
                ExibirDetalheItens = ExibirDetalheItens,
                ExibirMensagemProtocolo = ExibirMensagemProtocolo
            };
            Leiaute.Montar(QrCode);

            AlturaPagina = composer.AlturaPagina;

            // O tamanho da página precisa ser definido antes do PrimitiveComposer (ele inverte o eixo Y pela altura).
            var pagina = new Page(PdfDocument);
            PdfDocument.Pages.Add(pagina);
            pagina.Size = new SizeF(LarguraPagina.ToPoint(), AlturaPagina.ToPoint());

            var primitiveComposer = new PrimitiveComposer(pagina);
            var gfx = new Gfx(primitiveComposer);
            composer.Renderizar(gfx);
            primitiveComposer.Flush();

            AdicionarMetadata();
            _gerado = true;
        }

        public void Salvar(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException(nameof(path));

            if (!_gerado) Gerar();
            _file.Save(path, SerializationModeEnum.Incremental);
        }

        public void Salvar(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            if (!_gerado) Gerar();
            _file.Save(new org.pdfclown.bytes.Stream(stream), SerializationModeEnum.Incremental);
        }

        /// <summary>
        ///     Conteúdo do PDF em bytes.
        /// </summary>
        public byte[] ObterPdfBytes()
        {
            using var ms = new MemoryStream();
            Salvar(ms);
            return ms.ToArray();
        }

        /// <summary>
        ///     Logotipo (JPEG não progressivo) impresso à esquerda do cabeçalho.
        /// </summary>
        public void AdicionarLogoImagem(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            var img = Image.Get(stream);
            if (img == null) throw new InvalidOperationException("O logotipo não pode ser carregado, certifique-se que a imagem esteja no formato JPEG não progressivo.");
            _logo = img.ToXObject(PdfDocument);
        }

        public void AdicionarLogoImagem(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException(nameof(path));

            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            AdicionarLogoImagem(fs);
        }

        /// <summary>
        ///     Logotipo vetorial (primeira página de um PDF) impresso à esquerda do cabeçalho.
        /// </summary>
        public void AdicionarLogoPdf(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            using var pdfFile = new File(new org.pdfclown.bytes.Stream(stream));
            _logo = pdfFile.Document.Pages[0].ToXObject(PdfDocument);
        }

        public void AdicionarLogoPdf(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException(nameof(path));

            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            AdicionarLogoPdf(fs);
        }

        #endregion

        #region Private Methods

        private void AdicionarMetadata()
        {
            var info = PdfDocument.Information;
            info[new PdfName("ChaveAcesso")] = Modelo.ChaveAcesso;
            info[new PdfName("TipoDocumento")] = Modelo.Nfce ? "DANFE NFC-e" : "DANFE Simplificado Tipo 2";
            info.CreationDate = DateTime.Now;
            info.Creator = $"Vip.DFe {Assembly.GetExecutingAssembly().GetName().Version} - https://github.com/leandrovip/Vip.DFe";
            info.Title = Modelo.Nfce ? "DANFE NFC-e (Documento auxiliar da NFC-e)" : "DANFE Simplificado Tipo 2 (Documento auxiliar da NF-e)";
        }

        private static string ObterNomeRaiz(string xml)
        {
            var settings = new XmlReaderSettings {DtdProcessing = DtdProcessing.Prohibit, IgnoreWhitespace = true};

            using var stringReader = new StringReader(xml);
            using var reader = XmlReader.Create(stringReader, settings);
            reader.MoveToContent();
            return reader.LocalName;
        }

        #endregion

        #region IDisposable Support

        private bool disposedValue;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing) _file.Dispose();
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
        }

        #endregion
    }
}