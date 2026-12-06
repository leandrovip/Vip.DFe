namespace Vip.DFe.Demo
{
    partial class frmDistribuicaoDFe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ssStatus = new System.Windows.Forms.StatusStrip();
            this.tslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslQuantidade = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslArquivoEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.spcPrincipal = new System.Windows.Forms.SplitContainer();
            this.dgDocumentos = new System.Windows.Forms.DataGridView();
            this.colNsu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmitente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCnpj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmissao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSituacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colManifestacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSeparadorManifestacao = new System.Windows.Forms.Panel();
            this.gpbManifestacao = new System.Windows.Forms.GroupBox();
            this.btnCiencia = new System.Windows.Forms.Button();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnDesconhecer = new System.Windows.Forms.Button();
            this.btnOperacaoNaoRealizada = new System.Windows.Forms.Button();
            this.lblDicaManifestacao = new System.Windows.Forms.Label();
            this.lblJustificativa = new System.Windows.Forms.Label();
            this.txtJustificativa = new System.Windows.Forms.TextBox();
            this.lblContadorJustificativa = new System.Windows.Forms.Label();
            this.btnSalvarXml = new System.Windows.Forms.Button();
            this.btnAbrirPasta = new System.Windows.Forms.Button();
            this.tbcXml = new System.Windows.Forms.TabControl();
            this.tbpDocumento = new System.Windows.Forms.TabPage();
            this.txtDocumento = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tbpEnvio = new System.Windows.Forms.TabPage();
            this.txtEnvio = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tbpRetorno = new System.Windows.Forms.TabPage();
            this.txtRetorno = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tbpSoap = new System.Windows.Forms.TabPage();
            this.txtEnvelopeSoap = new FastColoredTextBoxNS.FastColoredTextBox();
            this.tbpErro = new System.Windows.Forms.TabPage();
            this.txtErro = new FastColoredTextBoxNS.FastColoredTextBox();
            this.pnlSeparadorConsulta = new System.Windows.Forms.Panel();
            this.gpbConsulta = new System.Windows.Forms.GroupBox();
            this.lblCnpjCpf = new System.Windows.Forms.Label();
            this.txtCnpjCpf = new System.Windows.Forms.TextBox();
            this.lblAmbiente = new System.Windows.Forms.Label();
            this.txtAmbiente = new System.Windows.Forms.TextBox();
            this.lblUltimoNsu = new System.Windows.Forms.Label();
            this.txtUltimoNsu = new System.Windows.Forms.TextBox();
            this.lblMaxNsu = new System.Windows.Forms.Label();
            this.txtMaxNsu = new System.Windows.Forms.TextBox();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnConsultarAteFim = new System.Windows.Forms.Button();
            this.btnParar = new System.Windows.Forms.Button();
            this.lblModo = new System.Windows.Forms.Label();
            this.rdbModoUltimoNsu = new System.Windows.Forms.RadioButton();
            this.rdbModoNsu = new System.Windows.Forms.RadioButton();
            this.rdbModoChave = new System.Windows.Forms.RadioButton();
            this.txtValorConsulta = new System.Windows.Forms.TextBox();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblProximaConsulta = new System.Windows.Forms.Label();
            this.lblUltimaResposta = new System.Windows.Forms.Label();
            this.tmrJanela = new System.Windows.Forms.Timer(this.components);
            this.ttpDicas = new System.Windows.Forms.ToolTip(this.components);
            this.ssStatus.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spcPrincipal)).BeginInit();
            this.spcPrincipal.Panel1.SuspendLayout();
            this.spcPrincipal.Panel2.SuspendLayout();
            this.spcPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDocumentos)).BeginInit();
            this.gpbManifestacao.SuspendLayout();
            this.tbcXml.SuspendLayout();
            this.tbpDocumento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDocumento)).BeginInit();
            this.tbpEnvio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEnvio)).BeginInit();
            this.tbpRetorno.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRetorno)).BeginInit();
            this.tbpSoap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEnvelopeSoap)).BeginInit();
            this.tbpErro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtErro)).BeginInit();
            this.gpbConsulta.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            //
            // ssStatus
            //
            this.ssStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslStatus,
            this.tslQuantidade,
            this.tslArquivoEstado});
            this.ssStatus.Location = new System.Drawing.Point(0, 678);
            this.ssStatus.Name = "ssStatus";
            this.ssStatus.Size = new System.Drawing.Size(1264, 22);
            this.ssStatus.TabIndex = 2;
            //
            // tslStatus
            //
            this.tslStatus.Name = "tslStatus";
            this.tslStatus.Size = new System.Drawing.Size(1003, 17);
            this.tslStatus.Spring = true;
            this.tslStatus.Text = "Pronto.";
            this.tslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tslQuantidade
            //
            this.tslQuantidade.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tslQuantidade.Name = "tslQuantidade";
            this.tslQuantidade.Size = new System.Drawing.Size(90, 17);
            this.tslQuantidade.Text = "0 documento(s)";
            //
            // tslArquivoEstado
            //
            this.tslArquivoEstado.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tslArquivoEstado.ForeColor = System.Drawing.Color.DimGray;
            this.tslArquivoEstado.Name = "tslArquivoEstado";
            this.tslArquivoEstado.Size = new System.Drawing.Size(156, 17);
            this.tslArquivoEstado.Text = "distribuicao-.json";
            //
            // pnlConteudo
            //
            this.pnlConteudo.Controls.Add(this.spcPrincipal);
            this.pnlConteudo.Controls.Add(this.pnlSeparadorConsulta);
            this.pnlConteudo.Controls.Add(this.gpbConsulta);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(0, 0);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this.pnlConteudo.Size = new System.Drawing.Size(1264, 678);
            this.pnlConteudo.TabIndex = 0;
            //
            // spcPrincipal
            //
            this.spcPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spcPrincipal.Location = new System.Drawing.Point(10, 164);
            this.spcPrincipal.Name = "spcPrincipal";
            this.spcPrincipal.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // spcPrincipal.Panel1
            //
            this.spcPrincipal.Panel1.Controls.Add(this.dgDocumentos);
            this.spcPrincipal.Panel1.Controls.Add(this.pnlSeparadorManifestacao);
            this.spcPrincipal.Panel1.Controls.Add(this.gpbManifestacao);
            this.spcPrincipal.Panel1MinSize = 220;
            //
            // spcPrincipal.Panel2
            //
            this.spcPrincipal.Panel2.Controls.Add(this.tbcXml);
            this.spcPrincipal.Panel2MinSize = 120;
            this.spcPrincipal.Size = new System.Drawing.Size(1244, 508);
            this.spcPrincipal.SplitterDistance = 330;
            this.spcPrincipal.SplitterWidth = 6;
            this.spcPrincipal.TabIndex = 2;
            //
            // dgDocumentos
            //
            this.dgDocumentos.AllowUserToAddRows = false;
            this.dgDocumentos.AllowUserToDeleteRows = false;
            this.dgDocumentos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.dgDocumentos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDocumentos.BackgroundColor = System.Drawing.Color.White;
            this.dgDocumentos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgDocumentos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDocumentos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDocumentos.ColumnHeadersHeight = 30;
            this.dgDocumentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDocumentos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNsu,
            this.colTipo,
            this.colEmitente,
            this.colCnpj,
            this.colChave,
            this.colEmissao,
            this.colValor,
            this.colSituacao,
            this.colManifestacao});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDocumentos.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgDocumentos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDocumentos.EnableHeadersVisualStyles = false;
            this.dgDocumentos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(229)))), ((int)(((byte)(235)))));
            this.dgDocumentos.Location = new System.Drawing.Point(0, 0);
            this.dgDocumentos.MultiSelect = false;
            this.dgDocumentos.Name = "dgDocumentos";
            this.dgDocumentos.ReadOnly = true;
            this.dgDocumentos.RowHeadersVisible = false;
            this.dgDocumentos.RowTemplate.Height = 24;
            this.dgDocumentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDocumentos.Size = new System.Drawing.Size(1244, 224);
            this.dgDocumentos.TabIndex = 0;
            this.dgDocumentos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDocumentos_CellDoubleClick);
            this.dgDocumentos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgDocumentos_CellFormatting);
            this.dgDocumentos.SelectionChanged += new System.EventHandler(this.dgDocumentos_SelectionChanged);
            //
            // colNsu
            //
            this.colNsu.DataPropertyName = "Nsu";
            this.colNsu.HeaderText = "NSU";
            this.colNsu.Name = "colNsu";
            this.colNsu.ReadOnly = true;
            this.colNsu.ToolTipText = "Número sequencial único do documento no Ambiente Nacional (exibido sem os zeros à esquerda).";
            this.colNsu.Width = 80;
            //
            // colTipo
            //
            this.colTipo.DataPropertyName = "Tipo";
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            this.colTipo.Width = 98;
            //
            // colEmitente
            //
            this.colEmitente.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colEmitente.DataPropertyName = "Emitente";
            this.colEmitente.FillWeight = 40F;
            this.colEmitente.HeaderText = "Emitente";
            this.colEmitente.MinimumWidth = 100;
            this.colEmitente.Name = "colEmitente";
            this.colEmitente.ReadOnly = true;
            //
            // colCnpj
            //
            this.colCnpj.DataPropertyName = "CnpjEmitente";
            this.colCnpj.HeaderText = "CNPJ/CPF";
            this.colCnpj.Name = "colCnpj";
            this.colCnpj.ReadOnly = true;
            this.colCnpj.Width = 110;
            //
            // colChave
            //
            this.colChave.DataPropertyName = "Chave";
            this.colChave.HeaderText = "Chave de acesso";
            this.colChave.Name = "colChave";
            this.colChave.ReadOnly = true;
            this.colChave.Width = 335;
            //
            // colEmissao
            //
            this.colEmissao.DataPropertyName = "Emissao";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy HH:mm";
            this.colEmissao.DefaultCellStyle = dataGridViewCellStyle4;
            this.colEmissao.HeaderText = "Emissão";
            this.colEmissao.Name = "colEmissao";
            this.colEmissao.ReadOnly = true;
            this.colEmissao.Width = 115;
            //
            // colValor
            //
            this.colValor.DataPropertyName = "Valor";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.colValor.DefaultCellStyle = dataGridViewCellStyle5;
            this.colValor.HeaderText = "Valor (R$)";
            this.colValor.Name = "colValor";
            this.colValor.ReadOnly = true;
            this.colValor.Width = 85;
            //
            // colSituacao
            //
            this.colSituacao.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSituacao.DataPropertyName = "Situacao";
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.colSituacao.DefaultCellStyle = dataGridViewCellStyle6;
            this.colSituacao.FillWeight = 60F;
            this.colSituacao.HeaderText = "Situação";
            this.colSituacao.MinimumWidth = 175;
            this.colSituacao.Name = "colSituacao";
            this.colSituacao.ReadOnly = true;
            //
            // colManifestacao
            //
            this.colManifestacao.DataPropertyName = "Manifestacao";
            this.colManifestacao.HeaderText = "Manifestação";
            this.colManifestacao.Name = "colManifestacao";
            this.colManifestacao.ReadOnly = true;
            this.colManifestacao.Width = 140;
            //
            // pnlSeparadorManifestacao
            //
            this.pnlSeparadorManifestacao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSeparadorManifestacao.Location = new System.Drawing.Point(0, 224);
            this.pnlSeparadorManifestacao.Name = "pnlSeparadorManifestacao";
            this.pnlSeparadorManifestacao.Size = new System.Drawing.Size(1244, 6);
            this.pnlSeparadorManifestacao.TabIndex = 1;
            //
            // gpbManifestacao
            //
            this.gpbManifestacao.Controls.Add(this.btnCiencia);
            this.gpbManifestacao.Controls.Add(this.btnConfirmar);
            this.gpbManifestacao.Controls.Add(this.btnDesconhecer);
            this.gpbManifestacao.Controls.Add(this.btnOperacaoNaoRealizada);
            this.gpbManifestacao.Controls.Add(this.lblDicaManifestacao);
            this.gpbManifestacao.Controls.Add(this.lblJustificativa);
            this.gpbManifestacao.Controls.Add(this.txtJustificativa);
            this.gpbManifestacao.Controls.Add(this.lblContadorJustificativa);
            this.gpbManifestacao.Controls.Add(this.btnSalvarXml);
            this.gpbManifestacao.Controls.Add(this.btnAbrirPasta);
            this.gpbManifestacao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gpbManifestacao.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.gpbManifestacao.Location = new System.Drawing.Point(0, 230);
            this.gpbManifestacao.Name = "gpbManifestacao";
            this.gpbManifestacao.Size = new System.Drawing.Size(1244, 100);
            this.gpbManifestacao.TabIndex = 2;
            this.gpbManifestacao.TabStop = false;
            this.gpbManifestacao.Text = "Manifestação do destinatário";
            //
            // btnCiencia
            //
            this.btnCiencia.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnCiencia.Location = new System.Drawing.Point(12, 22);
            this.btnCiencia.Name = "btnCiencia";
            this.btnCiencia.Size = new System.Drawing.Size(110, 30);
            this.btnCiencia.TabIndex = 0;
            this.btnCiencia.Text = "Ciência";
            this.ttpDicas.SetToolTip(this.btnCiencia, "Ciência da operação (210210): libera o XML completo da NF-e na próxima consulta.");
            this.btnCiencia.UseVisualStyleBackColor = true;
            this.btnCiencia.Click += new System.EventHandler(this.btnCiencia_Click);
            //
            // btnConfirmar
            //
            this.btnConfirmar.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnConfirmar.Location = new System.Drawing.Point(128, 22);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(150, 30);
            this.btnConfirmar.TabIndex = 1;
            this.btnConfirmar.Text = "Confirmar operação";
            this.ttpDicas.SetToolTip(this.btnConfirmar, "Confirmação da operação (210200): a mercadoria foi recebida.");
            this.btnConfirmar.UseVisualStyleBackColor = true;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            //
            // btnDesconhecer
            //
            this.btnDesconhecer.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnDesconhecer.Location = new System.Drawing.Point(284, 22);
            this.btnDesconhecer.Name = "btnDesconhecer";
            this.btnDesconhecer.Size = new System.Drawing.Size(110, 30);
            this.btnDesconhecer.TabIndex = 2;
            this.btnDesconhecer.Text = "Desconhecer";
            this.ttpDicas.SetToolTip(this.btnDesconhecer, "Desconhecimento da operação (210220): você não reconhece esta NF-e. Justificativa opcional.");
            this.btnDesconhecer.UseVisualStyleBackColor = true;
            this.btnDesconhecer.Click += new System.EventHandler(this.btnDesconhecer_Click);
            //
            // btnOperacaoNaoRealizada
            //
            this.btnOperacaoNaoRealizada.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnOperacaoNaoRealizada.Location = new System.Drawing.Point(400, 22);
            this.btnOperacaoNaoRealizada.Name = "btnOperacaoNaoRealizada";
            this.btnOperacaoNaoRealizada.Size = new System.Drawing.Size(170, 30);
            this.btnOperacaoNaoRealizada.TabIndex = 3;
            this.btnOperacaoNaoRealizada.Text = "Operação não realizada";
            this.ttpDicas.SetToolTip(this.btnOperacaoNaoRealizada, "Operação não realizada (210240): exige justificativa de 15 a 255 caracteres.");
            this.btnOperacaoNaoRealizada.UseVisualStyleBackColor = true;
            this.btnOperacaoNaoRealizada.Click += new System.EventHandler(this.btnOperacaoNaoRealizada_Click);
            //
            // lblDicaManifestacao
            //
            this.lblDicaManifestacao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDicaManifestacao.AutoEllipsis = true;
            this.lblDicaManifestacao.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblDicaManifestacao.ForeColor = System.Drawing.Color.DimGray;
            this.lblDicaManifestacao.Location = new System.Drawing.Point(584, 22);
            this.lblDicaManifestacao.Name = "lblDicaManifestacao";
            this.lblDicaManifestacao.Size = new System.Drawing.Size(490, 30);
            this.lblDicaManifestacao.TabIndex = 4;
            this.lblDicaManifestacao.Text = "Selecione um resumo ou uma NF-e na lista para manifestar.";
            this.lblDicaManifestacao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblJustificativa
            //
            this.lblJustificativa.AutoSize = true;
            this.lblJustificativa.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblJustificativa.Location = new System.Drawing.Point(12, 65);
            this.lblJustificativa.Name = "lblJustificativa";
            this.lblJustificativa.Size = new System.Drawing.Size(78, 14);
            this.lblJustificativa.TabIndex = 5;
            this.lblJustificativa.Text = "Justificativa";
            //
            // txtJustificativa
            //
            this.txtJustificativa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtJustificativa.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtJustificativa.Location = new System.Drawing.Point(100, 62);
            this.txtJustificativa.MaxLength = 255;
            this.txtJustificativa.Name = "txtJustificativa";
            this.txtJustificativa.Size = new System.Drawing.Size(910, 22);
            this.txtJustificativa.TabIndex = 6;
            this.ttpDicas.SetToolTip(this.txtJustificativa, "15 a 255 caracteres. Obrigatória para Operação não realizada; opcional para Desconhecer.");
            this.txtJustificativa.TextChanged += new System.EventHandler(this.txtJustificativa_TextChanged);
            //
            // lblContadorJustificativa
            //
            this.lblContadorJustificativa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContadorJustificativa.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblContadorJustificativa.ForeColor = System.Drawing.Color.DimGray;
            this.lblContadorJustificativa.Location = new System.Drawing.Point(1016, 65);
            this.lblContadorJustificativa.Name = "lblContadorJustificativa";
            this.lblContadorJustificativa.Size = new System.Drawing.Size(58, 14);
            this.lblContadorJustificativa.TabIndex = 7;
            this.lblContadorJustificativa.Text = "0/255";
            this.lblContadorJustificativa.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnSalvarXml
            //
            this.btnSalvarXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalvarXml.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnSalvarXml.Location = new System.Drawing.Point(1082, 22);
            this.btnSalvarXml.Name = "btnSalvarXml";
            this.btnSalvarXml.Size = new System.Drawing.Size(150, 30);
            this.btnSalvarXml.TabIndex = 8;
            this.btnSalvarXml.Text = "Salvar XML...";
            this.btnSalvarXml.UseVisualStyleBackColor = true;
            this.btnSalvarXml.Click += new System.EventHandler(this.btnSalvarXml_Click);
            //
            // btnAbrirPasta
            //
            this.btnAbrirPasta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAbrirPasta.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnAbrirPasta.Location = new System.Drawing.Point(1082, 58);
            this.btnAbrirPasta.Name = "btnAbrirPasta";
            this.btnAbrirPasta.Size = new System.Drawing.Size(150, 30);
            this.btnAbrirPasta.TabIndex = 9;
            this.btnAbrirPasta.Text = "Abrir pasta Recebidos";
            this.ttpDicas.SetToolTip(this.btnAbrirPasta, "Pasta onde a lib grava as NF-e e eventos completos recebidos (Arquivos > Salvar).");
            this.btnAbrirPasta.UseVisualStyleBackColor = true;
            this.btnAbrirPasta.Click += new System.EventHandler(this.btnAbrirPasta_Click);
            //
            // tbcXml
            //
            this.tbcXml.Controls.Add(this.tbpDocumento);
            this.tbcXml.Controls.Add(this.tbpEnvio);
            this.tbcXml.Controls.Add(this.tbpRetorno);
            this.tbcXml.Controls.Add(this.tbpSoap);
            this.tbcXml.Controls.Add(this.tbpErro);
            this.tbcXml.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcXml.Location = new System.Drawing.Point(0, 0);
            this.tbcXml.Name = "tbcXml";
            this.tbcXml.SelectedIndex = 0;
            this.tbcXml.Size = new System.Drawing.Size(1244, 172);
            this.tbcXml.TabIndex = 0;
            //
            // tbpDocumento
            //
            this.tbpDocumento.Controls.Add(this.txtDocumento);
            this.tbpDocumento.Location = new System.Drawing.Point(4, 23);
            this.tbpDocumento.Name = "tbpDocumento";
            this.tbpDocumento.Padding = new System.Windows.Forms.Padding(3);
            this.tbpDocumento.Size = new System.Drawing.Size(1236, 145);
            this.tbpDocumento.TabIndex = 0;
            this.tbpDocumento.Text = "Documento";
            this.tbpDocumento.UseVisualStyleBackColor = true;
            //
            // txtDocumento
            //
            this.txtDocumento.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.txtDocumento.BackBrush = null;
            this.txtDocumento.CharHeight = 14;
            this.txtDocumento.CharWidth = 8;
            this.txtDocumento.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDocumento.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtDocumento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDocumento.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtDocumento.IsReplaceMode = false;
            this.txtDocumento.Language = FastColoredTextBoxNS.Language.XML;
            this.txtDocumento.Location = new System.Drawing.Point(3, 3);
            this.txtDocumento.Name = "txtDocumento";
            this.txtDocumento.Paddings = new System.Windows.Forms.Padding(0);
            this.txtDocumento.ReadOnly = true;
            this.txtDocumento.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.txtDocumento.Size = new System.Drawing.Size(1230, 139);
            this.txtDocumento.TabIndex = 0;
            this.txtDocumento.Zoom = 100;
            //
            // tbpEnvio
            //
            this.tbpEnvio.Controls.Add(this.txtEnvio);
            this.tbpEnvio.Location = new System.Drawing.Point(4, 23);
            this.tbpEnvio.Name = "tbpEnvio";
            this.tbpEnvio.Padding = new System.Windows.Forms.Padding(3);
            this.tbpEnvio.Size = new System.Drawing.Size(1236, 145);
            this.tbpEnvio.TabIndex = 1;
            this.tbpEnvio.Text = "Envio";
            this.tbpEnvio.UseVisualStyleBackColor = true;
            //
            // txtEnvio
            //
            this.txtEnvio.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.txtEnvio.BackBrush = null;
            this.txtEnvio.CharHeight = 14;
            this.txtEnvio.CharWidth = 8;
            this.txtEnvio.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEnvio.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtEnvio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEnvio.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtEnvio.IsReplaceMode = false;
            this.txtEnvio.Language = FastColoredTextBoxNS.Language.XML;
            this.txtEnvio.Location = new System.Drawing.Point(3, 3);
            this.txtEnvio.Name = "txtEnvio";
            this.txtEnvio.Paddings = new System.Windows.Forms.Padding(0);
            this.txtEnvio.ReadOnly = true;
            this.txtEnvio.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.txtEnvio.Size = new System.Drawing.Size(1230, 139);
            this.txtEnvio.TabIndex = 0;
            this.txtEnvio.Zoom = 100;
            //
            // tbpRetorno
            //
            this.tbpRetorno.Controls.Add(this.txtRetorno);
            this.tbpRetorno.Location = new System.Drawing.Point(4, 23);
            this.tbpRetorno.Name = "tbpRetorno";
            this.tbpRetorno.Padding = new System.Windows.Forms.Padding(3);
            this.tbpRetorno.Size = new System.Drawing.Size(1236, 145);
            this.tbpRetorno.TabIndex = 2;
            this.tbpRetorno.Text = "Retorno";
            this.tbpRetorno.UseVisualStyleBackColor = true;
            //
            // txtRetorno
            //
            this.txtRetorno.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.txtRetorno.BackBrush = null;
            this.txtRetorno.CharHeight = 14;
            this.txtRetorno.CharWidth = 8;
            this.txtRetorno.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRetorno.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtRetorno.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRetorno.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtRetorno.IsReplaceMode = false;
            this.txtRetorno.Language = FastColoredTextBoxNS.Language.XML;
            this.txtRetorno.Location = new System.Drawing.Point(3, 3);
            this.txtRetorno.Name = "txtRetorno";
            this.txtRetorno.Paddings = new System.Windows.Forms.Padding(0);
            this.txtRetorno.ReadOnly = true;
            this.txtRetorno.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.txtRetorno.Size = new System.Drawing.Size(1230, 139);
            this.txtRetorno.TabIndex = 0;
            this.txtRetorno.Zoom = 100;
            //
            // tbpSoap
            //
            this.tbpSoap.Controls.Add(this.txtEnvelopeSoap);
            this.tbpSoap.Location = new System.Drawing.Point(4, 23);
            this.tbpSoap.Name = "tbpSoap";
            this.tbpSoap.Padding = new System.Windows.Forms.Padding(3);
            this.tbpSoap.Size = new System.Drawing.Size(1236, 145);
            this.tbpSoap.TabIndex = 3;
            this.tbpSoap.Text = "SOAP";
            this.tbpSoap.UseVisualStyleBackColor = true;
            //
            // txtEnvelopeSoap
            //
            this.txtEnvelopeSoap.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.txtEnvelopeSoap.BackBrush = null;
            this.txtEnvelopeSoap.CharHeight = 14;
            this.txtEnvelopeSoap.CharWidth = 8;
            this.txtEnvelopeSoap.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEnvelopeSoap.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtEnvelopeSoap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEnvelopeSoap.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtEnvelopeSoap.IsReplaceMode = false;
            this.txtEnvelopeSoap.Language = FastColoredTextBoxNS.Language.XML;
            this.txtEnvelopeSoap.Location = new System.Drawing.Point(3, 3);
            this.txtEnvelopeSoap.Name = "txtEnvelopeSoap";
            this.txtEnvelopeSoap.Paddings = new System.Windows.Forms.Padding(0);
            this.txtEnvelopeSoap.ReadOnly = true;
            this.txtEnvelopeSoap.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.txtEnvelopeSoap.Size = new System.Drawing.Size(1230, 139);
            this.txtEnvelopeSoap.TabIndex = 0;
            this.txtEnvelopeSoap.Zoom = 100;
            //
            // tbpErro
            //
            this.tbpErro.Controls.Add(this.txtErro);
            this.tbpErro.Location = new System.Drawing.Point(4, 23);
            this.tbpErro.Name = "tbpErro";
            this.tbpErro.Padding = new System.Windows.Forms.Padding(3);
            this.tbpErro.Size = new System.Drawing.Size(1236, 145);
            this.tbpErro.TabIndex = 4;
            this.tbpErro.Text = "Erro";
            this.tbpErro.UseVisualStyleBackColor = true;
            //
            // txtErro
            //
            this.txtErro.AutoScrollMinSize = new System.Drawing.Size(27, 14);
            this.txtErro.BackBrush = null;
            this.txtErro.CharHeight = 14;
            this.txtErro.CharWidth = 8;
            this.txtErro.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtErro.DisabledColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtErro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtErro.Font = new System.Drawing.Font("Courier New", 9.75F);
            this.txtErro.IsReplaceMode = false;
            this.txtErro.Location = new System.Drawing.Point(3, 3);
            this.txtErro.Name = "txtErro";
            this.txtErro.Paddings = new System.Windows.Forms.Padding(0);
            this.txtErro.ReadOnly = true;
            this.txtErro.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.txtErro.Size = new System.Drawing.Size(1230, 139);
            this.txtErro.TabIndex = 0;
            this.txtErro.WordWrap = true;
            this.txtErro.Zoom = 100;
            //
            // pnlSeparadorConsulta
            //
            this.pnlSeparadorConsulta.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSeparadorConsulta.Location = new System.Drawing.Point(10, 158);
            this.pnlSeparadorConsulta.Name = "pnlSeparadorConsulta";
            this.pnlSeparadorConsulta.Size = new System.Drawing.Size(1244, 6);
            this.pnlSeparadorConsulta.TabIndex = 1;
            //
            // gpbConsulta
            //
            this.gpbConsulta.Controls.Add(this.lblCnpjCpf);
            this.gpbConsulta.Controls.Add(this.txtCnpjCpf);
            this.gpbConsulta.Controls.Add(this.lblAmbiente);
            this.gpbConsulta.Controls.Add(this.txtAmbiente);
            this.gpbConsulta.Controls.Add(this.lblUltimoNsu);
            this.gpbConsulta.Controls.Add(this.txtUltimoNsu);
            this.gpbConsulta.Controls.Add(this.lblMaxNsu);
            this.gpbConsulta.Controls.Add(this.txtMaxNsu);
            this.gpbConsulta.Controls.Add(this.btnConsultar);
            this.gpbConsulta.Controls.Add(this.btnConsultarAteFim);
            this.gpbConsulta.Controls.Add(this.btnParar);
            this.gpbConsulta.Controls.Add(this.lblModo);
            this.gpbConsulta.Controls.Add(this.rdbModoUltimoNsu);
            this.gpbConsulta.Controls.Add(this.rdbModoNsu);
            this.gpbConsulta.Controls.Add(this.rdbModoChave);
            this.gpbConsulta.Controls.Add(this.txtValorConsulta);
            this.gpbConsulta.Controls.Add(this.pnlStatus);
            this.gpbConsulta.Dock = System.Windows.Forms.DockStyle.Top;
            this.gpbConsulta.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.gpbConsulta.Location = new System.Drawing.Point(10, 8);
            this.gpbConsulta.Name = "gpbConsulta";
            this.gpbConsulta.Size = new System.Drawing.Size(1244, 150);
            this.gpbConsulta.TabIndex = 0;
            this.gpbConsulta.TabStop = false;
            this.gpbConsulta.Text = "Consulta";
            //
            // lblCnpjCpf
            //
            this.lblCnpjCpf.AutoSize = true;
            this.lblCnpjCpf.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblCnpjCpf.Location = new System.Drawing.Point(12, 22);
            this.lblCnpjCpf.Name = "lblCnpjCpf";
            this.lblCnpjCpf.Size = new System.Drawing.Size(126, 14);
            this.lblCnpjCpf.TabIndex = 0;
            this.lblCnpjCpf.Text = "CNPJ/CPF interessado";
            //
            // txtCnpjCpf
            //
            this.txtCnpjCpf.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtCnpjCpf.Location = new System.Drawing.Point(15, 40);
            this.txtCnpjCpf.MaxLength = 18;
            this.txtCnpjCpf.Name = "txtCnpjCpf";
            this.txtCnpjCpf.Size = new System.Drawing.Size(140, 22);
            this.txtCnpjCpf.TabIndex = 1;
            this.ttpDicas.SetToolTip(this.txtCnpjCpf, "Quem recebe os documentos. Cada CNPJ/CPF tem a sua própria sequência de NSU.");
            this.txtCnpjCpf.Leave += new System.EventHandler(this.txtCnpjCpf_Leave);
            //
            // lblAmbiente
            //
            this.lblAmbiente.AutoSize = true;
            this.lblAmbiente.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblAmbiente.Location = new System.Drawing.Point(164, 22);
            this.lblAmbiente.Name = "lblAmbiente";
            this.lblAmbiente.Size = new System.Drawing.Size(56, 14);
            this.lblAmbiente.TabIndex = 2;
            this.lblAmbiente.Text = "Ambiente";
            //
            // txtAmbiente
            //
            this.txtAmbiente.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtAmbiente.Location = new System.Drawing.Point(167, 40);
            this.txtAmbiente.Name = "txtAmbiente";
            this.txtAmbiente.ReadOnly = true;
            this.txtAmbiente.Size = new System.Drawing.Size(100, 22);
            this.txtAmbiente.TabIndex = 3;
            this.txtAmbiente.TabStop = false;
            //
            // lblUltimoNsu
            //
            this.lblUltimoNsu.AutoSize = true;
            this.lblUltimoNsu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblUltimoNsu.Location = new System.Drawing.Point(276, 22);
            this.lblUltimoNsu.Name = "lblUltimoNsu";
            this.lblUltimoNsu.Size = new System.Drawing.Size(66, 14);
            this.lblUltimoNsu.TabIndex = 4;
            this.lblUltimoNsu.Text = "Último NSU";
            //
            // txtUltimoNsu
            //
            this.txtUltimoNsu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtUltimoNsu.Location = new System.Drawing.Point(279, 40);
            this.txtUltimoNsu.MaxLength = 15;
            this.txtUltimoNsu.Name = "txtUltimoNsu";
            this.txtUltimoNsu.Size = new System.Drawing.Size(130, 22);
            this.txtUltimoNsu.TabIndex = 5;
            this.ttpDicas.SetToolTip(this.txtUltimoNsu, "Ponto de partida da próxima consulta. Informe 0 para recomeçar (a SEFAZ devolve só os últimos 90 dias).");
            //
            // lblMaxNsu
            //
            this.lblMaxNsu.AutoSize = true;
            this.lblMaxNsu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblMaxNsu.Location = new System.Drawing.Point(418, 22);
            this.lblMaxNsu.Name = "lblMaxNsu";
            this.lblMaxNsu.Size = new System.Drawing.Size(63, 14);
            this.lblMaxNsu.TabIndex = 6;
            this.lblMaxNsu.Text = "Maior NSU";
            //
            // txtMaxNsu
            //
            this.txtMaxNsu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtMaxNsu.Location = new System.Drawing.Point(421, 40);
            this.txtMaxNsu.Name = "txtMaxNsu";
            this.txtMaxNsu.ReadOnly = true;
            this.txtMaxNsu.Size = new System.Drawing.Size(130, 22);
            this.txtMaxNsu.TabIndex = 7;
            this.txtMaxNsu.TabStop = false;
            //
            // btnConsultar
            //
            this.btnConsultar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConsultar.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnConsultar.Location = new System.Drawing.Point(870, 34);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(110, 32);
            this.btnConsultar.TabIndex = 13;
            this.btnConsultar.Text = "Consultar";
            this.ttpDicas.SetToolTip(this.btnConsultar, "Faz uma consulta (até 50 documentos).");
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            //
            // btnConsultarAteFim
            //
            this.btnConsultarAteFim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConsultarAteFim.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnConsultarAteFim.Location = new System.Drawing.Point(986, 34);
            this.btnConsultarAteFim.Name = "btnConsultarAteFim";
            this.btnConsultarAteFim.Size = new System.Drawing.Size(150, 32);
            this.btnConsultarAteFim.TabIndex = 14;
            this.btnConsultarAteFim.Text = "Consultar até o fim";
            this.ttpDicas.SetToolTip(this.btnConsultarAteFim, "Repete a consulta por último NSU enquanto houver documentos novos.");
            this.btnConsultarAteFim.UseVisualStyleBackColor = true;
            this.btnConsultarAteFim.Click += new System.EventHandler(this.btnConsultarAteFim_Click);
            //
            // btnParar
            //
            this.btnParar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnParar.Enabled = false;
            this.btnParar.Font = new System.Drawing.Font("Tahoma", 9F);
            this.btnParar.Location = new System.Drawing.Point(1142, 34);
            this.btnParar.Name = "btnParar";
            this.btnParar.Size = new System.Drawing.Size(90, 32);
            this.btnParar.TabIndex = 15;
            this.btnParar.Text = "Parar";
            this.ttpDicas.SetToolTip(this.btnParar, "Para depois da consulta em andamento.");
            this.btnParar.UseVisualStyleBackColor = true;
            this.btnParar.Click += new System.EventHandler(this.btnParar_Click);
            //
            // lblModo
            //
            this.lblModo.AutoSize = true;
            this.lblModo.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblModo.Location = new System.Drawing.Point(12, 83);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(81, 14);
            this.lblModo.TabIndex = 8;
            this.lblModo.Text = "Consultar por";
            //
            // rdbModoUltimoNsu
            //
            this.rdbModoUltimoNsu.AutoSize = true;
            this.rdbModoUltimoNsu.Checked = true;
            this.rdbModoUltimoNsu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.rdbModoUltimoNsu.Location = new System.Drawing.Point(100, 81);
            this.rdbModoUltimoNsu.Name = "rdbModoUltimoNsu";
            this.rdbModoUltimoNsu.Size = new System.Drawing.Size(84, 18);
            this.rdbModoUltimoNsu.TabIndex = 9;
            this.rdbModoUltimoNsu.TabStop = true;
            this.rdbModoUltimoNsu.Text = "Último NSU";
            this.rdbModoUltimoNsu.UseVisualStyleBackColor = true;
            this.rdbModoUltimoNsu.CheckedChanged += new System.EventHandler(this.rdbModo_CheckedChanged);
            //
            // rdbModoNsu
            //
            this.rdbModoNsu.AutoSize = true;
            this.rdbModoNsu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.rdbModoNsu.Location = new System.Drawing.Point(196, 81);
            this.rdbModoNsu.Name = "rdbModoNsu";
            this.rdbModoNsu.Size = new System.Drawing.Size(104, 18);
            this.rdbModoNsu.TabIndex = 10;
            this.rdbModoNsu.Text = "NSU específico";
            this.rdbModoNsu.UseVisualStyleBackColor = true;
            this.rdbModoNsu.CheckedChanged += new System.EventHandler(this.rdbModo_CheckedChanged);
            //
            // rdbModoChave
            //
            this.rdbModoChave.AutoSize = true;
            this.rdbModoChave.Font = new System.Drawing.Font("Tahoma", 9F);
            this.rdbModoChave.Location = new System.Drawing.Point(312, 81);
            this.rdbModoChave.Name = "rdbModoChave";
            this.rdbModoChave.Size = new System.Drawing.Size(113, 18);
            this.rdbModoChave.TabIndex = 11;
            this.rdbModoChave.Text = "Chave de acesso";
            this.rdbModoChave.UseVisualStyleBackColor = true;
            this.rdbModoChave.CheckedChanged += new System.EventHandler(this.rdbModo_CheckedChanged);
            //
            // txtValorConsulta
            //
            this.txtValorConsulta.Enabled = false;
            this.txtValorConsulta.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtValorConsulta.Location = new System.Drawing.Point(436, 79);
            this.txtValorConsulta.MaxLength = 44;
            this.txtValorConsulta.Name = "txtValorConsulta";
            this.txtValorConsulta.Size = new System.Drawing.Size(340, 22);
            this.txtValorConsulta.TabIndex = 12;
            //
            // pnlStatus
            //
            this.pnlStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlStatus.Controls.Add(this.lblProximaConsulta);
            this.pnlStatus.Controls.Add(this.lblUltimaResposta);
            this.pnlStatus.Location = new System.Drawing.Point(12, 112);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(1220, 28);
            this.pnlStatus.TabIndex = 16;
            //
            // lblProximaConsulta
            //
            this.lblProximaConsulta.AutoSize = true;
            this.lblProximaConsulta.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblProximaConsulta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblProximaConsulta.Location = new System.Drawing.Point(8, 7);
            this.lblProximaConsulta.Name = "lblProximaConsulta";
            this.lblProximaConsulta.Size = new System.Drawing.Size(103, 14);
            this.lblProximaConsulta.TabIndex = 0;
            this.lblProximaConsulta.Text = "Consulta liberada";
            //
            // lblUltimaResposta
            //
            this.lblUltimaResposta.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUltimaResposta.AutoEllipsis = true;
            this.lblUltimaResposta.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblUltimaResposta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblUltimaResposta.Location = new System.Drawing.Point(330, 7);
            this.lblUltimaResposta.Name = "lblUltimaResposta";
            this.lblUltimaResposta.Size = new System.Drawing.Size(880, 14);
            this.lblUltimaResposta.TabIndex = 1;
            this.lblUltimaResposta.Text = "Nenhuma consulta feita ainda.";
            this.lblUltimaResposta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tmrJanela
            //
            this.tmrJanela.Interval = 30000;
            this.tmrJanela.Tick += new System.EventHandler(this.tmrJanela_Tick);
            //
            // frmDistribuicaoDFe
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1264, 700);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.ssStatus);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "frmDistribuicaoDFe";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Distribuição DF-e / Manifestação do destinatário";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmDistribuicaoDFe_FormClosing);
            this.Load += new System.EventHandler(this.frmDistribuicaoDFe_Load);
            this.ssStatus.ResumeLayout(false);
            this.ssStatus.PerformLayout();
            this.pnlConteudo.ResumeLayout(false);
            this.spcPrincipal.Panel1.ResumeLayout(false);
            this.spcPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spcPrincipal)).EndInit();
            this.spcPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDocumentos)).EndInit();
            this.gpbManifestacao.ResumeLayout(false);
            this.gpbManifestacao.PerformLayout();
            this.tbcXml.ResumeLayout(false);
            this.tbpDocumento.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtDocumento)).EndInit();
            this.tbpEnvio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtEnvio)).EndInit();
            this.tbpRetorno.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtRetorno)).EndInit();
            this.tbpSoap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtEnvelopeSoap)).EndInit();
            this.tbpErro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtErro)).EndInit();
            this.gpbConsulta.ResumeLayout(false);
            this.gpbConsulta.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip ssStatus;
        private System.Windows.Forms.ToolStripStatusLabel tslStatus;
        private System.Windows.Forms.ToolStripStatusLabel tslQuantidade;
        private System.Windows.Forms.ToolStripStatusLabel tslArquivoEstado;
        private System.Windows.Forms.Panel pnlConteudo;
        private System.Windows.Forms.SplitContainer spcPrincipal;
        private System.Windows.Forms.DataGridView dgDocumentos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNsu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmitente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCnpj;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmissao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSituacao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colManifestacao;
        private System.Windows.Forms.Panel pnlSeparadorManifestacao;
        private System.Windows.Forms.GroupBox gpbManifestacao;
        private System.Windows.Forms.Button btnCiencia;
        private System.Windows.Forms.Button btnConfirmar;
        private System.Windows.Forms.Button btnDesconhecer;
        private System.Windows.Forms.Button btnOperacaoNaoRealizada;
        private System.Windows.Forms.Label lblDicaManifestacao;
        private System.Windows.Forms.Label lblJustificativa;
        private System.Windows.Forms.TextBox txtJustificativa;
        private System.Windows.Forms.Label lblContadorJustificativa;
        private System.Windows.Forms.Button btnSalvarXml;
        private System.Windows.Forms.Button btnAbrirPasta;
        private System.Windows.Forms.TabControl tbcXml;
        private System.Windows.Forms.TabPage tbpDocumento;
        private FastColoredTextBoxNS.FastColoredTextBox txtDocumento;
        private System.Windows.Forms.TabPage tbpEnvio;
        private FastColoredTextBoxNS.FastColoredTextBox txtEnvio;
        private System.Windows.Forms.TabPage tbpRetorno;
        private FastColoredTextBoxNS.FastColoredTextBox txtRetorno;
        private System.Windows.Forms.TabPage tbpSoap;
        private FastColoredTextBoxNS.FastColoredTextBox txtEnvelopeSoap;
        private System.Windows.Forms.TabPage tbpErro;
        private FastColoredTextBoxNS.FastColoredTextBox txtErro;
        private System.Windows.Forms.Panel pnlSeparadorConsulta;
        private System.Windows.Forms.GroupBox gpbConsulta;
        private System.Windows.Forms.Label lblCnpjCpf;
        private System.Windows.Forms.TextBox txtCnpjCpf;
        private System.Windows.Forms.Label lblAmbiente;
        private System.Windows.Forms.TextBox txtAmbiente;
        private System.Windows.Forms.Label lblUltimoNsu;
        private System.Windows.Forms.TextBox txtUltimoNsu;
        private System.Windows.Forms.Label lblMaxNsu;
        private System.Windows.Forms.TextBox txtMaxNsu;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnConsultarAteFim;
        private System.Windows.Forms.Button btnParar;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.RadioButton rdbModoUltimoNsu;
        private System.Windows.Forms.RadioButton rdbModoNsu;
        private System.Windows.Forms.RadioButton rdbModoChave;
        private System.Windows.Forms.TextBox txtValorConsulta;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblProximaConsulta;
        private System.Windows.Forms.Label lblUltimaResposta;
        private System.Windows.Forms.Timer tmrJanela;
        private System.Windows.Forms.ToolTip ttpDicas;
    }
}
