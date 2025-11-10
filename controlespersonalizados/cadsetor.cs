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
    public partial class cadsetor : Form
    {
        public cadsetor()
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

        public string tipo;
        public DateTime datacad;

        private void cadsetor_Load(object sender, EventArgs e)
        {
            lbdata.Text = "DATA DE CADASTRO " + DateTime.Now.ToShortDateString();

            if(tipo == "update")
            {
                lbtitulo.Text = "ATUALIZAÇÃO DE SETOR";
                btcad.Enabled = false;
                lbdata.Text = Convert.ToString(datacad);
            }
            else
            {
                btupdate.Enabled = false;
                btdelete.Enabled = false;
            }
        }

        private void btcad_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtnome.Text))
            {
                MessageBox.Show("Verifique todos os campos obrigatórios", "Atenção", MessageBoxButtons.OK);
                txtnome.Focus();
            }
            else
            {
                classsetor csetor = new classsetor();

                csetor.nome_setor = txtnome.Text;

                int resp = csetor.cadsetor();

                if (resp == 1)
                {
                    MessageBox.Show("Setor: " + csetor.nome_setor + " Cadastrado com sucesso!", "Atenção", MessageBoxButtons.OK);
                    txtnome.Clear();
                    txtnome.Focus();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar o Cadastro!", "Atenção", MessageBoxButtons.OK);
                }
            }
        }

        private void lbdata_Click(object sender, EventArgs e)
        {

        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "")
            {
                classsetor csetor = new classsetor();

                csetor.cod_setor = Convert.ToInt32(txtcod.Text);
                csetor.nome_setor = txtnome.Text;
                if(cbstatus.Checked)
                {
                    csetor.status = 1;
                }
                else
                {
                    csetor.status = 0;
                }

                int resp = csetor.updatesetor();

                if (resp == 1)
                {
                    MessageBox.Show("Setor: " + csetor.nome_setor + " Atualizado com sucesso!", "Atenção", MessageBoxButtons.OK);
                    this.Close();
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
            if(MessageBox.Show("Tem Certeza que deseja excluir esse setor?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                classsetor csetor = new classsetor();
                csetor.cod_setor = Convert.ToInt32(txtcod.Text);

                int resp = csetor.deletesetor();

                if(resp == 1)
                {
                    MessageBox.Show("Setor: " + csetor.nome_setor + "Excluído com sucesso!", "Atenção", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar a Exclusão!", "Atenção", MessageBoxButtons.OK);
                }
            }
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

        private void cadsetor_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }
    }
}
