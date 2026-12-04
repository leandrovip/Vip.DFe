using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using org.pdfclown.documents.contents;
using org.pdfclown.documents.contents.colorSpaces;
using org.pdfclown.documents.contents.xObjects;
using Vip.DFe.Danfe.Elementos;
using Vip.DFe.Danfe.Enum;
using Vip.DFe.Extensions;
using Vip.DFe.Graphics;

namespace Vip.DFe.Danfe.Bobina
{
    /// <summary>
    ///     Diagramação de cima para baixo para papel em bobina (altura contínua).
    ///     As operações de desenho são registradas com posição absoluta (mm, origem no topo) e executadas depois que a
    ///     altura total é conhecida, pois o tamanho da página do PDF precisa ser definido antes do PrimitiveComposer.
    /// </summary>
    internal class BobinaComposer
    {
        #region Fields

        /// <summary>
        ///     Fator aplicado sobre a altura de linha da fonte (o PDF Clown devolve uma altura justa demais para leitura).
        /// </summary>
        public const float Entrelinha = 1.15F;

        private readonly List<Action<Gfx>> _operacoes;

        #endregion

        #region Constructors

        public BobinaComposer(float larguraPagina, float margemLateral, float margemVertical)
        {
            if (larguraPagina <= 0) throw new ArgumentOutOfRangeException(nameof(larguraPagina));
            if (margemLateral < 0 || margemLateral * 2 >= larguraPagina) throw new ArgumentOutOfRangeException(nameof(margemLateral));

            LarguraPagina = larguraPagina;
            MargemLateral = margemLateral;
            MargemVertical = margemVertical;
            Y = margemVertical;
            _operacoes = new List<Action<Gfx>>();
        }

        #endregion

        #region Properties

        public float LarguraPagina { get; }
        public float MargemLateral { get; }
        public float MargemVertical { get; }
        public float Esquerda => MargemLateral;
        public float LarguraUtil => LarguraPagina - 2 * MargemLateral;

        /// <summary>
        ///     Posição vertical atual (mm a partir do topo da página).
        /// </summary>
        public float Y { get; set; }

        public float AlturaPagina => Y + MargemVertical;
        public int QuantidadeOperacoes => _operacoes.Count;

        #endregion

        #region Methods

        public void Espaco(float altura) => Y += altura;

        public static float AlturaLinha(Fonte fonte) => fonte.AlturaLinha * Entrelinha;

        public void Adicionar(Action<Gfx> operacao)
        {
            if (operacao == null) throw new ArgumentNullException(nameof(operacao));
            _operacoes.Add(operacao);
        }

        public void Renderizar(Gfx gfx)
        {
            foreach (var operacao in _operacoes) operacao(gfx);
        }

        /// <summary>
        ///     Quebra o texto em linhas que cabem na largura (palavras longas são quebradas por caractere).
        /// </summary>
        public static List<string> QuebrarLinhas(string texto, Fonte fonte, float largura)
        {
            var linhas = new List<string>();
            if (string.IsNullOrWhiteSpace(texto)) return linhas;

            var bloco = new TextBlock(texto.Trim(), fonte) {Width = largura};
            _ = bloco.Height;

            foreach (var linha in bloco.Lines)
            {
                var t = linha.Trim();
                if (t.Length > 0) linhas.Add(t);
            }

            return linhas;
        }

        /// <summary>
        ///     Texto quebrado em linhas desenhado em (x, y), sem avançar <see cref="Y" />. Retorna a altura ocupada.
        /// </summary>
        public float TextoEm(string texto, Fonte fonte, AlinhamentoHorizontal alinhamento, float x, float y, float largura)
        {
            var linhas = QuebrarLinhas(texto, fonte, largura);
            var alturaLinha = AlturaLinha(fonte);

            for (int i = 0; i < linhas.Count; i++)
            {
                var linha = linhas[i];
                var retangulo = new RectangleF(x, y + i * alturaLinha, largura, alturaLinha);
                _operacoes.Add(g => g.DrawString(linha, retangulo, fonte, alinhamento));
            }

            return linhas.Count * alturaLinha;
        }

