namespace YTDownloader
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            panel1 = new Panel();
            groupBox4 = new GroupBox();
            button6 = new Button();
            lblProgress = new Label();
            progressBar1 = new ProgressBar();
            groupBox3 = new GroupBox();
            button5 = new Button();
            btnHydra = new Button();
            button3 = new Button();
            button2 = new Button();
            groupBox2 = new GroupBox();
            comboBoxAudioLanguage = new ComboBox();
            labelAudioLanguage = new Label();
            comboBox3 = new ComboBox();
            labelFPS = new Label();
            labelRes = new Label();
            comboBox2 = new ComboBox();
            label1 = new Label();
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            textBox2 = new TextBox();
            button1 = new Button();
            panel2 = new Panel();
            button4 = new Button();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label4 = new Label();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            toolTip3 = new ToolTip(components);
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView21).BeginInit();
            panel1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.WhiteSmoke;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(label4, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.Size = new Size(1094, 629);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
            tableLayoutPanel2.Controls.Add(webView21, 0, 0);
            tableLayoutPanel2.Controls.Add(panel1, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 48);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1088, 543);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // webView21
            // 
            webView21.AllowExternalDrop = true;
            webView21.BackColor = Color.WhiteSmoke;
            webView21.CreationProperties = null;
            webView21.DefaultBackgroundColor = Color.White;
            webView21.Dock = DockStyle.Fill;
            webView21.Location = new Point(3, 3);
            webView21.Name = "webView21";
            webView21.Size = new Size(732, 537);
            webView21.TabIndex = 0;
            webView21.ZoomFactor = 1D;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(groupBox4);
            panel1.Controls.Add(lblProgress);
            panel1.Controls.Add(progressBar1);
            panel1.Controls.Add(groupBox3);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(741, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(344, 537);
            panel1.TabIndex = 1;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(button6);
            groupBox4.Dock = DockStyle.Top;
            groupBox4.Location = new Point(0, 401);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(344, 78);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "4. Ajuda e Suporte";
            // 
            // button6
            // 
            button6.Image = Properties.Resources.help;
            button6.ImageAlign = ContentAlignment.MiddleRight;
            button6.Location = new Point(88, 25);
            button6.Name = "button6";
            button6.Size = new Size(178, 33);
            button6.TabIndex = 5;
            button6.Text = "Precisa de Ajuda?";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // lblProgress
            // 
            lblProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(3, 494);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(70, 14);
            lblProgress.TabIndex = 4;
            lblProgress.Text = "Progresso...";
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(3, 511);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(335, 23);
            progressBar1.TabIndex = 3;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(btnHydra);
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(button2);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Location = new Point(0, 254);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(344, 147);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "3. Ações de Download";
            // 
            // button5
            // 
            button5.Image = Properties.Resources.download__4_;
            button5.ImageAlign = ContentAlignment.BottomLeft;
            button5.Location = new Point(176, 40);
            button5.Name = "button5";
            button5.Size = new Size(150, 36);
            button5.TabIndex = 3;
            button5.Text = "Baixar Vídeo Aberto";
            button5.TextAlign = ContentAlignment.MiddleRight;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // btnHydra
            // 
            btnHydra.Image = Properties.Resources.file;
            btnHydra.ImageAlign = ContentAlignment.MiddleLeft;
            btnHydra.Location = new Point(176, 82);
            btnHydra.Name = "btnHydra";
            btnHydra.Size = new Size(150, 37);
            btnHydra.TabIndex = 2;
            btnHydra.Text = "Conversor de Áudio";
            btnHydra.TextAlign = ContentAlignment.MiddleRight;
            btnHydra.UseVisualStyleBackColor = true;
            btnHydra.Click += btnHydra_Click;
            // 
            // button3
            // 
            button3.Image = Properties.Resources.reload;
            button3.ImageAlign = ContentAlignment.MiddleRight;
            button3.Location = new Point(14, 82);
            button3.Name = "button3";
            button3.Size = new Size(150, 37);
            button3.TabIndex = 1;
            button3.Text = "Limpar / Reset";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Image = Properties.Resources.url;
            button2.ImageAlign = ContentAlignment.MiddleRight;
            button2.Location = new Point(14, 40);
            button2.Name = "button2";
            button2.Size = new Size(150, 36);
            button2.TabIndex = 0;
            button2.Text = "Baixar da URL";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(comboBoxAudioLanguage);
            groupBox2.Controls.Add(labelAudioLanguage);
            groupBox2.Controls.Add(comboBox3);
            groupBox2.Controls.Add(labelFPS);
            groupBox2.Controls.Add(labelRes);
            groupBox2.Controls.Add(comboBox2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Location = new Point(0, 94);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(344, 160);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "2. Formato e Qualidade";
            // 
            // comboBoxAudioLanguage
            // 
            comboBoxAudioLanguage.FormattingEnabled = true;
            comboBoxAudioLanguage.Location = new Point(116, 129);
            comboBoxAudioLanguage.Name = "comboBoxAudioLanguage";
            comboBoxAudioLanguage.Size = new Size(171, 22);
            comboBoxAudioLanguage.TabIndex = 7;
            // 
            // labelAudioLanguage
            // 
            labelAudioLanguage.AutoSize = true;
            labelAudioLanguage.Location = new Point(35, 132);
            labelAudioLanguage.Name = "labelAudioLanguage";
            labelAudioLanguage.Size = new Size(47, 14);
            labelAudioLanguage.TabIndex = 6;
            labelAudioLanguage.Text = "Idioma:";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(116, 97);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(171, 22);
            comboBox3.TabIndex = 5;
            // 
            // labelFPS
            // 
            labelFPS.AutoSize = true;
            labelFPS.Location = new Point(42, 100);
            labelFPS.Name = "labelFPS";
            labelFPS.Size = new Size(31, 14);
            labelFPS.TabIndex = 4;
            labelFPS.Text = "FPS:";
            // 
            // labelRes
            // 
            labelRes.AutoSize = true;
            labelRes.Location = new Point(28, 66);
            labelRes.Name = "labelRes";
            labelRes.Size = new Size(66, 14);
            labelRes.TabIndex = 3;
            labelRes.Text = "Resolução:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(116, 63);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(171, 22);
            comboBox2.TabIndex = 2;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 30);
            label1.Name = "label1";
            label1.Size = new Size(56, 14);
            label1.TabIndex = 1;
            label1.Text = "Formato:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(116, 27);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(171, 22);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(button1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(344, 94);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "1. Destino do Download";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.WhiteSmoke;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Location = new Point(3, 56);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(338, 30);
            textBox2.TabIndex = 1;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Top;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(3, 18);
            button1.Name = "button1";
            button1.Size = new Size(338, 34);
            button1.TabIndex = 0;
            button1.Text = "Selecionar Pasta...";
            button1.TextImageRelation = TextImageRelation.TextBeforeImage;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.AliceBlue;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(button4);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1088, 39);
            panel2.TabIndex = 1;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Image = Properties.Resources.eraser;
            button4.Location = new Point(1032, 3);
            button4.Name = "button4";
            button4.Size = new Size(46, 33);
            button4.TabIndex = 4;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox3.Location = new Point(698, 8);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(318, 22);
            textBox3.TabIndex = 3;
            textBox3.KeyDown += textBox3_KeyDown;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(571, 12);
            label3.Name = "label3";
            label3.Size = new Size(114, 14);
            label3.TabIndex = 2;
            label3.Text = "Buscar no YouTube:";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(98, 8);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(449, 22);
            textBox1.TabIndex = 1;
            textBox1.KeyDown += textBox1_KeyDown;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 12);
            label2.Name = "label2";
            label2.Size = new Size(83, 14);
            label2.TabIndex = 0;
            label2.Text = "URL do Vídeo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Gainsboro;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(3, 594);
            label4.Name = "label4";
            label4.Size = new Size(1088, 35);
            label4.TabIndex = 2;
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1094, 629);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Roboto Lt", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MSW Multimedia Downloader - Versão 2.0.2";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView21).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private Panel panel1;
        private GroupBox groupBox2;
        private Label labelRes;
        private ComboBox comboBox2;
        private Label label1;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private TextBox textBox2;
        private Button button1;
        private GroupBox groupBox3;
        private Button button2;
        private ComboBox comboBoxAudioLanguage;
        private Label labelAudioLanguage;
        private ComboBox comboBox3;
        private Label labelFPS;
        private Button button5;
        private Button btnHydra;
        private Button button3;
        private Panel panel2;
        private TextBox textBox1;
        private Label label2;
        private Button button4;
        private TextBox textBox3;
        private Label label3;
        private Label lblProgress;
        private ProgressBar progressBar1;
        private Label label4;
        private ToolTip toolTip1;
        private ToolTip toolTip2;
        private Button button6;
        private GroupBox groupBox4;
        private ToolTip toolTip3;
    }
}
