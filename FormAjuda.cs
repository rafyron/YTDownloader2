using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YTDownloader
{
    public partial class FormAjuda : Form
    {
        public FormAjuda()
        {
            InitializeComponent();
        }

        private void FormAjuda_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string numeroTelefone = "5518991447540"; // <--- SUBSTITUA PELO SEU NÚMERO
            string mensagem = "Olá! Tenho uma dúvida sobre o programa. Consegue me ajudar?";
            string urlWhatsApp = $"https://wa.me/{numeroTelefone}?text={Uri.EscapeDataString(mensagem)}";

            try
            {
                // Abordagem moderna e mais segura
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = urlWhatsApp,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível abrir o link do WhatsApp.\n\nErro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
