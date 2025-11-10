using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace controlespersonalizados
{
    public partial class cadmodelo : Form
    {
        public cadmodelo()
        {
            InitializeComponent();
        }

        // mover form
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public DateTime datacad;
        public string tipo;

        private void btcad_Click(object sender, EventArgs e)
        {
            classmodelo cmodelo = new classmodelo();

            if(txtnome.Text != "")
            {
                cmodelo.nome_modelo = txtnome.Text;

                int resp = cmodelo.cadmodelo();

                if(resp == 1)
                {
                    MessageBox.Show("Modelo: " + cmodelo.nome_modelo + " Cadastrado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar o Cadastro!", "Atenção", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios", "Atenção", MessageBoxButtons.OK);
                txtnome.Focus();
            }
        }

        private void cadmodelo_Load(object sender, EventArgs e)
        {
            lbdatacad.Text = "DATA DE CADASTRO " + DateTime.Now.ToShortDateString();

            if(tipo == "update")
            {
                lbtitulo.Text = "ATUALIZAÇÃO DE MODELO";
                btcad.Enabled = false;
                btupdate.Enabled = true;
                btdelete.Enabled = true;
                lbdatacad.Text = "DATA DE CADASTRO " + Convert.ToString(datacad);
            }
            else
            {
                btupdate.Enabled = false;
                btdelete.Enabled = false;
            }
        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            classmodelo cmodelo = new classmodelo();

            if (txtnome.Text != "")
            {
                cmodelo.cod_modelo = Convert.ToInt32(txtcod.Text);
                cmodelo.nome_modelo = txtnome.Text;
                if(cbstatus.Checked)
                {
                    cmodelo.status = 1;
                }
                else
                {
                    cmodelo.status = 0;
                }

                int resp = cmodelo.updatemodelo();

                if (resp == 1)
                {
                    MessageBox.Show("Modelo: " + cmodelo.nome_modelo + " Atualizado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar a Atualização!", "Atenção", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios", "Atenção", MessageBoxButtons.OK);
                txtnome.Focus();
            }
        }

        private void btdelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem Certeza que deseja excluir esse modelo?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                classmodelo cmodelo = new classmodelo();
                cmodelo.cod_modelo = Convert.ToInt32(txtcod.Text);

                int resp = cmodelo.deletemodelo();

                if (resp == 1)
                {
                    MessageBox.Show("Setor: " + cmodelo.nome_modelo + "Excluído com sucesso!", "Atenção", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar a Exclusão!", "Atenção", MessageBoxButtons.OK);
                }
            }
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space || e.KeyChar == '-' || e.KeyChar == '_');
        }

        private void label20_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnome.Text))
            {
                this.Close();
            }
            else
            {
                if (MessageBox.Show("Tem certeza que deseja sair? Todo os campos preenchidos serão apagados", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }

        private void cadmodelo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
