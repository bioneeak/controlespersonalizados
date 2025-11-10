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
    public partial class cadcliente : Form
    {
        public cadcliente()
        {
            InitializeComponent();
        }

        public string estado, estadocivil, tipo;
        public DateTime datacad;

        // mover form
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        private void clear()
        {
            txtnome.Clear();
            mskdatanasc.Clear();
            mskcpf.Clear();
            mskrg.Clear();
            txtemail.Clear();
            msktelefone.Clear();
            txtendereco.Clear();
            txtcomplemento.Clear();
            txtnumero.Clear();
            txtbairro.Clear();
            txtcidade.Clear();
            cbestado.SelectedItem = "SP";
            cbestadocivil.SelectedItem = "Solteiro(a)";
            mskcep.Clear();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cadcliente_Load(object sender, EventArgs e)
        {
            cbestado.Items.Add("AC");
            cbestado.Items.Add("AL");
            cbestado.Items.Add("AP");
            cbestado.Items.Add("AM");
            cbestado.Items.Add("BA");
            cbestado.Items.Add("CE");
            cbestado.Items.Add("ES");
            cbestado.Items.Add("GO");
            cbestado.Items.Add("MA");
            cbestado.Items.Add("MT");
            cbestado.Items.Add("MS");
            cbestado.Items.Add("MG");
            cbestado.Items.Add("PA");
            cbestado.Items.Add("PB");
            cbestado.Items.Add("PR");
            cbestado.Items.Add("PE");
            cbestado.Items.Add("PI");
            cbestado.Items.Add("RJ");
            cbestado.Items.Add("RN");
            cbestado.Items.Add("RS");
            cbestado.Items.Add("RO");
            cbestado.Items.Add("RR");
            cbestado.Items.Add("SC");
            cbestado.Items.Add("SP");
            cbestado.Items.Add("SE");
            cbestado.Items.Add("TO");

            cbestado.SelectedItem = "SP";

            cbestadocivil.Items.Add("Solteiro(a)");
            cbestadocivil.Items.Add("Casado(a)");
            cbestadocivil.Items.Add("Divorciado(a)");
            cbestadocivil.Items.Add("Viúvo(a)");
            cbestadocivil.Items.Add("Separado Judicialmente");

            cbestadocivil.SelectedItem = "Solteiro(a)";

            lbdatacadastro.Text = "DATA DE CADASTRO " + DateTime.Now.ToShortDateString();

            if(tipo == "update")
            {
                lbtitulo.Text = "ATUALIZAÇÃO DE CLIENTE";
                btcad.Enabled = false;
                btupdate.Enabled = true;
                btdelete.Enabled = true;
                cbstatus.Enabled = true;
                cbestado.SelectedItem = estado;
                cbestadocivil.SelectedItem = estadocivil;
                lbdatacadastro.Text = "DATA DE CADASTRO " + Convert.ToString(datacad.ToShortDateString());
            }
            else
            {
                btupdate.Enabled = false;
                btdelete.Enabled = false;
            }

            KeyPreview = true;
        }

        private void btdelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Você tem certeza que quer excluir esse cliente?", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                classcliente ccliente = new classcliente();
                ccliente.cod_cliente = Convert.ToInt32(txtcod.Text);
                ccliente.nome_cliente = txtnome.Text;

                int resp = ccliente.deletecliente();

                if (resp == 1)
                {
                    MessageBox.Show("Cliente: " + ccliente.nome_cliente + " Excluído!", "Atenção!", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível excluir o Cliente!", "Atenção!", MessageBoxButtons.OK);
                }
            }
        }

        void mskdatanasc_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (!e.IsValidInput)
            {
                MessageBox.Show("A Data inserida está inválida", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                mskdatanasc.Focus();
                mskdatanasc.Clear();
            }

        }

        private void mskdatanasc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (mskdatanasc.Text == "  /  /")
            {
                mskdatanasc.SelectionStart = 0;
            }

        }

        private void txtnumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btcad_MouseHover(object sender, EventArgs e)
        {
            btcad.ForeColor = Color.White;
            btcad.BackColor = Color.DodgerBlue;
        }

        private void btcad_MouseLeave(object sender, EventArgs e)
        {
            btcad.ForeColor = Color.DodgerBlue;
            btcad.BackColor = Color.WhiteSmoke;
        }

        private void btupdate_MouseHover(object sender, EventArgs e)
        {
            btupdate.ForeColor = Color.White;
            btupdate.BackColor = Color.DodgerBlue;
        }

        private void btupdate_MouseLeave(object sender, EventArgs e)
        {
            btupdate.ForeColor = Color.DodgerBlue;
            btupdate.BackColor = Color.WhiteSmoke;
        }

        private void btdelete_MouseHover(object sender, EventArgs e)
        {
            btdelete.ForeColor = Color.White;
            btdelete.BackColor = Color.DodgerBlue;
        }

        private void btdelete_MouseLeave(object sender, EventArgs e)
        {
            btdelete.ForeColor = Color.DodgerBlue;
            btdelete.BackColor = Color.WhiteSmoke;
        }

        private void label20_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "" || txtnome.Text != " " && mskdatanasc.Text != "  /  /" && mskcpf.Text != "   -   -   /" && mskrg.Text != "  ,   ,   -" && txtemail.Text != "" || txtemail.Text != " " && msktelefone.Text != "(  )     -" && txtendereco.Text != "" || txtendereco.Text != " " && txtnumero.Text != "" || txtnumero.Text != " " && txtbairro.Text != "" || txtbairro.Text != " " && txtcidade.Text != "" || txtcidade.Text != " " && mskcep.Text != "     -")
            {
                if(MessageBox.Show("Tem Certeza que deseja sair? Tudo que foi escrito será apagado.", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                this.Close();
                }
            }
            else
            {
                this.Close();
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

        private void mskcpf_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(mskcpf.Text == "   -   -   /")
            {
                mskcpf.SelectionStart = 0;
            }
        }

        private void mskrg_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(mskrg.Text == "  ,   ,   -")
            {
                mskrg.SelectionStart = 0;
            }
        }

        private void msktelefone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(msktelefone.Text != "(  )     -")
            {
                msktelefone.SelectionStart = 0;
            }
        }

        private void mskcep_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(mskcep.Text != "     -")
            {
                mskcep.SelectionStart = 0;
            }
        }

        private void cadcliente_MouseDown(object sender, MouseEventArgs e)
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

        private void mskdatanasc_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtemail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != '@'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '@') && ((sender as TextBox).Text.IndexOf('@') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtendereco_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtcomplemento_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtbairro_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtcidade_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void mskdatanasc_Leave(object sender, EventArgs e)
        {
            if (mskdatanasc.Text != "  /  /")
            {
                DateTime nasc = Convert.ToDateTime(mskdatanasc.Text);
                DateTime nascmax = new DateTime(1950, 01, 01);

                if (nasc < nascmax)
                {
                    MessageBox.Show("a Data inserida está errada, muito antiga", "Atenção", MessageBoxButtons.OK);
                    mskdatanasc.Focus();
                }

                if (nasc > DateTime.Now)
                {
                    MessageBox.Show("a Data inserida está errada, o nascimento está após o dia de hoje", "Atenção", MessageBoxButtons.OK);
                    mskdatanasc.Focus();
                }
            }
            else
            {
                mskdatanasc.Text = "01/01/1951";
            }
        }

        private void btcad_Click(object sender, EventArgs e)
        {
            if(txtnome.Text != "" || txtnome.Text != " " && mskdatanasc.Text != "  /  /" && mskcpf.Text != "   -   -   /" && mskrg.Text != "  ,   ,   -" && txtemail.Text != "" || txtemail.Text != " " && msktelefone.Text != "(  )     -" && txtendereco.Text != "" || txtendereco.Text != " " && txtnumero.Text != "" || txtnumero.Text != " " && txtbairro.Text != "" || txtbairro.Text != " " && txtcidade.Text != "" || txtcidade.Text != " " && mskcep.Text != "     -")
            {
                classcliente ccliente = new classcliente();

                ccliente.nome_cliente = txtnome.Text;
                if(rbmasculino.Checked)
                {
                    ccliente.sexo = "M";
                }
                else
                {
                    ccliente.sexo = "F";
                }
                ccliente.data_nasc = Convert.ToDateTime(mskdatanasc.Text);
                ccliente.estado_civil = cbestadocivil.Text;
                ccliente.cpf = mskcpf.Text;
                ccliente.rg = mskrg.Text;
                ccliente.email = txtemail.Text;
                ccliente.telefone = msktelefone.Text;
                ccliente.endereco = txtendereco.Text;
                
                if(txtcomplemento.Text == "")
                {
                    ccliente.complemento = "";
                }
                else
                {
                    ccliente.complemento = txtcomplemento.Text;
                }

                ccliente.numero = Convert.ToInt32(txtnumero.Text);
                ccliente.bairro = txtbairro.Text;
                ccliente.cidade = txtcidade.Text;
                ccliente.estado = cbestado.Text;
                ccliente.cep = mskcep.Text;
                ccliente.data_cadastro = DateTime.Now;
                ccliente.status = 1;

                if (mskdatanasc.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Nascimento está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                int resp = ccliente.cadcliente();

                if (resp == 1)
                {
                    MessageBox.Show("Cliente: " + ccliente.nome_cliente + " Cadastrado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                    clear();
                }
                else
                {
                    MessageBox.Show("Não foi possível cadastrar o Cliente!", "Atenção!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios!", "Atenção!", MessageBoxButtons.OK);
            }
        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "" && mskdatanasc.Text != "  /  /" && mskcpf.Text != "   -   -   /" && mskrg.Text != "  ,   ,   -" && txtemail.Text != "" && msktelefone.Text != "(  )     -" && txtendereco.Text != "" && txtnumero.Text != "" && txtbairro.Text != "" && txtcidade.Text != "" && mskcep.Text != "     -")
            {
                classcliente ccliente = new classcliente();

                ccliente.cod_cliente = Convert.ToInt32(txtcod.Text);
                ccliente.nome_cliente = txtnome.Text;
                if (rbmasculino.Checked)
                {
                    ccliente.sexo = "M";
                }
                else
                {
                    ccliente.sexo = "F";
                }
                ccliente.data_nasc = Convert.ToDateTime(mskdatanasc.Text);
                ccliente.estado_civil = cbestadocivil.Text;
                ccliente.cpf = mskcpf.Text;
                ccliente.rg = mskrg.Text;
                ccliente.email = txtemail.Text;
                ccliente.telefone = msktelefone.Text;
                ccliente.endereco = txtendereco.Text;

                if (txtcomplemento.Text == "")
                {
                    ccliente.complemento = "";
                }
                else
                {
                    ccliente.complemento = txtcomplemento.Text;
                }

                ccliente.numero = Convert.ToInt32(txtnumero.Text);
                ccliente.bairro = txtbairro.Text;
                ccliente.cidade = txtcidade.Text;
                ccliente.estado = cbestado.Text;
                ccliente.cep = mskcep.Text;
                if(cbstatus.Checked)
                {
                    ccliente.status = 1;
                }
                else
                {
                    ccliente.status = 0;
                }

                if (mskdatanasc.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Nascimento está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                int resp = ccliente.updatecliente();

                if (resp == 1)
                {
                    MessageBox.Show("Cliente: " + ccliente.nome_cliente + " Atualizado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível atualizar o Cliente!", "Atenção!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios!", "Atenção!", MessageBoxButtons.OK);
            }
        }

    }
}

