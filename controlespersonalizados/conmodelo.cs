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
    public partial class conmodelo : Form
    {
        public conmodelo()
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

        private void conmodelo_Load(object sender, EventArgs e)
        {
            cbcon.Items.Add("Status");
            cbcon.Items.Add("Nome");

            cbcon.SelectedItem = "Status";
        }

        private void btcon_Click(object sender, EventArgs e)
        {
            classmodelo cmodelo = new classmodelo();
            string con = cbcon.SelectedItem.ToString();

            switch(con)
            {
                case "Status":
                    if(rbativo.Checked)
                    {
                        dgvmodelo.DataSource = cmodelo.constatus(1);
                    }
                    else
                    {
                        dgvmodelo.DataSource = cmodelo.constatus(0);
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
                        dgvmodelo.DataSource = cmodelo.connome(txtnome.Text);
                    }
                    break;
            }
        }

        private void cbcon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbcon.SelectedIndex == 0)
            {
                gbnome.Enabled = false;
                gbstatus.Enabled = true;
                txtnome.Clear();
            }
            if(cbcon.SelectedIndex == 1)
            {
                gbstatus.Enabled = false;
                gbnome.Enabled = true;
            }
        }

        private void dgvmodelo_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(MessageBox.Show("Deseja alterar ou excluir o modelo selecionado?", "Atenção!", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cadmodelo cmodelo = new cadmodelo();
                classmodelo ccmodelo = new classmodelo();

                ccmodelo.retornaconsulta(Convert.ToInt32(dgvmodelo.SelectedRows[0].Cells[0].Value));

                cmodelo.txtcod.Text = ccmodelo.cod_modelo.ToString();
                cmodelo.txtnome.Text = ccmodelo.nome_modelo.ToString();
                cmodelo.datacad = ccmodelo.data_cadastro;
                if(ccmodelo.status == 1)
                {
                    cmodelo.cbstatus.Checked = true;
                }
                else
                {
                    cmodelo.cbstatus.Checked = false;
                }
                cmodelo.tipo = "update";

                cmodelo.ShowDialog();
                btcon_Click(this, new EventArgs());
            }    
        }

        private void conmodelo_MouseDown(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space || e.KeyChar == '-' || e.KeyChar == '_');
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
