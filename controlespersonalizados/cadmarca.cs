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
    public partial class cadmarca : Form
    {
        public cadmarca()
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

        private void cadmarca_Load(object sender, EventArgs e)
        {
            if(tipo == "update")
            {
                lbtitulo.Text = "ATUALIZAÇÃO DE MARCA";
                btcad.Enabled = false;
                btupdate.Enabled = true;
                btdelete.Enabled = true;
                lbdatacad.Text = "DATA DE CADASTRO: " + datacad.ToShortDateString();
                cbstatus.Enabled = true;
            }
            else
            {
                btupdate.Enabled = false;
                btdelete.Enabled = false;
            }

            lbdatacad.Text = "Data de Cadastro: " + DateTime.Now.ToShortDateString();
        }

        private void btcad_Click(object sender, EventArgs e)
        {
            classmarca cmarca = new classmarca();

            if (string.IsNullOrWhiteSpace(txtnome.Text))
            {
                MessageBox.Show("Verifique todos os campos obrigatórios", "Atenção", MessageBoxButtons.OK);
                txtnome.Focus();
            }
            else
            {
                cmarca.nome_marca = txtnome.Text;

                int resp = cmarca.cadmarca();

                if (resp == 1)
                {
                    MessageBox.Show("Marca: " + cmarca.nome_marca + " Cadastrado com sucesso!", "Atenção", MessageBoxButtons.OK);
                    txtnome.Clear();
                    txtnome.Focus();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar o Cadastro!", "Atenção", MessageBoxButtons.OK);
                }
            }
        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            classmarca cmarca = new classmarca();

            if (string.IsNullOrWhiteSpace(txtnome.Text))
            {
                MessageBox.Show("Verifique todos os campos obrigatórios", "Atenção", MessageBoxButtons.OK);
                txtnome.Focus();
            }
            else
            {
                cmarca.cod_marca = Convert.ToInt32(txtcod.Text);
                cmarca.nome_marca = txtnome.Text;
                if (cmarca.status == 1)
                {
                    cbstatus.Checked = true;
                }
                else
                {
                    cbstatus.Checked = false;
                }

                int resp = cmarca.updatemarca();

                if (resp == 1)
                {
                    MessageBox.Show("Marca: " + cmarca.nome_marca + " Atualizado com sucesso!", "Atenção", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar a Atualização!", "Atenção", MessageBoxButtons.OK);
                }
            }
        }

        private void btdelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja excluir essa marca?", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                classmarca cmarca = new classmarca();
                cmarca.cod_marca = Convert.ToInt32(txtcod.Text);

                int resp = cmarca.deletemarca();

                if (resp == 1)
                {
                    MessageBox.Show("Marca: " + cmarca.nome_marca + "Excluído com sucesso!", "Atenção", MessageBoxButtons.OK);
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
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void label20_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtnome.Text))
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

        private void cadmarca_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void label20_MouseHover(object sender, EventArgs e)
        {
            label20.ForeColor = Color.DodgerBlue;
        }

        private void label20_MouseLeave(object sender, EventArgs e)
        {
            label20.ForeColor = Color.Black;
        }
    }
}