        /// <summary>
        ///     Texto quebrado em linhas na largura útil, avançando <see cref="Y" />.
        /// </summary>
        public float Texto(string texto, Fonte fonte, AlinhamentoHorizontal alinhamento = AlinhamentoHorizontal.Esquerda)
        {
            var altura = TextoEm(texto, fonte, alinhamento, Esquerda, Y, LarguraUtil);
            Y += altura;
            return altura;
        }

        /// <summary>
        ///     Rótulo à esquerda e valor alinhado à direita na mesma linha, avançando <see cref="Y" />.
        /// </summary>
        public void LinhaValor(string rotulo, string valor, Fonte fonte, Fonte fonteValor = null)
        {
            fonteValor ??= fonte;

            var larguraValor = fonteValor.MedirLarguraTexto(valor);
            var larguraRotulo = Math.Max(LarguraUtil - larguraValor - 1.5F, LarguraUtil * 0.4F);

            var alturaRotulo = TextoEm(rotulo, fonte, AlinhamentoHorizontal.Esquerda, Esquerda, Y, larguraRotulo);
            var alturaValor = TextoEm(valor, fonteValor, AlinhamentoHorizontal.Direita, Esquerda, Y, LarguraUtil);

            Y += Math.Max(Math.Max(alturaRotulo, alturaValor), AlturaLinha(fonte));
        }

        /// <summary>
        ///     Mede a altura de um texto composto por trechos de fontes diferentes.
        /// </summary>
        public static float MedirTrechos(IList<TrechoTexto> trechos, float largura) => MontarLinhas(trechos, largura).Sum(l => l.Altura);

        /// <summary>
        ///     Texto composto por trechos (ex.: rótulo em negrito + valor) com quebra por palavra, sem avançar <see cref="Y" />.
        /// </summary>
        public float TrechosEm(IList<TrechoTexto> trechos, AlinhamentoHorizontal alinhamento, float x, float y, float largura)
        {
            var linhas = MontarLinhas(trechos, largura);
            var yLinha = y;

            foreach (var linha in linhas)
            {
                var deslocamento = 0F;
                if (alinhamento == AlinhamentoHorizontal.Centro) deslocamento = (largura - linha.Largura) / 2F;
                else if (alinhamento == AlinhamentoHorizontal.Direita) deslocamento = largura - linha.Largura;

                foreach (var palavra in linha.Palavras)
                {
                    var p = palavra;
                    var retangulo = new RectangleF(x + Math.Max(0, deslocamento) + p.X, yLinha, Math.Max(p.Largura, 0.1F), linha.Altura);
                    _operacoes.Add(g => g.DrawString(p.Texto, retangulo, p.Fonte));
                }

                yLinha += linha.Altura;
            }

            return yLinha - y;
        }

        public float Trechos(IList<TrechoTexto> trechos, AlinhamentoHorizontal alinhamento = AlinhamentoHorizontal.Esquerda)
        {
            var altura = TrechosEm(trechos, alinhamento, Esquerda, Y, LarguraUtil);
            Y += altura;
            return altura;
        }

        /// <summary>
        ///     Linhas centralizadas sobre uma faixa cinza (destaque das mensagens de contingência e homologação).
        /// </summary>
        public void Destaque(IList<TrechoTexto> linhas, float cinza = 0.88F, float padding = 1.2F)
        {
            var larguraTexto = LarguraUtil - 2 * padding;
            var alturaTexto = linhas.Sum(l => QuebrarLinhas(l.Texto, l.Fonte, larguraTexto).Count * AlturaLinha(l.Fonte));
            var retangulo = new RectangleF(Esquerda, Y, LarguraUtil, alturaTexto + 2 * padding);

            _operacoes.Add(g =>
            {
                g.PrimitiveComposer.BeginLocalState();
                g.PrimitiveComposer.SetFillColor(new DeviceRGBColor(cinza, cinza, cinza));
                g.DrawRectangle(retangulo);
                g.Fill();
                g.PrimitiveComposer.End();
            });

            var y = Y + padding;
            foreach (var linha in linhas)
                y += TextoEm(linha.Texto, linha.Fonte, AlinhamentoHorizontal.Centro, Esquerda + padding, y, larguraTexto);

            Y += retangulo.Height;
        }

