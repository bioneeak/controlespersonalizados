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
    public partial class confunc : Form
    {
        public confunc()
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

        private void confunc_Load(object sender, EventArgs e)
        {
            cbcon.Items.Add("Nome");
            cbcon.Items.Add("Status");
            cbcon.Items.Add("Setor");
            cbcon.Items.Add("Bairro");
            cbcon.Items.Add("Estado Civil");

            cbcon.SelectedItem = "Status";

            classsetor csetor = new classsetor();

            cbsetor.DataSource = csetor.buscarsetor();
            cbsetor.DisplayMember = "nome_setor";
            cbsetor.ValueMember = "cod_setor";
            cbsetor.SelectedIndex = -1;

            cbestadocivil.Items.Add("Solteiro(a)");
            cbestadocivil.Items.Add("Casado(a)");
            cbestadocivil.Items.Add("Divorciado(a)");
            cbestadocivil.Items.Add("Viúvo(a)");
            cbestadocivil.Items.Add("Separado Judicialmente");

            cbestadocivil.SelectedItem = "Solteiro(a)";
        }

        private void cbcon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbcon.SelectedIndex == 0)
            {
                gbnome.Enabled = true;
                gbstatus.Enabled = false;
                gbsetor.Enabled = false;
                gbestadocivil.Enabled = false;
                gbbairro.Enabled = false;
                txtbairro.Clear();
            }
            if(cbcon.SelectedIndex == 1)
            {
                gbnome.Enabled = false;
                gbstatus.Enabled = true;
                gbsetor.Enabled = false;
                gbestadocivil.Enabled = false;
                gbbairro.Enabled = false;
                txtnome.Clear();
                txtbairro.Clear();
            }
            if(cbcon.SelectedIndex == 2)
            {
                gbnome.Enabled = false;
                gbstatus.Enabled = false;
                gbsetor.Enabled = true;
                gbestadocivil.Enabled = false;
                gbbairro.Enabled = false;
                txtnome.Clear();
                txtbairro.Clear();
            }
            if(cbcon.SelectedIndex == 3)
            {
                gbnome.Enabled = false;
                gbstatus.Enabled = false;
                gbsetor.Enabled = false;
                gbestadocivil.Enabled = false;
                gbbairro.Enabled = true;
                txtnome.Clear();
            }
            if(cbcon.SelectedIndex == 4)
            {
                gbnome.Enabled = false;
                gbstatus.Enabled = false;
                gbsetor.Enabled = false;
                gbestadocivil.Enabled = true;
                gbbairro.Enabled = false;
                txtnome.Clear();
                txtbairro.Clear();
            }
        }

        private void btcon_Click(object sender, EventArgs e)
        {
            classfunc cfunc = new classfunc();
            string pesquisa = cbcon.SelectedItem.ToString();

            switch (pesquisa)
            {
                case "Nome":
                    if(txtnome.Text == "")
                    {
                        MessageBox.Show("Digite um nome para assim realizar a consulta.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtnome.Focus();
                    }
                    else
                    {
                        dgvfunc.DataSource = cfunc.buscarnome(txtnome.Text);
                    }
                    break;

                case "Status":
                    if(rbativo.Checked)
                    {
                        dgvfunc.DataSource = cfunc.buscarstatus(1);
                    }
                    else
                    {
                        dgvfunc.DataSource = cfunc.buscarstatus(0);
                    }
                    break;

                case "Setor":
                    dgvfunc.DataSource = cfunc.buscarsetor(Convert.ToInt32(cbsetor.SelectedValue));
                    break;

                case "Bairro":
                    if(txtbairro.Text == "")
                    {
                        MessageBox.Show("Digite um bairro para assim realizar a consulta.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtbairro.Focus();
                    }
                    else
                    {
                        dgvfunc.DataSource = cfunc.buscarbairro(txtbairro.Text);
                    }
                    break;

                case "Estado Civil":
                    dgvfunc.DataSource = cfunc.buscarestadocivil(cbestadocivil.Text);
                    break;

            }
        }

        private void dgvfunc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(MessageBox.Show("Deseja atualizar/ excluir esse funcionário?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                cadfunc cfunc = new cadfunc();
                classfunc ccfunc = new classfunc();

                ccfunc.retornaconsulta(Convert.ToInt32(dgvfunc.SelectedRows[0].Cells[0].Value));
                cfunc.txtcod.Text = ccfunc.cod_func.ToString();
                cfunc.setor = ccfunc.cod_setor;
                cfunc.txtnome.Text = ccfunc.nome_func.ToString();
                cfunc.mskdatanasc.Text = ccfunc.data_nasc.ToString();
                cfunc.estadocivil = ccfunc.estado_civil;
                cfunc.mskcpf.Text = ccfunc.cpf.ToString();
                cfunc.mskrg.Text = ccfunc.rg.ToString();
                cfunc.txtsalario.Text = ccfunc.salario.ToString();
                cfunc.txtemail.Text = ccfunc.email.ToString();
                cfunc.msktelefone.Text = ccfunc.telefone.ToString();
                cfunc.txtendereco.Text = ccfunc.endereco.ToString();
                cfunc.txtcomplemento.Text = ccfunc.complemento.ToString();
                cfunc.txtnmr.Text = ccfunc.numero.ToString();
                cfunc.txtbairro.Text = ccfunc.bairro.ToString();
                cfunc.txtcidade.Text = ccfunc.cidade.ToString();
                cfunc.estado = ccfunc.estado;
                cfunc.mskcep.Text = ccfunc.cep.ToString();
                cfunc.datacad = ccfunc.data_cadastro;
                cfunc.mskadmissao.Text = ccfunc.data_admissao.ToString();
                cfunc.mskdemissao.Text = ccfunc.data_demissao.ToString();
                if(ccfunc.status == 1)
                {
                    cfunc.cbstatus.Checked = true;
                }
                else
                {
                    cfunc.cbstatus.Checked = false;
                }
                if(ccfunc.sexo == "M")
                {
                    cfunc.rbmasculino.Checked = true;
                }
                else
                {
                    cfunc.rbfeminino.Checked = true;
                }

                cfunc.tipo = "update";

                cfunc.ShowDialog();
                btcon_Click(this, new EventArgs());
            }
        }

        private void dgvfunc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtbairro_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void confunc_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}