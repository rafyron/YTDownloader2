namespace YTDownloader
{
    partial class FormAjuda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAjuda));
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 7);
            label1.Name = "label1";
            label1.Size = new Size(298, 14);
            label1.TabIndex = 0;
            label1.Text = "Para baixar algum vídeo do YouTube há dois métodos:";
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(449, 167);
            label2.TabIndex = 1;
            label2.Text = resources.GetString("label2.Text");
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 11);
            panel1.Name = "panel1";
            panel1.Size = new Size(449, 30);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(12, 240);
            panel2.Name = "panel2";
            panel2.Size = new Size(449, 40);
            panel2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Image = Properties.Resources.whatsapp__3_;
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(242, 1);
            button1.Name = "button1";
            button1.Size = new Size(144, 37);
            button1.TabIndex = 1;
            button1.Text = "Entre em contato!";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 12);
            label3.Name = "label3";
            label3.Size = new Size(158, 14);
            label3.TabIndex = 0;
            label3.Text = "Algo não está funcionando? ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Roboto Lt", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(253, 288);
            label4.Name = "label4";
            label4.Size = new Size(208, 13);
            label4.TabIndex = 2;
            label4.Text = "Versão 2.0.2 - Atualizado em 15/02/2026";
            // 
            // FormAjuda
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(473, 309);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label2);
            Font = new Font("Roboto Lt", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormAjuda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Precisa de ajuda? Entre em Contato!";
            Load += FormAjuda_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Panel panel1;
        private Panel panel2;
        private Button button1;
        private Label label3;
        private Label label4;
    }
}