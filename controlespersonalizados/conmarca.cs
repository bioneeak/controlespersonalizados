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
    public partial class conmarca : Form
    {
        public conmarca()
        {
            InitializeComponent();
        }

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        private void conmarca_Load(object sender, EventArgs e)
        {
            cbcon.Items.Add("Status");
            cbcon.Items.Add("Nome");

            cbcon.SelectedItem = "Status";
        }

        private void cbcon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbcon.SelectedIndex == 0)
            {
                gbnome.Enabled = false;
                txtnome.Clear();
                gbstatus.Enabled = true;
            }
            if(cbcon.SelectedIndex == 1)
            {
                gbnome.Enabled = true;
                gbstatus.Enabled = false;
            }
        }

        private void btcon_Click(object sender, EventArgs e)
        {
            classmarca cmarca = new classmarca();
            string pesquisa = cbcon.SelectedItem.ToString();

            switch(pesquisa)
            {
                case "Status":
                    if(rbativo.Checked)
                    {
                        dgvmarca.DataSource = cmarca.constatus(1);
                    }
                    if(rbinativo.Checked)
                    {
                        dgvmarca.DataSource = cmarca.constatus(0);
                    }
                    break;

                case "Nome":
                    
                    if(txtnome.Text == "")
                    {
                        MessageBox.Show("Favor Digitar um nome", "Atenção!", MessageBoxButtons.OK);
                        txtnome.Focus();
                    }
                    else
                    {
                        dgvmarca.DataSource = cmarca.connome(txtnome.Text);
                    }
                    break;
                    
            }
        }

        private void dgvmarca_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (MessageBox.Show("Deseja alterar ou excluir a marca selecionada?", "Atenção!", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cadmarca cmarca = new cadmarca();
                classmarca ccmarca = new classmarca();

                ccmarca.retornaconsulta(Convert.ToInt32(dgvmarca.SelectedRows[0].Cells[0].Value));

                cmarca.txtcod.Text = ccmarca.cod_marca.ToString();
                cmarca.txtnome.Text = ccmarca.nome_marca.ToString();
                cmarca.datacad = ccmarca.data_cadastro;
                if(ccmarca.status == 1)
                {
                    cmarca.cbstatus.Checked = true;
                }
                else
                {
                    cmarca.cbstatus.Checked = false;
                }
                cmarca.tipo = "update";

                cmarca.ShowDialog();
                btcon_Click(this, new EventArgs());
            }
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void conmarca_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
