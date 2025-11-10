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
    public partial class concliente : Form
    {

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public concliente()
        {
            InitializeComponent();
        }

        private void gbcon_Enter(object sender, EventArgs e)
        {

        }

        private void cbcon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbcon.SelectedIndex == 0)
            {
                gbstatus.Enabled = false;
                gbnome.Enabled = true;
                gbcep.Enabled = false;
                gbestadocivil.Enabled = false;
                gbtelefone.Enabled = false;
            }
            if(cbcon.SelectedIndex == 1)
            {
                gbstatus.Enabled = true;
                gbnome.Enabled = false;
                gbcep.Enabled = false;
                gbestadocivil.Enabled = false;
                gbtelefone.Enabled = false;
            }
            if(cbcon.SelectedIndex == 2)
            {
                gbstatus.Enabled = false;
                gbnome.Enabled = false;
                gbcep.Enabled = true;
                gbestadocivil.Enabled = false;
                gbtelefone.Enabled = false;
            }
            if(cbcon.SelectedIndex == 3)
            {
                gbstatus.Enabled = false;
                gbnome.Enabled = false;
                gbcep.Enabled = false;
                gbestadocivil.Enabled = true;
                gbtelefone.Enabled = false;
            }
            if(cbcon.SelectedIndex == 4)
            {
                gbstatus.Enabled = false;
                gbnome.Enabled = false;
                gbcep.Enabled = false;
                gbestadocivil.Enabled = false;
                gbtelefone.Enabled = true;
            }
        }

        private void concliente_Load(object sender, EventArgs e)
        {
            cbcon.Items.Add("Nome");
            cbcon.Items.Add("Status");
            cbcon.Items.Add("CEP");
            cbcon.Items.Add("Estado Civil");
            cbcon.Items.Add("Telefone");

            cbcon.SelectedItem = "Status";

            cbestadocivil.Items.Add("Solteiro(a)");
            cbestadocivil.Items.Add("Casado(a)");
            cbestadocivil.Items.Add("Divorciado(a)");
            cbestadocivil.Items.Add("Viúvo(a)");
            cbestadocivil.Items.Add("Separado Judicialmente");

            cbestadocivil.SelectedItem = "Solteiro(a)";
        }

        private void btcon_Click(object sender, EventArgs e)
        {
            classcliente ccliente = new classcliente();
            string pesquisa = cbcon.SelectedItem.ToString();

            switch(pesquisa)
            {
                case "Nome":
                    if(txtnome.Text == "")
                    {
                        MessageBox.Show("Digite um nome antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvcliente.DataSource = ccliente.consultanome(txtnome.Text);
                    }
                    break;

                case "Status":
                    if(rbativo.Checked)
                    {
                        dgvcliente.DataSource = ccliente.consultastatus(1);
                    }
                    else
                    {
                        dgvcliente.DataSource = ccliente.consultastatus(0);
                    }
                    break;

                case "CEP":
                    if(mskcep.Text == "")
                    {
                        MessageBox.Show("Digite um CEP antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvcliente.DataSource = ccliente.consultacep(mskcep.Text);
                    }
                    break;

                case "Estado Civil":
                    if(cbestadocivil.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selecione um Estado Civil antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvcliente.DataSource = ccliente.consultaestadocivil(cbestadocivil.Text);
                    }
                    break;

                case "Telefone":
                    if(msktelefone.Text == "")
                    {
                        MessageBox.Show("Digite um número de Telefone antes de consultar", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        dgvcliente.DataSource = ccliente.consultatelefone(msktelefone.Text);
                    }
                    break;
            }
        }

        private void dgvcliente_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvcliente_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(MessageBox.Show("Deseja atualizar/ excluir esse cliente?", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cadcliente ccliente = new cadcliente();
                classcliente cccliente = new classcliente();

                cccliente.retornaconsulta(Convert.ToInt32(dgvcliente.SelectedRows[0].Cells[0].Value));

                ccliente.txtcod.Text = cccliente.cod_cliente.ToString();
                ccliente.txtnome.Text = cccliente.nome_cliente.ToString();
                if(cccliente.sexo == "M")
                {
                    ccliente.rbmasculino.Checked = true;
                }
                else
                {
                    ccliente.rbfeminino.Checked = true;
                }
                ccliente.mskdatanasc.Text = cccliente.data_nasc.ToString();
                ccliente.estadocivil = cccliente.estado_civil;
                ccliente.mskcpf.Text = cccliente.cpf.ToString();
                ccliente.mskrg.Text = cccliente.rg.ToString();
                ccliente.txtemail.Text = cccliente.email.ToString();
                ccliente.msktelefone.Text = cccliente.telefone.ToString();
                ccliente.txtendereco.Text = cccliente.endereco.ToString();
                ccliente.txtcomplemento.Text = cccliente.complemento.ToString();
                ccliente.txtnumero.Text = cccliente.numero.ToString();
                ccliente.txtbairro.Text = cccliente.bairro.ToString();
                ccliente.txtcidade.Text = cccliente.cidade.ToString();
                ccliente.estado = cccliente.estado;
                ccliente.mskcep.Text = cccliente.cep.ToString();
                ccliente.datacad = cccliente.data_cadastro;
                if(cccliente.status == 1)
                {
                    ccliente.cbstatus.Checked = true;
                }
                else
                {
                    ccliente.cbstatus.Checked = false;
                }

                ccliente.tipo = "update";

                ccliente.ShowDialog();
                btcon_Click(this, new EventArgs());
            }
        }

        private void dgvcliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btcon_MouseHover(object sender, EventArgs e)
        {
            btcon.ForeColor = Color.White;
            btcon.BackColor = Color.DodgerBlue;
        }

        private void btcon_MouseLeave(object sender, EventArgs e)
        {
            btcon.ForeColor = Color.DodgerBlue;
            btcon.BackColor = Color.White;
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

        private void concliente_MouseDown(object sender, MouseEventArgs e)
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

        private void mskcep_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(mskcep.Text == "     -")
            {
                mskcep.SelectionStart = 0;
            }
        }

        private void msktelefone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(msktelefone.Text == "(  )     -")
            {
                msktelefone.SelectionStart = 0;
            }
        }
    }
}
