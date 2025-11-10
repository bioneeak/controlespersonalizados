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
    public partial class consetor : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public consetor()
        {
            InitializeComponent();
        }

        private void consetor_Load(object sender, EventArgs e)
        {
            cbpesquisar.Items.Add("Nome");
            cbpesquisar.Items.Add("Status");

            cbpesquisar.SelectedItem = "Status";
        }

        private void cbpesquisar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbpesquisar.SelectedIndex == 0)
            {
                gbstatus.Enabled = false;
                gbnome.Enabled = true;
            }
            if(cbpesquisar.SelectedIndex == 1)
            {
                gbstatus.Enabled = true;
                gbnome.Enabled = false;
                txtnome.Clear();
            }
        }

        private void btcad_Click(object sender, EventArgs e)
        {
            classsetor csetor = new classsetor();
            string pesquisa = cbpesquisar.SelectedItem.ToString();

            switch(pesquisa)
            {
                case "Nome":

                    if(txtnome.Text == "")
                    {
                        MessageBox.Show("Digite um nome para assim realizar a consulta.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtnome.Focus();
                    }
                    else
                    {
                        dgvsetor.DataSource = csetor.consetornome(txtnome.Text);
                    }

                    break;

                case "Status":

                    if(rbativo.Checked)
                    {
                        dgvsetor.DataSource = csetor.consetorstatus(1);
                    }
                    else
                    {
                        dgvsetor.DataSource = csetor.consetorstatus(0);
                    }

                    break;
            }
        }

        private void dgvsetor_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(MessageBox.Show("Deseja atualizar/ excluir esse setor?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                cadsetor csetor = new cadsetor();
                classsetor ccsetor = new classsetor();

                ccsetor.retornaconsulta(Convert.ToInt32(dgvsetor.SelectedRows[0].Cells[0].Value));

                csetor.txtcod.Text = ccsetor.cod_setor.ToString();
                csetor.txtnome.Text = ccsetor.nome_setor.ToString();
                csetor.datacad = ccsetor.data_cadastro;
                if(ccsetor.status == 1)
                {
                    csetor.cbstatus.Checked = true;
                }
                else
                {
                    csetor.cbstatus.Checked = false;
                }
                csetor.tipo = "update";

                csetor.ShowDialog();
                btcad_Click(this, new EventArgs());
            }
        }

        private void dgvsetor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_MouseHover(object sender, EventArgs e)
        {
            label2.ForeColor = Color.DodgerBlue;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.ForeColor = Color.Black;
        }

        private void btcad_MouseHover(object sender, EventArgs e)
        {
            btcad.ForeColor = Color.White;
            btcad.BackColor = Color.DodgerBlue;
        }

        private void btcad_MouseLeave(object sender, EventArgs e)
        {
            btcad.BackColor = Color.White;
            btcad.ForeColor = Color.DodgerBlue;
        }

        private void consetor_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
