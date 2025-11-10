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
    public partial class conproduto : Form
    {
        public conproduto()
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

        private void conproduto_Load(object sender, EventArgs e)
        {
            cbcon.Items.Add("Status");
            cbcon.Items.Add("Nome");
            cbcon.Items.Add("Marca");
            cbcon.Items.Add("Personalizado");
            cbcon.Items.Add("Modelo");

            cbcon.SelectedItem = "Status";

            classmodelo cmodelo = new classmodelo();
            cbmodelo.DataSource = cmodelo.buscarmodelo();
            cbmodelo.DisplayMember = "nome_modelo";
            cbmodelo.ValueMember = "cod_modelo";
            cbmodelo.SelectedIndex = -1;

            classmarca cmarca = new classmarca();
            cbmarca.DataSource = cmarca.buscarmarca();
            cbmarca.ValueMember = "nome_marca";
            cbmarca.ValueMember = "cod_marca";
            cbmarca.SelectedIndex = -1;
        }

        private void cbcon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbcon.SelectedIndex == 0) //status
            {
                gbcon.Enabled = true;
                gbstatus.Enabled = true;
                gbnome.Enabled = false;
                gbmodelo.Enabled = false;
                gbperso.Enabled = false;
                gbmarca.Enabled = false;
                txtnome.Clear();
            }
            if (cbcon.SelectedIndex == 1) //nome
            {
                gbcon.Enabled = true;
                gbstatus.Enabled = false;
                gbnome.Enabled = true;
                gbmodelo.Enabled = false;
                gbperso.Enabled = false;
                gbmarca.Enabled = false;
            }
            if (cbcon.SelectedIndex == 2) //marca
            {
                gbcon.Enabled = true;
                gbstatus.Enabled = false;
                gbnome.Enabled = false;
                gbmodelo.Enabled = false;
                gbperso.Enabled = false;
                gbmarca.Enabled = true;
                txtnome.Clear();
            }
            if (cbcon.SelectedIndex == 3) //personalizado
            {
                gbcon.Enabled = true;
                gbstatus.Enabled = false;
                gbnome.Enabled = false;
                gbmodelo.Enabled = false;
                gbperso.Enabled = true;
                gbmarca.Enabled = false;
                txtnome.Clear();
            }
            if (cbcon.SelectedIndex == 4) //modelo
            {
                gbcon.Enabled = true;
                gbstatus.Enabled = false;
                gbnome.Enabled = false;
                gbmodelo.Enabled = true;
                gbperso.Enabled = false;
                gbmarca.Enabled = false;
                txtnome.Clear();
            }
        }

        private void btcon_Click(object sender, EventArgs e)
        {
            classproduto cproduto = new classproduto();
            string pesquisa = cbcon.SelectedItem.ToString();

            switch(pesquisa)
            {
                case "Status":
                    if(rbativo.Checked)
                    {
                        dgvproduto.DataSource = cproduto.constatus(1);
                    }
                    else
                    {
                        dgvproduto.DataSource = cproduto.constatus(0);
                    }
                    break;

                case "Nome":
                    if (txtnome.Text == "")
                    {
                        MessageBox.Show("Digite um nome antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvproduto.DataSource = cproduto.connome(txtnome.Text);
                    }
                    break;

                case "Marca":
                    if (cbmarca.Text == "")
                    {
                        MessageBox.Show("Selecione uma marca antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvproduto.DataSource = cproduto.conmarca(cbmarca.Text);
                    }
                    break;

                case "Personalizado":
                    if(rbsim.Checked)
                    {
                        dgvproduto.DataSource = cproduto.conperso(1);
                    }
                    else
                    {
                        dgvproduto.DataSource = cproduto.conperso(0);
                    }
                    break;

                case "Modelo":
                    if (cbmodelo.Text == "")
                    {
                        MessageBox.Show("Selecione uma modelo antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvproduto.DataSource = cproduto.conmodelo(cbmodelo.Text);
                    }
                    break;
            }
        }

        private void dgvproduto_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            cadproduto cproduto = new cadproduto();
            classproduto ccproduto = new classproduto();

            ccproduto.retornaconsulta(Convert.ToInt32(dgvproduto.SelectedRows[0].Cells[0].Value));

            cproduto.txtcod.Text = ccproduto.cod_produto.ToString();
            cproduto.marca = ccproduto.cod_marca;
            cproduto.modelo = ccproduto.cod_modelo;
            cproduto.txtnome.Text = ccproduto.nome_produto.ToString();
            cproduto.txtvalortotal.Text = ccproduto.valor_produto.ToString();
            cproduto.txtqntd.Text = ccproduto.qntd.ToString();

            if(ccproduto.personalizado == 1)
            {
                cproduto.cbperso.Checked = true;
            }
            else
            {
                cproduto.cbperso.Checked = false;
            }
            cproduto.txtarte.Text = ccproduto.arte.ToString();
            if(ccproduto.paddle == 1)
            {
                cproduto.cbpaddle.Checked = true;
            }
            else
            {
                cproduto.cbpaddle.Checked = false;
            }
            cproduto.corpaddle = ccproduto.cor_paddle;
            if(ccproduto.grip == 1)
            {
                cproduto.cbgrip.Checked = true;
            }
            else
            {
                cproduto.cbgrip.Checked = false;
            }
            cproduto.corgrip = ccproduto.cor_grip;
            cproduto.datacad = ccproduto.data_cadastro;
            if(ccproduto.status == 1)
            {
                cproduto.cbstatus.Checked = true;
            }
            else
            {
                cproduto.cbstatus.Checked = false;
            }
            cproduto.tipo = "update";

            cproduto.ShowDialog();
            btcon_Click(this, new EventArgs());
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void conproduto_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
