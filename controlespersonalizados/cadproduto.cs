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
    public partial class cadproduto : Form
    {
        public cadproduto()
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

        public string tipo, corgrip, corpaddle;
        public int marca, modelo;
        public DateTime datacad;

        private void clear()
        {
            txtnome.Clear();
            cbperso.Checked = false;
            txtarte.Clear();
            cbpaddle.Checked = false;
            cbcorpaddle.SelectedIndex = -1;
            cbgrip.Checked = false;
            cbcorgrip.SelectedIndex = -1;
            txtvalorcompra.Clear();
            txtmargemlucro.Clear();
            txtvalortotal.Clear();
            txtqntd.Clear();
        }

        private void cadproduto_Load(object sender, EventArgs e)
        {
            classmarca cmarca = new classmarca();
            cbmarca.DataSource = cmarca.buscarmarca();
            cbmarca.DisplayMember = "nome_marca";
            cbmarca.ValueMember = "cod_marca";

            classmodelo cmodelo = new classmodelo();
            cbmodelo.DataSource = cmodelo.buscarmodelo();
            cbmodelo.DisplayMember = "nome_modelo";
            cbmodelo.ValueMember = "cod_modelo";

            lbdata.Text = "DATA DE CADASTRO " + DateTime.Now.ToShortDateString();

            cbcorpaddle.Items.Add("Vermelho");
            cbcorpaddle.Items.Add("Azul");
            cbcorpaddle.Items.Add("Verde");
            cbcorpaddle.Items.Add("Rosa");
            cbcorpaddle.Items.Add("Preto");
            cbcorpaddle.Items.Add("Roxo");
            cbcorpaddle.Items.Add("Amarelo");
            cbcorpaddle.Items.Add("Laranja");
            cbcorpaddle.Items.Add("Cinza");
            cbcorpaddle.Items.Add("Branco");
            cbcorpaddle.Items.Add("Marrom");

            cbcorpaddle.Sorted = true;

            cbcorgrip.Items.Add("Vermelho");
            cbcorgrip.Items.Add("Azul");
            cbcorgrip.Items.Add("Verde");
            cbcorgrip.Items.Add("Rosa");
            cbcorgrip.Items.Add("Preto");
            cbcorgrip.Items.Add("Roxo");
            cbcorgrip.Items.Add("Amarelo");
            cbcorgrip.Items.Add("Laranja");
            cbcorgrip.Items.Add("Cinza");
            cbcorgrip.Items.Add("Branco");
            cbcorgrip.Items.Add("Marrom");

            cbcorgrip.Sorted = true;

            if(tipo == "update")
            {
                lbtitulo.Text = "ATUALIZAÇÃO DE CONTROLE";
                btcad.Enabled = false;
                btupdate.Enabled = true;
                btdelete.Enabled = true;
                cbstatus.Enabled = true;
                cbmarca.SelectedValue = marca;
                cbmodelo.SelectedValue = modelo;
                cbcorgrip.SelectedItem = corgrip;
                cbcorpaddle.SelectedItem = corpaddle;
                lbdata.Text = "DATA DE CADASTRO " + Convert.ToString(datacad.ToShortDateString());
            }
            else
            {
                btupdate.Enabled = false;
                btdelete.Enabled = false;
            }
        }

        private void cbmarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            calcproduto();
        }

        private void cbmodelo_SelectedIndexChanged(object sender, EventArgs e)
        {
            calcproduto();
        }

        private void cbperso_CheckedChanged(object sender, EventArgs e)
        {
            if(cbperso.Checked)
            {
                txtarte.ReadOnly = false;
            }
            else
            {
                txtarte.ReadOnly = true;
                txtarte.Clear();
            }
        }

        private void cbpaddle_CheckedChanged(object sender, EventArgs e)
        {
            if(cbpaddle.Checked)
            {
                cbcorpaddle.Enabled = true;
            }
            else
            {
                cbcorpaddle.Enabled = false;
                cbcorpaddle.SelectedIndex = -1;
            }
        }

        private void cbgrip_CheckedChanged(object sender, EventArgs e)
        {
            if(cbgrip.Checked)
            {
                cbcorgrip.Enabled = true;
            }
            else
            {
                cbcorgrip.Enabled = false;
                cbcorgrip.SelectedIndex = -1;
            }
        }

        private void btcad_Click(object sender, EventArgs e)
        {
            classproduto cproduto = new classproduto();

            if(cbmarca.Text != "" &&  cbmodelo.Text !="" && txtnome.Text != "" && txtqntd.Text != "")
            {
                cproduto.cod_marca = Convert.ToInt32(cbmarca.SelectedValue);
                cproduto.cod_modelo = Convert.ToInt32(cbmodelo.SelectedValue);
                cproduto.nome_produto = txtnome.Text;
                cproduto.valor_produto = Convert.ToDecimal(txtvalortotal.Text);
                cproduto.qntd = Convert.ToInt32(txtqntd.Text);

                if(cbperso.Checked == true)
                {
                    cproduto.personalizado = 1;
                    
                }
                else
                {
                    cproduto.personalizado = 0;
                }

                if(cbperso.Checked && txtarte.Text == "")
                {
                    MessageBox.Show("O Campo Arte está vazio enquanto a seleção Personalizado está selecionado, preencha o campo Arte ou retire a seleção Personalizado", "Atenção!", MessageBoxButtons.OK);
                    txtarte.Focus();
                }
                else
                {
                    cproduto.arte = txtarte.Text;
                }

                if(cbpaddle.Checked == true)
                {
                    cproduto.paddle = 1;
                }
                else
                {
                    cproduto.paddle = 0;
                }

                if(cbpaddle.Checked && cbcorpaddle.Text == "")
                {
                    MessageBox.Show("O Campo Cor do Paddle está vazio enquanto a seleção Paddle está selecionado, preencha o campo Cor do Paddle ou retire a seleção Paddle", "Atenção!", MessageBoxButtons.OK);
                    cbcorpaddle.Focus();
                }
                else
                {
                    cproduto.cor_paddle = cbcorpaddle.Text;
                }

                if(cbgrip.Checked == true)
                {
                    cproduto.grip = 1;
                }
                else
                {
                    cproduto.grip = 0;
                }

                if(cbgrip.Checked && cbcorgrip.Text == "")
                {
                    MessageBox.Show("O Campo Cor do Grip está vazio enquanto a seleção Grip está selecionado, preencha o campo Cor do Grip ou retire a seleção Grip", "Atenção", MessageBoxButtons.OK);
                    cbcorgrip.Focus();
                }
                else
                {
                    cproduto.cor_grip = cbcorgrip.Text;
                }

                cproduto.data_cadastro = DateTime.Now;
                cproduto.status = 1;

                int resp = cproduto.cadproduto();

                if(resp == 1)
                {
                    MessageBox.Show("Produto: " + cproduto.nome_produto + " Cadastrado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                    clear();
                }
                else
                {
                    MessageBox.Show("Não foi possível cadastrar o Produto!", "Atenção!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios!", "Atenção!", MessageBoxButtons.OK);
            }
        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            classproduto cproduto = new classproduto();

            if (cbmarca.Text != "" || cbmodelo.Text != "" || txtnome.Text != "")
            {
                cproduto.cod_produto = Convert.ToInt32(txtcod.Text);
                cproduto.cod_marca = Convert.ToInt32(cbmarca.SelectedValue);
                cproduto.cod_modelo = Convert.ToInt32(cbmodelo.SelectedValue);
                cproduto.nome_produto = txtnome.Text;
                cproduto.valor_produto = Convert.ToDecimal(txtvalortotal.Text);
                cproduto.qntd = Convert.ToInt32(txtqntd.Text);

                if (cbperso.Checked == true)
                {
                    cproduto.personalizado = 1;

                }
                else
                {
                    cproduto.personalizado = 0;
                }

                if (cbperso.Checked && txtarte.Text == "")
                {
                    MessageBox.Show("O Campo Arte está vazio enquanto a seleção Personalizado está selecionado, preencha o campo Arte ou retire a seleção Personalizado", "Atenção!", MessageBoxButtons.OK);
                    txtarte.Focus();
                }
                else
                {
                    cproduto.arte = txtarte.Text;
                }

                if (cbpaddle.Checked == true)
                {
                    cproduto.paddle = 1;
                }
                else
                {
                    cproduto.paddle = 0;
                }

                if (cbpaddle.Checked && cbcorpaddle.Text == "")
                {
                    MessageBox.Show("O Campo Cor do Paddle está vazio enquanto a seleção Paddle está selecionado, preencha o campo Cor do Paddle ou retire a seleção Paddle", "Atenção!", MessageBoxButtons.OK);
                    cbcorpaddle.Focus();
                }
                else
                {
                    cproduto.cor_paddle = cbcorpaddle.Text;
                }

                if (cbgrip.Checked == true)
                {
                    cproduto.grip = 1;
                }
                else
                {
                    cproduto.grip = 0;
                }

                if (cbgrip.Checked && cbcorgrip.Text == "")
                {
                    MessageBox.Show("O Campo Cor do Grip está vazio enquanto a seleção Grip está selecionado, preencha o campo Cor do Grip ou retire a seleção Grip", "Atenção", MessageBoxButtons.OK);
                    cbcorgrip.Focus();
                }
                else
                {
                    cproduto.cor_grip = cbcorgrip.Text;
                }

                if(cbstatus.Checked)
                {
                    cproduto.status = 1;
                }
                else
                {
                    cproduto.status = 0;
                }

                int resp = cproduto.updateproduto();

                if (resp == 1)
                {
                    MessageBox.Show("Produto: " + cproduto.nome_produto + " Atualizado com sucesso!", "Atenção!", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível atualizar o Produto!", "Atenção!", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Verifique todos os campos obrigatórios!", "Atenção!", MessageBoxButtons.OK);
            }
        }

        private void txtvalortotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtvalorcompra_TextChanged(object sender, EventArgs e)
        {
            calcproduto();
        }

        private void txtmargemlucro_TextChanged(object sender, EventArgs e)
        {
            calcproduto();
        }

        private void btdelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja excluir esse controle?", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                classproduto cproduto = new classproduto();
                cproduto.cod_produto = Convert.ToInt32(txtcod.Text);

                int resp = cproduto.deleteproduto();

                if(resp == 1)
                {
                    MessageBox.Show("Produto: " + cproduto.nome_produto + "Excluído com sucesso!", "Atenção", MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Não foi possível realizar a Exclusão!", "Atenção", MessageBoxButtons.OK);
                }
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtnome.Text) && string.IsNullOrWhiteSpace(txtarte.Text) && string.IsNullOrWhiteSpace(txtvalorcompra.Text) && string.IsNullOrWhiteSpace(txtmargemlucro.Text))
            {
                this.Close();
            }
            else
            {
                if (MessageBox.Show("Tem Certeza que deseja sair? Tudo que foi escrito será apagado.", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }

        private void txtnome_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtarte_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtarte_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void txtqntd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cadproduto_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void txtvalorcompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtmargemlucro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public void calcproduto()
        {

            if(txtvalorcompra.Text != "" && txtmargemlucro.Text != "")
            {
            decimal valorcompra = Convert.ToDecimal(txtvalorcompra.Text);
            decimal margemlucro = Convert.ToDecimal(txtmargemlucro.Text);
            decimal resultado = 0;

            resultado = (margemlucro / 100 * valorcompra) + valorcompra;

            txtvalortotal.Text = resultado.ToString();

                if(txtvalorcompra.Text == "" || txtmargemlucro.Text == "")
                {
                    txtvalortotal.Clear();
                }
            }

        }

    }
}