        /// <summary>
        ///     Linha tracejada separando as divisões.
        /// </summary>
        public void LinhaTracejada(float espacamento = 1.2F)
        {
            Y += espacamento;

            var inicio = new PointF(Esquerda, Y);
            var fim = new PointF(Esquerda + LarguraUtil, Y);

            _operacoes.Add(g =>
            {
                g.PrimitiveComposer.BeginLocalState();
                g.PrimitiveComposer.SetLineWidth(0.5);
                g.PrimitiveComposer.SetLineDash(new LineDash(new[] {2, 1.5}));
                g.PrimitiveComposer.DrawLine(inicio.ToPointMeasure(), fim.ToPointMeasure());
                g.PrimitiveComposer.Stroke();
                g.PrimitiveComposer.End();
            });

            Y += espacamento;
        }

        public void Imagem(XObject imagem, RectangleF retangulo)
        {
            if (imagem == null) throw new ArgumentNullException(nameof(imagem));
            _operacoes.Add(g => g.ShowXObject(imagem, retangulo));
        }

        private static List<LinhaTrechos> MontarLinhas(IList<TrechoTexto> trechos, float largura)
        {
            var linhas = new List<LinhaTrechos>();
            var atual = new LinhaTrechos();

            foreach (var trecho in trechos)
            foreach (var palavraOriginal in trecho.Quebravel ? trecho.Texto.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries) : new[] {trecho.Texto.Trim()})
            foreach (var palavra in QuebrarPalavra(palavraOriginal, trecho.Fonte, largura))
            {
                var larguraPalavra = trecho.Fonte.MedirLarguraTexto(palavra);
                var espaco = atual.Palavras.Count > 0 ? trecho.Fonte.MedirLarguraTexto(" ") : 0;

                if (atual.Palavras.Count > 0 && atual.Largura + espaco + larguraPalavra > largura)
                {
                    linhas.Add(atual);
                    atual = new LinhaTrechos();
                    espaco = 0;
                }

                atual.Palavras.Add(new PalavraPosicionada(palavra, trecho.Fonte, atual.Largura + espaco, larguraPalavra));
                atual.Largura += espaco + larguraPalavra;
                atual.Altura = Math.Max(atual.Altura, AlturaLinha(trecho.Fonte));
            }

            if (atual.Palavras.Count > 0) linhas.Add(atual);
            return linhas;
        }

        private static IEnumerable<string> QuebrarPalavra(string palavra, Fonte fonte, float largura)
        {
            if (fonte.MedirLarguraTexto(palavra) <= largura)
            {
                yield return palavra;
                yield break;
            }

            var inicio = 0;
            for (int i = 1; i <= palavra.Length; i++)
            {
                if (i < palavra.Length && fonte.MedirLarguraTexto(palavra.Substring(inicio, i - inicio + 1)) <= largura) continue;

                yield return palavra.Substring(inicio, i - inicio);
                inicio = i;
            }
        }

        #endregion

        #region Nested types

        private sealed class LinhaTrechos
        {
            public List<PalavraPosicionada> Palavras { get; } = new List<PalavraPosicionada>();
            public float Largura { get; set; }
            public float Altura { get; set; }
        }

        private sealed class PalavraPosicionada
        {
            public PalavraPosicionada(string texto, Fonte fonte, float x, float largura)
            {
                Texto = texto;
                Fonte = fonte;
                X = x;
                Largura = largura;
            }

            public string Texto { get; }
            public Fonte Fonte { get; }
            public float X { get; }
            public float Largura { get; }
        }

        #endregion
    }
}