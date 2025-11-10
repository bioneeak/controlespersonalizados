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
    public partial class cadfunc : Form
    {
        public cadfunc()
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

        public string tipo, estado, estadocivil, sexo;
        public DateTime datacad;
        public int setor;

        private void clear()
        {
            txtnome.Clear();
            mskdatanasc.Clear();
            cbestadocivil.SelectedItem = "Solteiro(a)";
            mskcpf.Clear();
            mskrg.Clear();
            txtsalario.Clear();
            cbsetor.SelectedIndex = -1;
            txtsalario.Clear();
            mskadmissao.Clear();
            mskdemissao.Clear();
            txtemail.Clear();
            msktelefone.Clear();
            txtendereco.Clear();
            txtcomplemento.Clear();
            txtnmr.Clear();
            txtbairro.Clear();
            txtcidade.Clear();
            cbestado.SelectedItem = "SP";
            mskcep.Clear();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "" && mskdatanasc.Text != "  /  /" && mskcpf.Text != "   -   -   /" && mskrg.Text != "  ,   ,   -" && txtemail.Text != "" && msktelefone.Text != "(  )     -" && txtendereco.Text != "" && txtnmr.Text != "" && txtbairro.Text != "" && txtcidade.Text != "" && mskcep.Text != "     -" && mskadmissao.Text != "  /  /")
            {
                classfunc cfunc = new classfunc();

                cfunc.cod_func = Convert.ToInt32(txtcod.Text);
                cfunc.nome_func = txtnome.Text;
                if(rbmasculino.Checked)
                {
                    cfunc.sexo = "M";
                }
                else
                {
                    cfunc.sexo = "F";
                }
                cfunc.cod_setor = cbsetor.SelectedIndex + 1;
                cfunc.data_nasc = Convert.ToDateTime(mskdatanasc.Text);
                cfunc.estado_civil = cbestadocivil.Text;
                cfunc.cpf = mskcpf.Text;
                cfunc.rg = mskrg.Text;

                if (txtsalario.Text == "")
                {
                    cfunc.salario = 0;
                }
                else
                {
                    cfunc.salario = Convert.ToDecimal(txtsalario.Text);
                }

                cfunc.email = txtemail.Text;
                cfunc.telefone = msktelefone.Text;
                cfunc.endereco = txtendereco.Text;

                if (txtcomplemento.Text == "")
                {
                    cfunc.complemento = "";
                }
                else
                {
                    cfunc.complemento = txtcomplemento.Text;
                }

                cfunc.numero = Convert.ToInt32(txtnmr.Text);
                cfunc.bairro = txtbairro.Text;
                cfunc.cidade = txtcidade.Text;
                cfunc.estado = cbestado.Text;
                cfunc.cep = mskcep.Text;
                cfunc.data_cadastro = DateTime.Now;
                cfunc.data_admissao = Convert.ToDateTime(mskadmissao.Text);

                if (mskdemissao.Text == "  /  /")
                {
                    cfunc.data_demissao = DateTime.MinValue;
                }
                else
                {
                    cfunc.data_demissao = Convert.ToDateTime(mskdemissao.Text);
                }

                if(cbstatus.Checked)
                {
                    cfunc.status = 1;
                }
                else
                {
                    cfunc.status = 0;
                }

                if (mskdemissao.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Demissão está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                if (mskadmissao.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Admissão está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                if (mskdatanasc.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Nascimento está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                int resp = cfunc.updatefunc();

                if (resp == 1)
                {
                    MessageBox.Show("Funcionário: " + cfunc.nome_func + " Atualizado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível atualizar o Funcionário!", "Atenção!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios!", "Atenção!", MessageBoxButtons.OK);
            }
        }

        private void btdelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Tem Certeza que deseja excluir esse funcionário?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                classfunc cfunc = new classfunc();
                cfunc.cod_func = Convert.ToInt32(txtcod.Text);

                int resp = cfunc.deletefunc();

                if (resp == 1)
                {
                    MessageBox.Show("Funcionário: " + cfunc.nome_func + "Excluído com sucesso!", "Atenção", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar a Exclusão!", "Atenção", MessageBoxButtons.OK);
                }
            }
        }

        private void mskdatanasc_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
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

        private void txtsalario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }

        private void mskadmissao_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(mskadmissao.Text == "  /  /")
            {
                mskadmissao.SelectionStart = 0;
            }
        }

        private void mskadmissao_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (!e.IsValidInput)
            {
                MessageBox.Show("A Data inserida está inválida", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                mskadmissao.Focus();
                mskadmissao.Clear();
            }
        }

        private void mskdemissao_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (mskdemissao.Text == "  /  /")
            {
                mskdemissao.SelectionStart = 0;
            }
        }

        private void mskdemissao_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (!e.IsValidInput)
            {
                MessageBox.Show("A Data inserida está inválida", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                mskdemissao.Focus();
                mskdemissao.Clear();
            }
        }

        private void btcad_MouseHover(object sender, EventArgs e)
        {
        }

        private void btcad_MouseLeave(object sender, EventArgs e)
        {
        }

        private void label24_Click(object sender, EventArgs e)
        {
           if (string.IsNullOrWhiteSpace(txtnome.Text) && mskdatanasc.Text == "  /  /" && mskcpf.Text == "   -   -   /" && mskrg.Text == "  ,   ,   -" && string.IsNullOrWhiteSpace(txtemail.Text) && msktelefone.Text == "(  )     -" && string.IsNullOrWhiteSpace(txtendereco.Text) && string.IsNullOrWhiteSpace(txtnmr.Text) && string.IsNullOrWhiteSpace(txtbairro.Text) && string.IsNullOrWhiteSpace(txtcidade.Text) && mskcep.Text == "     -" && mskadmissao.Text == "  /  /")
            {  
                this.Close();
            }
           else
            {
                if(MessageBox.Show("Tem certeza que deseja sair? Todo os campos preenchidos serão apagados", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }


        private void label24_MouseHover(object sender, EventArgs e)
        {
            label24.ForeColor = Color.DodgerBlue;
        }

        private void label24_MouseLeave(object sender, EventArgs e)
        {
            label24.ForeColor = Color.Black;
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
           e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);   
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

        private void txtcidade_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtbairro_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetter(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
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
            if(mskrg.Text == "  .   .   -")
            {
                mskrg.SelectionStart = 0;
            }
        }

        private void msktelefone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(msktelefone.Text == "(  )     -")
            {
                msktelefone.SelectionStart = 0;
            }
        }

        private void mskcep_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(mskcep.Text == "     -")
            {
                mskcep.SelectionStart = 0;
            }
        }

        private void cadfunc_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void txtnmr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void mskdemissao_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void mskdatanasc_Leave(object sender, EventArgs e)
        {
            if(mskdatanasc.Text != "  /  /")
            {
                DateTime nasc = Convert.ToDateTime(mskdatanasc.Text);
                DateTime nascmax = new DateTime(1950, 01, 01);
                
                if(nasc < nascmax)
                {
                    MessageBox.Show("a Data inserida está errada, muito antiga", "Atenção", MessageBoxButtons.OK);
                    mskdatanasc.Text = "01/01/1951";
                    mskdatanasc.Focus();
                }

                if(nasc > DateTime.Now)
                {
                    MessageBox.Show("a Data inserida está errada, o nascimento está após o dia de hoje", "Atenção", MessageBoxButtons.OK);
                    mskdatanasc.Text = "01/01/1951";
                    mskdatanasc.Focus();
                }

                if(mskadmissao.Text != "  /  /")
                {
                    DateTime admissao = Convert.ToDateTime(mskadmissao.Text);

                    if(admissao == nasc)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão e nascimento são iguais", "Atenção", MessageBoxButtons.OK);
                        mskdatanasc.Text = "01/01/1951";
                        mskdatanasc.Focus();
                    }

                    if(admissao < nasc)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão é anterior a data de nascimento", "Atenção", MessageBoxButtons.OK);
                        mskdatanasc.Text = "01/01/1951";
                        mskdatanasc.Focus();
                    }
                }
            }
            else
            {
                mskdatanasc.Text = "01/01/1951";
            }
        }

        private void mskadmissao_MouseLeave(object sender, EventArgs e)
        {

        }

        private void mskadmissao_Leave(object sender, EventArgs e)
        {
            if (mskadmissao.Text != "  /  /")
            {
                DateTime admissao = Convert.ToDateTime(mskadmissao.Text);

                if (admissao > DateTime.Now)
                {
                    MessageBox.Show("a Data inserida está errada, a admissao está após o dia de hoje", "Atenção", MessageBoxButtons.OK);
                    mskadmissao.Text = "01/01/1951";
                    mskadmissao.Focus();
                }

                if (mskdatanasc.Text != "  /  /")
                {
                    DateTime nasc = Convert.ToDateTime(mskdatanasc.Text);

                    if (admissao == nasc)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão e nascimento são iguais", "Atenção", MessageBoxButtons.OK);
                        mskadmissao.Text = "01/01/1951";
                        mskadmissao.Focus();
                    }

                    if (admissao < nasc)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão é anterior a data de nascimento", "Atenção", MessageBoxButtons.OK);
                        mskadmissao.Text = "01/01/1951";
                        mskadmissao.Focus();
                    }
                }
            }
            else
            {
                mskadmissao.Text = "01/01/1951";
            }
        }

        private void mskdemissao_Leave(object sender, EventArgs e)
        {
            if (mskdemissao.Text != "  /  /")
            {
                DateTime demissao = Convert.ToDateTime(mskdemissao.Text);

                if (demissao > DateTime.Now)
                {
                    MessageBox.Show("a Data inserida está errada, a admissao está após o dia de hoje", "Atenção", MessageBoxButtons.OK);
                    mskdemissao.Text = "01/01/1951";
                    mskdemissao.Focus();
                }

                if (mskdatanasc.Text != "  /  /")
                {
                    DateTime nasc = Convert.ToDateTime(mskdatanasc.Text);

                    if (demissao == nasc)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão e nascimento são iguais", "Atenção", MessageBoxButtons.OK);
                        mskdemissao.Text = "01/01/1951";
                        mskdatanasc.Focus();
                    }

                    if (demissao < nasc)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão é anterior a data de nascimento", "Atenção", MessageBoxButtons.OK);
                        mskdemissao.Text = "01/01/1951";
                        mskdatanasc.Focus();
                    }
                }

                if(mskadmissao.Text != "  /  /")
                {
                    DateTime admissao = Convert.ToDateTime(mskadmissao.Text);

                    if(admissao == demissao)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de admissão e demissão são iguais", "Atenção", MessageBoxButtons.OK);
                        mskdemissao.Text = "01/01/1951";
                        mskdemissao.Focus();
                    }

                    if(demissao < admissao)
                    {
                        MessageBox.Show("a Data inserida está errada, a data de demissão está antes da de admissão", "Atenção", MessageBoxButtons.OK);
                        mskdemissao.Text = "01/01/1951";
                        mskdemissao.Focus();
                    }
                }
            }
            else
            {
                mskdemissao.Text = "01/01/1951";
            }
        }

        private void cadfunc_Load(object sender, EventArgs e)
        {
            classsetor csetor = new classsetor();
            cbsetor.DataSource = csetor.buscarsetor();
            cbsetor.DisplayMember = "nome_setor";
            cbsetor.ValueMember = "cod_setor";

            cbestadocivil.Items.Add("Solteiro(a)");
            cbestadocivil.Items.Add("Casado(a)");
            cbestadocivil.Items.Add("Divorciado(a)");
            cbestadocivil.Items.Add("Viúvo(a)");
            cbestadocivil.Items.Add("Separado Judicialmente");

            cbestadocivil.SelectedItem = "Solteiro(a)";

            lbcadastro.Text = "DATA DE CADASTRO " + DateTime.Now.ToShortDateString();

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

            if(tipo == "update")
            {
                cbstatus.Enabled = true;
                btcad.Enabled = false;
                btupdate.Enabled = true;
                btdelete.Enabled = true;
                cbestado.SelectedItem = estado;
                cbestadocivil.SelectedItem = estadocivil;
                cbsetor.SelectedValue = setor;
                mskdemissao.Enabled = true;
                lbcadastro.Text = "DATA DE CADASTRO " + datacad.ToShortDateString();
                lbtitulo.Text = "ATUALIZAÇÃO DE FUNCIONÁRIO";
            }
            else
            {
                btupdate.Enabled = false;
                btdelete.Enabled = false;
            }
        }

        private void btcad_Click(object sender, EventArgs e)
        {
            if (txtnome.Text != "" || txtnome.Text != " " && mskdatanasc.Text != "  /  /" && mskcpf.Text != "   -   -   /" && mskrg.Text != "  ,   ,   -" && txtemail.Text != "" || txtemail.Text != " " && msktelefone.Text != "(  )     -" && txtendereco.Text != "" || txtendereco.Text != "" && txtnmr.Text != "" || txtnmr.Text != " " && txtbairro.Text != "" || txtbairro.Text != " " && txtcidade.Text != "" || txtcidade.Text != " " && mskcep.Text != "     -" && mskadmissao.Text != "  /  /")
            {
                classfunc cfunc = new classfunc();

                cfunc.nome_func = txtnome.Text;
                if(rbmasculino.Checked)
                {
                    cfunc.sexo = "M";
                }
                else
                {
                    cfunc.sexo = "F";
                }
                cfunc.cod_setor = cbsetor.SelectedIndex + 1;
                cfunc.data_nasc = Convert.ToDateTime(mskdatanasc.Text);
                cfunc.estado_civil = cbestadocivil.Text;
                cfunc.cpf = mskcpf.Text;
                cfunc.rg = mskrg.Text;

                if(txtsalario.Text == "")
                {
                    cfunc.salario = 0;
                }
                else
                {
                cfunc.salario = Convert.ToDecimal(txtsalario.Text);
                }

                cfunc.email = txtemail.Text;
                cfunc.telefone = msktelefone.Text;
                cfunc.endereco = txtendereco.Text;

                if(txtcomplemento.Text == "")
                {
                    cfunc.complemento = "";
                }
                else
                {
                cfunc.complemento = txtcomplemento.Text;
                }

                cfunc.numero = Convert.ToInt32(txtnmr.Text);
                cfunc.bairro = txtbairro.Text;
                cfunc.cidade = txtcidade.Text;
                cfunc.estado = cbestado.Text;
                cfunc.cep = mskcep.Text;
                cfunc.data_cadastro = DateTime.Now;
                cfunc.data_admissao = Convert.ToDateTime(mskadmissao.Text);

                if(mskdemissao.Text == "  /  /")
                {
                    cfunc.data_demissao = DateTime.MinValue;
                }
                else
                {
                cfunc.data_demissao = Convert.ToDateTime(mskdemissao.Text);
                }

                cfunc.status = 1;

                if (mskdemissao.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Demissão está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                if (mskadmissao.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Admissão está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                if (mskdatanasc.Text == "01/01/1951")
                {
                    MessageBox.Show("A Data de Nascimento está errada, corrija para que seja possível realizar o cadastro", "Atenção", MessageBoxButtons.OK);
                }

                int resp = cfunc.cadfunc();

                if (resp == 1)
                {
                    MessageBox.Show("Funcionário: " + cfunc.nome_func + " Cadastrado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                    clear();
                }
                else
                {
                    MessageBox.Show("Não foi possível cadastrar o Funcionário!", "Atenção!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios!", "Atenção!", MessageBoxButtons.OK);
            }
        }
    }
}

