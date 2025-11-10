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
    public partial class fvenda : Form
    {
        public fvenda()
        {
            InitializeComponent();
        }

        // criar a lista que será usada na grid de produtos vendidos
        private List<classvendaproduto> listavp = new List<classvendaproduto>();

        // variavel p/ contar quantas linhas foram add na grid de venda
        private decimal vendatotal = 0;

        // variavel p/ contar quantas linhas foram add na grid de venda
        private int itensvenda = 0;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        private void updategrid()
        {
            classproduto cproduto = new classproduto();

            // criar tabela temporaria
            DataTable dt = new DataTable();

            dt.Columns.Add(new DataColumn("Código"));
            dt.Columns.Add(new DataColumn("Produto"));
            dt.Columns.Add(new DataColumn("Quantidade"));
            dt.Columns.Add(new DataColumn("Valor"));

            // add as linhas do grid
            foreach (classvendaproduto item in listavp)
            {
                dt.Rows.Add(item.cod_produto, cproduto.buscarvendaproduto(item.cod_produto), item.qntd, item.preco);
                dt.AcceptChanges();
            }
            dgvvenda.DataSource = dt;

        }

        private void calcestoque(int qntd, int cod)
        {
            classproduto cproduto = new classproduto();
            cproduto.retornaconsulta(cod);
            int estoque = cproduto.qntd;
            cproduto.updateestoque(estoque - qntd, cod);
        }

        private void clear()
        {
            cbfunc.SelectedIndex = -1;
            txtpesquisacliente.Clear();
            dgvcliente.DataSource = null;
            txtpesquisaproduto.Clear();
            dgvproduto.DataSource = null;

            listavp.Clear();
            updategrid();
            dgvvenda.Refresh();

            txtvalortotal.Text = "0";
            txttotalvenda.Text = "0";
            txtvalordesconto.Text = "0";
            txttotaldesconto.Text = "0";

            txtqntdprodutos.Clear();
            cbformapagamento.SelectedIndex = -1;
            vendatotal = 0;

            txtvalorrecebido.Text = "0";
            txtvalortroco.Text = "0";
        }

        private void formVenda44_Load(object sender, EventArgs e)
        {
            //CARREGAR DATA DA VENDA
            txtdatavenda.Text = DateTime.Now.ToShortDateString();

            //COMBO FORMA DE PAGAMENTO
            cbformapagamento.Items.Add("Cartão de Crédito");
            cbformapagamento.Items.Add("Cartão de Débito");
            cbformapagamento.Items.Add("Dinheiro");
            cbformapagamento.Items.Add("Pix");
            cbformapagamento.SelectedIndex = -1;

            classfunc cfunc = new classfunc();
            cbfunc.DataSource = cfunc.vendafunc();
            cbfunc.DisplayMember = "nome_func";
            cbfunc.ValueMember = "cod_func";
            cbfunc.SelectedIndex = -1;
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void txtqntd_TextChanged(object sender, EventArgs e)
        {
            // verificar se o campo não está vazio ou nulo
            if (txtqntd.Text == "" || txtqntd.Text == "0")
            {
                MessageBox.Show("Informe uma quantidade", "Atenção", MessageBoxButtons.OK);
                txtqntd.Text = "01";
                txtqntd.SelectAll();
            }

            int qntdvendida = Convert.ToInt32(txtqntd.Text);
            int qntdestoque = Convert.ToInt32(txtqntd.Text);

            // verificar se a quantidade vendida é maior que a quantidade em estoque
            if(qntdvendida > qntdestoque)
            {
                MessageBox.Show("A quantidade disponível no estoque é de " + qntdestoque + " unidades", "Atenção", MessageBoxButtons.OK);
                txtqntd.Text = "01";
                txtqntd.SelectAll();
            }
            else
            {
                qntdvendida = Convert.ToInt32(txtqntd.Text);
                decimal valor = Convert.ToDecimal(txtvalor.Text);
                txttotal.Text = (qntdvendida * valor).ToString();
            }
        }

        private void cbfunc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btbuscarproduto_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtpesquisaproduto.Text))
            {
                MessageBox.Show("Favor Informar um Produto", "Atenção", MessageBoxButtons.OK);
            }
            {
                classproduto cproduto = new classproduto();
                dgvproduto.DataSource = cproduto.vendaproduto(txtpesquisaproduto.Text);
            }
        }

        private void btbuscarcliente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtpesquisacliente.Text))
            {
                MessageBox.Show("Favor informar um Cliente", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                classcliente ccliente = new classcliente();
                dgvcliente.DataSource = ccliente.vendacliente(txtpesquisacliente.Text);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtvalordesconto_TextChanged(object sender, EventArgs e)
        {
            if(txtvalordesconto.Text == "" || txtvalordesconto.Text == "0")
            {
                decimal valortotal = Convert.ToDecimal(txtvalortotal.Text);
                txttotalvenda.Text = valortotal.ToString("n2");
                txtvalordesconto.Text = "0";
                txtvalordesconto.SelectAll();
                txttotaldesconto.Text = "0,00";
            }
            else
            {
                descontoproduto();
            }
        }

        private void descontoproduto()
        {
            if (txtvalordesconto.Text != "" && txtvalortotal.Text != "")
            {
                decimal percentual = Convert.ToDecimal(txtvalordesconto.Text) / 100;
                decimal valorvenda = Convert.ToDecimal(txtvalortotal.Text);
                decimal valordesconto = percentual * valorvenda;
                txttotaldesconto.Text = valordesconto.ToString("n2");
                decimal totalvenda = valorvenda - valordesconto;
                txttotalvenda.Text = totalvenda.ToString("n2");

                if (txtvalortotal.Text == "" || txtvalordesconto.Text == "")
                {
                    txtvalordesconto.Clear();
                }
            }
        }

        private void btvenda_Click(object sender, EventArgs e)
        {
            if(cbfunc.SelectedIndex != -1 && dgvcliente.DataSource != null && dgvvenda.DataSource != null && cbformapagamento.SelectedIndex != -1)
            {
                classvenda cvenda = new classvenda();

                cvenda.valor_total = Convert.ToDecimal(txttotalvenda.Text);
                cvenda.desconto = Convert.ToDecimal(txttotaldesconto.Text);
                cvenda.metodo_pagamento = Convert.ToString(cbformapagamento.SelectedItem);
                cvenda.cod_cliente = Convert.ToInt32(dgvcliente.SelectedRows[0].Cells[0].Value);
                cvenda.cod_func = Convert.ToInt32(cbfunc.SelectedValue);
                cvenda.data_venda = DateTime.Now;

                bool resp = cvenda.cadvenda();

                if(resp == true)
                {
                    foreach (classvendaproduto item in listavp)
                    {
                        item.cod_venda = cvenda.cod_venda;
                        resp = item.cadvendaproduto();
                        calcestoque(item.qntd, item.cod_produto);
                    }
                    if(resp == true)
                    {
                        MessageBox.Show("Venda Realizada com sucesso!", "Atenção", MessageBoxButtons.OK);
                        clear();
                    }
                }
                else
                {
                    MessageBox.Show("Venda realizada com sucesso", "Atenção", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Preencha todos os campos", "Atenção", MessageBoxButtons.OK);
            }
        }

        private void label6_MouseHover(object sender, EventArgs e)
        {
            label6.ForeColor = Color.DodgerBlue;
        }

        private void label6_MouseLeave(object sender, EventArgs e)
        {
            label6.ForeColor = Color.Black;
        }

        private void btvenda_MouseHover(object sender, EventArgs e)
        {
            btvenda.ForeColor = Color.White;
            btvenda.BackColor = Color.DodgerBlue;
        }

        private void btvenda_MouseLeave(object sender, EventArgs e)
        {
            btvenda.ForeColor = Color.DodgerBlue;
            btvenda.BackColor = Color.White;
        }

        private void fvenda_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void btaddproduto_Click(object sender, EventArgs e)
        {
            int qntdpedido = Convert.ToInt32(txtqntd.Text);
            int qntestoque = Convert.ToInt32(txtestoque.Text);

            if (qntdpedido > qntestoque)
            {
                MessageBox.Show("Coloque a quantidade de produto disponível em estoque", "Atenção", MessageBoxButtons.OK);
                txtqntd.SelectAll();
            }
            else
            {
                decimal valoritem = 0;

                if (txttotal.Text == "")
                {
                    MessageBox.Show("Não há produtos para inserir", "Atenção", MessageBoxButtons.OK);
                }
                else
                {
                    valoritem = Convert.ToDecimal(txttotal.Text);
                    vendatotal = vendatotal + valoritem;
                    txtvalortotal.Text = vendatotal.ToString("n2");
                }

                itensvenda++;

                classvendaproduto cvp = new classvendaproduto();

                cvp.cod_produto = Convert.ToInt32(dgvproduto.SelectedRows[0].Cells[0].Value);
                cvp.qntd = Convert.ToInt32(txtqntd.Text);
                cvp.preco = Convert.ToDecimal(txttotal.Text);

                listavp.Add(cvp);

                txtqntdprodutos.Text = itensvenda.ToString();
                txtqntdprodutos.Text = listavp.Count.ToString();

                updategrid();

                txtproduto.Clear();
                txtqntd.Text = "01";
                txtvalor.Clear();
                txttotal.Clear();
                txtqntdprodutos.Clear();
                txtvalordesconto.Text = "0";
                txtvalordesconto_TextChanged(this, new EventArgs());
                txtvalordesconto.Select();
            }
        }

        private void dgvproduto_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            classproduto cproduto = new classproduto();

            int resp = cproduto.retornaconsulta(Convert.ToInt32(dgvproduto.SelectedRows[0].Cells[0].Value));

            if(resp == 1)
            {
                txtproduto.Text = cproduto.nome_produto;
                txtestoque.Text = cproduto.qntd.ToString();
                txtvalor.Text = cproduto.valor_produto.ToString("n2");
                txtqntd.Text = "01";
                txtqntd_TextChanged(this, new EventArgs());
                txtqntd.Select();
            }
        }

        private void btdeleteproduto_Click(object sender, EventArgs e)
        {
            if(dgvvenda.Rows.Count > 0)
            {
                if(MessageBox.Show("Tem certeza que deseja remover o produto selecionado?", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    decimal valor = Convert.ToDecimal(dgvvenda.SelectedRows[0].Cells[3].Value);
                    vendatotal = vendatotal - valor;
                    txttotalvenda.Text = vendatotal.ToString();
                    txtvalortotal.Text = vendatotal.ToString();

                    listavp.RemoveAt(dgvvenda.CurrentRow.Index);
                    updategrid();

                    txtqntdprodutos.Text = listavp.Count.ToString();
                    txtvalordesconto_TextChanged(this, new EventArgs());
                }
            }
            else
            {
                MessageBox.Show("Não existe produtos para serem removidos", "Atenção", MessageBoxButtons.OK);
            }
        }

        private void txtpesquisaproduto_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !(char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Space);
        }

        private void cbformapagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbformapagamento.SelectedIndex == 2)
            {
                txtvalorrecebido.Enabled = true;
                btroco.Enabled = true;
            }
            else
            {
                txtvalorrecebido.Enabled = false;
                btroco.Enabled = false;
            }
        }

        private void txtvalorrecebido_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttotalvenda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(string.IsNullOrEmpty(txtvalortotal.Text))
            {
                MessageBox.Show("Não há nenhum valor para calcular o troco", "Atenção", MessageBoxButtons.OK);
            }
        }

        private void txtvalorrecebido_Leave(object sender, EventArgs e)
        {

        }

        private void btroco_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtvalortotal.Text))
            {
                MessageBox.Show("Não há nenhum valor para calcular o troco", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                if (txtvalorrecebido.Text == "")
                {
                    txtvalorrecebido.Text = "0";
                }
                else
                {
                    decimal valortotal = Convert.ToDecimal(txtvalortotal.Text);
                    decimal recebido = Convert.ToDecimal(txtvalorrecebido.Text);
                    decimal devolvido = recebido - valortotal;

                    if (valortotal > recebido)
                    {
                        MessageBox.Show("O Cliente não deu o valor suficiente para pagar a compra", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        txtvalortroco.Text = devolvido.ToString();
                    }
                }
            }
        }

        private void txtqntd_MouseClick(object sender, MouseEventArgs e)
        {
            txtqntd.SelectAll();
        }
    }
}
