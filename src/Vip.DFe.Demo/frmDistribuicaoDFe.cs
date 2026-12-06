using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vip.DFe.Demo.Extensions;
using Vip.DFe.Demo.Models;
using Vip.DFe.Demo.Services;
using Vip.DFe.Exception;
using Vip.DFe.NFe.Enum;
using Vip.DFe.Shared.Enum;
using MessageBox = System.Windows.Forms.MessageBox;

namespace Vip.DFe.Demo
{
    public partial class frmDistribuicaoDFe : Form
    {
        #region Propriedades

        private static readonly Color CorLiberado = Color.FromArgb(25, 135, 84);
        private static readonly Color CorAguardando = Color.FromArgb(176, 96, 0);
        private static readonly Color CorErro = Color.FromArgb(192, 57, 43);
        private static readonly Color CorEvento = Color.FromArgb(110, 110, 110);
        private static readonly Color CorDica = Color.DimGray;

        private readonly Configuracao _configuracao;
        private readonly DistribuicaoDemoService _servico;
        private readonly BindingList<DocumentoDistribuidoLinha> _linhas = new BindingList<DocumentoDistribuidoLinha>();

        private CancellationTokenSource _cancelamento;
        private bool _ocupado;
        private bool _permiteParar;
        private bool _recarregando;

        private DocumentoDistribuidoLinha LinhaSelecionada => dgDocumentos.CurrentRow?.DataBoundItem as DocumentoDistribuidoLinha;

        #endregion

        #region Construtores

        public frmDistribuicaoDFe(Configuracao configuracao)
        {
            _configuracao = configuracao ?? throw new ArgumentNullException(nameof(configuracao));

            InitializeComponent();

            dgDocumentos.AutoGenerateColumns = false;
            dgDocumentos.DataSource = _linhas;

            _servico = new DistribuicaoDemoService(_configuracao);
        }

        #endregion

        #region Eventos

        private void frmDistribuicaoDFe_Load(object sender, EventArgs e)
        {
            txtCnpjCpf.Text = _servico.CnpjCpf;
            txtAmbiente.Text = _configuracao.Ambiente == TipoAmbiente.Producao ? "Produção" : "Homologação";
            txtAmbiente.ForeColor = _configuracao.Ambiente == TipoAmbiente.Producao ? CorErro : SystemColors.WindowText;

            RecarregarTudo();
            tmrJanela.Start();
        }

        private void frmDistribuicaoDFe_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_ocupado)
            {
                e.Cancel = true;
                _cancelamento?.Cancel();
                tslStatus.Text = "Aguarde: a chamada em andamento precisa terminar antes de fechar a janela.";
                return;
            }

            tmrJanela.Stop();
        }

        private void tmrJanela_Tick(object sender, EventArgs e)
        {
            AtualizarJanela();
        }

        private void txtCnpjCpf_Leave(object sender, EventArgs e)
        {
            var cnpjCpf = SomenteNumeros(txtCnpjCpf.Text);
            if (cnpjCpf == _servico.CnpjCpf) return;

            _servico.Carregar(cnpjCpf);
            txtCnpjCpf.Text = _servico.CnpjCpf;
            RecarregarTudo();
            tslStatus.Text = $"Estado carregado de {_servico.NomeArquivoEstado}.";
        }

        private void rdbModo_CheckedChanged(object sender, EventArgs e)
        {
            var radio = sender as RadioButton;
            if (radio != null && !radio.Checked) return;

            txtValorConsulta.MaxLength = rdbModoChave.Checked ? 44 : 15;
            txtValorConsulta.Text = "";

            if (rdbModoChave.Checked && LinhaSelecionada?.Chave != null) txtValorConsulta.Text = LinhaSelecionada.Chave;

            AtualizarBotoes();
            if (txtValorConsulta.Enabled) txtValorConsulta.Focus();
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            if (rdbModoNsu.Checked)
                await ConsultarPorNsuAsync();
            else if (rdbModoChave.Checked)
                await ConsultarPorChaveAsync();
            else
                await ConsultarSequenciaAsync(false);
        }

        private async void btnConsultarAteFim_Click(object sender, EventArgs e)
        {
            await ConsultarSequenciaAsync(true);
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            _cancelamento?.Cancel();
            btnParar.Enabled = false;
            tslStatus.Text = "Parando depois da consulta em andamento...";
        }

        private async void btnCiencia_Click(object sender, EventArgs e)
        {
            await ManifestarAsync(NFeTipoManifestacao.CienciaOperacao);
        }

        private async void btnConfirmar_Click(object sender, EventArgs e)
        {
            await ManifestarAsync(NFeTipoManifestacao.ConfirmacaoOperacao);
        }

        private async void btnDesconhecer_Click(object sender, EventArgs e)
        {
            await ManifestarAsync(NFeTipoManifestacao.DesconhecimentoOperacao);
        }

        private async void btnOperacaoNaoRealizada_Click(object sender, EventArgs e)
        {
            await ManifestarAsync(NFeTipoManifestacao.OperacaoNaoRealizada);
        }

        private void txtJustificativa_TextChanged(object sender, EventArgs e)
        {
            var tamanho = txtJustificativa.Text.Trim().Length;
            lblContadorJustificativa.Text = $"{tamanho}/255";
            lblContadorJustificativa.ForeColor = tamanho > 0 && tamanho < 15 ? CorAguardando : CorDica;
        }

        private void btnSalvarXml_Click(object sender, EventArgs e)
        {
            var linha = LinhaSelecionada;
            if (linha == null || string.IsNullOrEmpty(linha.Xml)) return;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Arquivo XML (*.xml)|*.xml";
                dialog.FileName = ObterNomeArquivo(linha);
                dialog.OverwritePrompt = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    // XML original, sem formatação, para preservar a assinatura.
                    File.WriteAllText(dialog.FileName, linha.Xml, new UTF8Encoding(false));
                    tslStatus.Text = $"XML salvo em {dialog.FileName}.";
                }
                catch (System.Exception ex)
                {
                    TratarErro(ex);
                }
            }
        }

        private void btnAbrirPasta_Click(object sender, EventArgs e)
        {
            try
            {
                var linha = LinhaSelecionada;
                if (linha != null && !string.IsNullOrEmpty(linha.CaminhoArquivo) && File.Exists(linha.CaminhoArquivo))
                {
                    Process.Start("explorer.exe", $"/select,\"{linha.CaminhoArquivo}\"");
                    return;
                }

                if (!_configuracao.SalvarArquivos)
                    MessageBox.Show("A opção \"Salvar arquivos\" está desligada na configuração: a lib não grava os XMLs recebidos nesta pasta.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

                var pasta = _servico.ObterPastaRecebidos(linha);
                Process.Start("explorer.exe", $"\"{pasta}\"");
            }
            catch (System.Exception ex)
            {
                TratarErro(ex);
            }
        }

        private void dgDocumentos_SelectionChanged(object sender, EventArgs e)
        {
            if (_recarregando) return;
            MostrarLinha(LinhaSelecionada);
        }

        private void dgDocumentos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            tbcXml.SelectTab(tbpDocumento);
        }

        private void dgDocumentos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgDocumentos.Rows.Count) return;

            var linha = dgDocumentos.Rows[e.RowIndex].DataBoundItem as DocumentoDistribuidoLinha;
            if (linha == null) return;

            if (dgDocumentos.Columns[e.ColumnIndex] == colNsu && e.Value is string nsu)
            {
                var curto = nsu.TrimStart('0');
                e.Value = curto.Length == 0 ? "0" : curto;
                e.FormattingApplied = true;
            }

            Color? cor = null;

            if (linha.EhEvento) cor = CorEvento;

            if (dgDocumentos.Columns[e.ColumnIndex] == colSituacao)
            {
                if (!string.IsNullOrEmpty(linha.Erro) || linha.Cancelada || linha.SituacaoNFe == NFeSituacaoResumoNFe.Denegada)
                    cor = CorErro;
                else if (linha.TipoDocumento == NFeTipoDocumentoDistribuido.NFe)
                    cor = CorLiberado;
                else if (linha.TipoDocumento == NFeTipoDocumentoDistribuido.ResumoNFe && linha.TipoManifestacao == null)
                    cor = CorAguardando;
            }

            if (cor == null) return;

            e.CellStyle.ForeColor = cor.Value;
            e.CellStyle.SelectionForeColor = cor.Value;
        }

        #endregion

        #region Métodos Consulta

        private async Task ConsultarSequenciaAsync(bool ateOFim)
        {
            if (!ValidarInteressado()) return;

            if (_servico.AguardandoJanela)
            {
                MessageBox.Show($"A SEFAZ pede 1 hora de intervalo depois de uma consulta sem documentos novos (cStat 137) ou de consumo indevido (656).\r\n\r\nPróxima consulta permitida: {_servico.Estado.ProximaConsultaPermitida.Value.LocalDateTime:dd/MM/yyyy HH:mm}.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ultimoNsu = txtUltimoNsu.Text.Trim();
            if (ultimoNsu.Length > 0 && (ultimoNsu.Length > 15 || !ultimoNsu.All(char.IsDigit)))
            {
                MessageBox.Show("O último NSU deve ter só números, com até 15 dígitos. Use 0 para recomeçar.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUltimoNsu.Focus();
                return;
            }

            using (_cancelamento = new CancellationTokenSource())
            {
                var token = _cancelamento.Token;
                var progresso = new Progress<string>(mensagem =>
                {
                    tslStatus.Text = mensagem;
                    RecarregarGrid();
                    AtualizarCabecalho(true);
                });

                var mensagemInicial = ateOFim ? "Consultando até o fim (use Parar para interromper)..." : "Consultando a Distribuição DF-e...";
                var resultado = await ExecutarAsync(mensagemInicial, ateOFim, () => _servico.ConsultarAsync(ultimoNsu, ateOFim, progresso, token));
                MostrarResultado(resultado);
            }

            _cancelamento = null;
        }

        private async Task ConsultarPorNsuAsync()
        {
            if (!ValidarInteressado()) return;

            var nsu = txtValorConsulta.Text.Trim();
            if (nsu.Length == 0 || nsu.Length > 15 || !nsu.All(char.IsDigit))
            {
                MessageBox.Show("Informe o NSU a consultar: só números, com até 15 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValorConsulta.Focus();
                return;
            }

            var resultado = await ExecutarAsync($"Consultando o NSU {nsu}...", false, () => _servico.ConsultarPorNsuAsync(nsu));
            MostrarResultado(resultado);
        }

        private async Task ConsultarPorChaveAsync()
        {
            if (!ValidarInteressado()) return;

            var chave = SomenteNumeros(txtValorConsulta.Text);
            if (chave.Length != 44)
            {
                MessageBox.Show("Informe a chave de acesso da NF-e com 44 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValorConsulta.Focus();
                return;
            }

            var resultado = await ExecutarAsync("Consultando a NF-e pela chave...", false, () => _servico.ConsultarPorChaveAsync(chave));
            MostrarResultado(resultado);
        }

        private void MostrarResultado(ResultadoConsultaDistribuicao resultado)
        {
            if (resultado == null) return;

            if (resultado.Rejeitado)
            {
                tslStatus.Text = $"Consulta rejeitada: {resultado.CStat} - {resultado.Motivo}";
                var aviso = resultado.DeveAguardar && _servico.AguardandoJanela
                    ? $"\r\n\r\nPróxima consulta permitida: {_servico.Estado.ProximaConsultaPermitida.Value.LocalDateTime:dd/MM/yyyy HH:mm}."
                    : "";
                MessageBox.Show($"A SEFAZ não aceitou a consulta.\r\n\r\n{resultado.CStat} - {resultado.Motivo}{aviso}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var texto = $"{resultado.DocumentosRecebidos} documento(s) recebido(s) em {resultado.Consultas} consulta(s).";
            if (resultado.Cancelado) texto = "Consulta interrompida. " + texto;

            if (resultado.CStat == 137)
            {
                tslStatus.Text = $"137 - {resultado.Motivo}";
                var proxima = _servico.AguardandoJanela
                    ? $"\r\n\r\nA próxima consulta por último NSU fica liberada às {_servico.Estado.ProximaConsultaPermitida.Value.LocalDateTime:HH:mm}."
                    : "";
                MessageBox.Show($"Nenhum documento novo.\r\n\r\n137 - {resultado.Motivo}{proxima}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (resultado.PossuiMaisDocumentos && !resultado.Cancelado)
                texto += " Ainda há documentos: consulte de novo ou use \"Consultar até o fim\".";
            else if (resultado.DeveAguardar && _servico.AguardandoJanela)
                texto += $" Tudo em dia. Próxima consulta às {_servico.Estado.ProximaConsultaPermitida.Value.LocalDateTime:HH:mm}.";

            tslStatus.Text = texto;
        }

        #endregion

        #region Métodos Manifestação

        private async Task ManifestarAsync(NFeTipoManifestacao tipo)
        {
            var linha = LinhaSelecionada;
            if (linha == null || !linha.PermiteManifestacao) return;

            var justificativa = txtJustificativa.Text.Trim();
            var descricao = DistribuicaoDemoService.DescreverManifestacao(tipo);

            if (tipo == NFeTipoManifestacao.OperacaoNaoRealizada && justificativa.Length < 15)
            {
                MessageBox.Show("Para \"Operação não realizada\" a justificativa é obrigatória, com 15 a 255 caracteres.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJustificativa.Focus();
                return;
            }

            if (tipo == NFeTipoManifestacao.DesconhecimentoOperacao && justificativa.Length > 0 && justificativa.Length < 15)
            {
                MessageBox.Show("A justificativa precisa ter pelo menos 15 caracteres. Se preferir, deixe o campo em branco: no Desconhecimento ela é opcional.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJustificativa.Focus();
                return;
            }

            if (tipo != NFeTipoManifestacao.CienciaOperacao)
            {
                var emitente = string.IsNullOrEmpty(linha.Emitente) ? "" : $"\r\n{linha.Emitente}";
                var pergunta = $"Enviar \"{descricao}\" para a NF-e abaixo?\r\n\r\n{linha.Chave}{emitente}\r\n\r\nEsta é uma manifestação conclusiva.";
                if (MessageBox.Show(pergunta, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            }

            var usaJustificativa = tipo == NFeTipoManifestacao.OperacaoNaoRealizada || tipo == NFeTipoManifestacao.DesconhecimentoOperacao;
            var resposta = await ExecutarAsync($"Enviando {descricao}...", false, () => _servico.ManifestarAsync(linha, tipo, usaJustificativa ? justificativa : null));
            if (resposta == null) return;

            var lote = resposta.Resultado;
            var evento = lote?.RetEvento?.FirstOrDefault()?.InfEvento;

            if (evento != null && (evento.CStat == 135 || evento.CStat == 136))
            {
                txtJustificativa.Clear();
                tslStatus.Text = $"{descricao} registrada. Protocolo {evento.NProt}.";

                var extra = tipo == NFeTipoManifestacao.CienciaOperacao
                    ? "\r\n\r\nO XML completo fica disponível em uma próxima consulta (ou consulte agora pela chave)."
                    : "";
                MessageBox.Show($"{descricao} registrada.\r\n\r\n{evento.CStat} - {evento.xMotivo}\r\nProtocolo: {evento.NProt}{extra}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cStat = evento?.CStat ?? lote?.CStat ?? 0;
            var motivo = evento?.xMotivo ?? lote?.Motivo ?? "Sem retorno da SEFAZ.";
            tslStatus.Text = $"Manifestação não registrada: {cStat} - {motivo}";
            MessageBox.Show($"A SEFAZ não registrou a manifestação.\r\n\r\n{cStat} - {motivo}", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Métodos Privados

        /// <summary>
        ///     Executa uma chamada à SEFAZ com a tela bloqueada (a lib mexe no ServicePointManager global, então
        ///     só uma operação por vez). Exceções seguem o padrão do frmPrincipal.
        /// </summary>
        private async Task<T> ExecutarAsync<T>(string mensagem, bool permiteParar, Func<Task<T>> acao) where T : class
        {
            if (_ocupado) return null;

            DefinirOcupado(true, permiteParar);
            tslStatus.Text = mensagem;
            txtErro.Clear();

            try
            {
                return await acao();
            }
            catch (System.Exception ex)
            {
                TratarErro(ex);
                return null;
            }
            finally
            {
                DefinirOcupado(false, false);
                ExibirUltimaResposta();
                RecarregarGrid();
                AtualizarCabecalho(true);
                AtualizarJanela();
            }
        }

        private void DefinirOcupado(bool ocupado, bool permiteParar)
        {
            _ocupado = ocupado;
            _permiteParar = ocupado && permiteParar;

            // AppStarting deixa claro que dá para clicar em Parar durante o laço.
            Cursor = !ocupado ? Cursors.Default : permiteParar ? Cursors.AppStarting : Cursors.WaitCursor;
            AtualizarBotoes();
        }

        private void TratarErro(System.Exception ex)
        {
            Console.WriteLine(ex);

            if (ex is VipException || ex is ArgumentException || ex is InvalidOperationException)
            {
                tslStatus.Text = ex.Message;
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tbcXml.SelectTab(tbpErro);
            txtErro.Text = ex.Message;
            txtErro.Text += ex.InnerException != null ? "\r\n\r\n" + ex.InnerException.Message : "";
            tslStatus.Text = "Erro: " + ex.Message;
            MessageBox.Show("Houve um erro na comunicação. Veja os detalhes na aba Erro.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool ValidarInteressado()
        {
            var cnpjCpf = SomenteNumeros(txtCnpjCpf.Text);
            if (cnpjCpf != _servico.CnpjCpf) txtCnpjCpf_Leave(txtCnpjCpf, EventArgs.Empty);

            if (cnpjCpf.Length == 11 || cnpjCpf.Length == 14) return true;

            MessageBox.Show("Informe o CNPJ (14 dígitos) ou CPF (11 dígitos) do interessado.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCnpjCpf.Focus();
            return false;
        }

        private void RecarregarTudo()
        {
            RecarregarGrid();
            AtualizarCabecalho(true);
            AtualizarJanela();
            MostrarLinha(LinhaSelecionada);
        }

        private void RecarregarGrid()
        {
            var nsuSelecionado = LinhaSelecionada?.Nsu;

            _recarregando = true;
            try
            {
                _linhas.RaiseListChangedEvents = false;
                _linhas.Clear();
                foreach (var linha in _servico.Estado.Documentos) _linhas.Add(linha);
                _linhas.RaiseListChangedEvents = true;
                _linhas.ResetBindings();

                if (nsuSelecionado != null)
                {
                    var linhaGrid = dgDocumentos.Rows.Cast<DataGridViewRow>().FirstOrDefault(x => (x.DataBoundItem as DocumentoDistribuidoLinha)?.Nsu == nsuSelecionado);
                    if (linhaGrid != null) dgDocumentos.CurrentCell = linhaGrid.Cells[colNsu.Index];
                }
            }
            finally
            {
                _recarregando = false;
            }

            tslQuantidade.Text = $"{_linhas.Count} documento(s)";
            MostrarLinha(LinhaSelecionada);
        }

        private void AtualizarCabecalho(bool incluirNsu)
        {
            var estado = _servico.Estado;
            if (incluirNsu) txtUltimoNsu.Text = estado.UltimoNsu;
            txtMaxNsu.Text = estado.MaxNsu;
            tslArquivoEstado.Text = _servico.NomeArquivoEstado;

            lblUltimaResposta.Text = estado.UltimaConsulta.HasValue
                ? $"Última resposta em {estado.UltimaConsulta.Value.LocalDateTime:dd/MM HH:mm}:  {estado.UltimoCStat} - {estado.UltimoMotivo}"
                : "Nenhuma consulta feita ainda para este CNPJ/CPF.";
        }

        private void AtualizarJanela()
        {
            if (_servico.AguardandoJanela)
            {
                lblProximaConsulta.Text = $"Próxima consulta permitida: {_servico.Estado.ProximaConsultaPermitida.Value.LocalDateTime:dd/MM HH:mm}";
                lblProximaConsulta.ForeColor = CorAguardando;
            }
            else
            {
                lblProximaConsulta.Text = "Consulta liberada";
                lblProximaConsulta.ForeColor = CorLiberado;
            }

            AtualizarBotoes();
        }

        private void AtualizarBotoes()
        {
            var livre = !_ocupado;
            var linha = LinhaSelecionada;
            var podeManifestar = livre && linha != null && linha.PermiteManifestacao;

            btnConsultar.Enabled = livre && !(rdbModoUltimoNsu.Checked && _servico.AguardandoJanela);
            btnConsultarAteFim.Enabled = livre && !_servico.AguardandoJanela;
            btnParar.Enabled = _permiteParar && _cancelamento != null && !_cancelamento.IsCancellationRequested;

            txtCnpjCpf.Enabled = livre;
            txtUltimoNsu.Enabled = livre;
            rdbModoUltimoNsu.Enabled = livre;
            rdbModoNsu.Enabled = livre;
            rdbModoChave.Enabled = livre;
            txtValorConsulta.Enabled = livre && !rdbModoUltimoNsu.Checked;

            btnCiencia.Enabled = podeManifestar;
            btnConfirmar.Enabled = podeManifestar;
            btnDesconhecer.Enabled = podeManifestar;
            btnOperacaoNaoRealizada.Enabled = podeManifestar;
            txtJustificativa.Enabled = livre;

            btnSalvarXml.Enabled = livre && linha != null && !string.IsNullOrEmpty(linha.Xml);
            btnAbrirPasta.Enabled = livre;
        }

        private void MostrarLinha(DocumentoDistribuidoLinha linha)
        {
            if (linha == null)
                txtDocumento.Text = "";
            else if (!string.IsNullOrEmpty(linha.Xml))
                txtDocumento.Text = FormatarXml(linha.Xml);
            else
                txtDocumento.Text = linha.Erro ?? "";

            lblDicaManifestacao.ForeColor = CorDica;
            lblDicaManifestacao.Text = ObterDica(linha);
            if (linha != null && (!string.IsNullOrEmpty(linha.Erro) || linha.Cancelada)) lblDicaManifestacao.ForeColor = CorErro;

            AtualizarBotoes();
        }

        private static string ObterDica(DocumentoDistribuidoLinha linha)
        {
            if (linha == null) return "Selecione um resumo ou uma NF-e na lista para manifestar.";
            if (!string.IsNullOrEmpty(linha.Erro)) return "Não foi possível ler este documento: " + linha.Erro;
            if (linha.EhEvento) return "Eventos não recebem manifestação. Selecione o resumo ou a NF-e da mesma chave.";
            if (!linha.PermiteManifestacao) return "Este documento não aceita manifestação.";
            if (linha.Cancelada) return "NF-e cancelada pelo emitente: a SEFAZ pode recusar a manifestação.";

            var conclusiva = linha.TipoManifestacao.HasValue && linha.TipoManifestacao != NFeTipoManifestacao.CienciaOperacao;
            if (conclusiva) return $"Manifestação concluída: {linha.Manifestacao}.";

            if (linha.TipoDocumento == NFeTipoDocumentoDistribuido.ResumoNFe)
                return linha.TipoManifestacao == NFeTipoManifestacao.CienciaOperacao
                    ? "Ciência registrada. O XML completo chega numa próxima consulta (ou consulte pela chave)."
                    : "Dê Ciência para liberar o XML completo, ou já informe a conclusão da operação.";

            return "XML completo recebido. Falta a manifestação conclusiva.";
        }

        private void ExibirUltimaResposta()
        {
            txtEnvio.Text = FormatarXml(_servico.UltimoEnvio);
            txtRetorno.Text = FormatarXml(_servico.UltimoRetorno);
            txtEnvelopeSoap.Text = FormatarXml(_servico.UltimoEnvelopeSoap);
        }

        private static string FormatarXml(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) return "";

            var formatado = xml.FormatarXml();
            return formatado == "Erro ao formatar XML!" ? xml : formatado;
        }

        private static string ObterNomeArquivo(DocumentoDistribuidoLinha linha)
        {
            switch (linha.TipoDocumento)
            {
                case NFeTipoDocumentoDistribuido.NFe:
                    return $"{linha.Chave}-procNFe.xml";
                case NFeTipoDocumentoDistribuido.ResumoNFe:
                    return $"{linha.Chave}-resNFe.xml";
                case NFeTipoDocumentoDistribuido.Evento:
                    return $"{linha.Chave}_{linha.TipoEvento}_{linha.SequencialEvento.GetValueOrDefault(1):00}-procEventoNFe.xml";
                case NFeTipoDocumentoDistribuido.ResumoEvento:
                    return $"{linha.Chave}_{linha.TipoEvento}_{linha.SequencialEvento.GetValueOrDefault(1):00}-resEvento.xml";
                default:
                    return $"NSU-{linha.Nsu}.xml";
            }
        }

        private static string SomenteNumeros(string valor)
        {
            return string.IsNullOrEmpty(valor) ? "" : new string(valor.Where(char.IsDigit).ToArray());
        }

        #endregion
    }
}