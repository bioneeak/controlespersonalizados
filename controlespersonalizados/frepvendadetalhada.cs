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
    public partial class frepvendadetalhada : Form
    {
        public frepvendadetalhada()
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

        private void frepvenda_Load(object sender, EventArgs e)
        {
            cbreport.Items.Add("Data de Venda");
            cbreport.Items.Add("Funcionário");
            cbreport.Items.Add("Cliente");
            cbreport.Items.Add("Pagamento");
            cbreport.Items.Add("Valor de Venda");
            cbreport.SelectedItem = "Data de Venda";

            cbpagamento.Items.Add("Cartão de Crédito");
            cbpagamento.Items.Add("Cartão de Débito");
            cbpagamento.Items.Add("Dinheiro");
            cbpagamento.Items.Add("Pix");
            cbpagamento.SelectedIndex = 1;

            classfunc cfunc = new classfunc();
            cbfunc.DataSource = cfunc.vendafunc();
            cbfunc.DisplayMember = "nome_func";
            cbfunc.ValueMember = "nome_func";
            cbfunc.SelectedIndex = -1;

            this.rvvendad.RefreshReport();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbreport_SelectedIndexChanged(object sender, EventArgs e)
        {
            string pesquisa = cbreport.SelectedItem.ToString();

            switch(pesquisa)
            {
                case "Data de Venda":
                    gbvenda.Enabled = true;
                    cbfunc.Enabled = false;
                    txtcliente.Enabled = false;
                    cbpagamento.Enabled = false;
                    gbvalor.Enabled = false;
                    break;
                case "Funcionário":
                    gbvenda.Enabled = false;
                    cbfunc.Enabled = true;
                    txtcliente.Enabled = false;
                    cbpagamento.Enabled = false;
                    gbvalor.Enabled = false;
                    break;
                case "Cliente":
                    gbvenda.Enabled = false;
                    cbfunc.Enabled = false;
                    txtcliente.Enabled = true;
                    cbpagamento.Enabled = false;
                    gbvalor.Enabled = false;
                    break;
                case "Pagamento":
                    gbvenda.Enabled = false;
                    cbfunc.Enabled = false;
                    txtcliente.Enabled = false;
                    cbpagamento.Enabled = true;
                    gbvalor.Enabled = false;
                    break;
                case "Valor de Venda":
                    gbvenda.Enabled = false;
                    cbfunc.Enabled = false;
                    txtcliente.Enabled = false;
                    cbpagamento.Enabled = false;
                    gbvalor.Enabled = true;
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pesquisa = cbreport.SelectedItem.ToString();
            classreportvenda crv = new classreportvenda();

            switch (pesquisa)
            {
                case "Data de Venda":

                    DateTime dvenda1 = Convert.ToDateTime(dtpvenda1.Text);
                    DateTime dvenda2 = Convert.ToDateTime(dtpvenda2.Text);

                    if (dvenda1 >= dvenda2)
                    {
                        MessageBox.Show("Corrija a ordem dos campos para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        dtpvenda1.Focus();
                    }
                    else
                    {
                        classreportvendaBindingSource.DataSource = crv.reportdatavenda(dvenda1, dvenda2);
                        rvvendad.RefreshReport();
                    }

                    break;
                case "Funcionário":

                    string func = cbfunc.SelectedValue.ToString();

                    classreportvendaBindingSource.DataSource = crv.reportfunc(func);
                    rvvendad.RefreshReport();

                    break;
                case "Cliente":

                    if (string.IsNullOrWhiteSpace(txtcliente.Text))
                    {
                        MessageBox.Show("Preencha um nome para que seja possível gerar um relatório", "Atenção", MessageBoxButtons.OK);
                        txtcliente.Focus();
                    }
                    else
                    {
                        string cliente = txtcliente.Text;
                        classreportvendaBindingSource.DataSource = crv.reportcliente(cliente);
                        rvvendad.RefreshReport();
                    }

                    break;
                case "Pagamento":

                    string pagamento = cbpagamento.SelectedItem.ToString();

                    classreportvendaBindingSource.DataSource = crv.reportpagamento(pagamento);

                    break;
                case "Valor de Venda":

                    if (string.IsNullOrWhiteSpace(txtvalormin.Text) || string.IsNullOrWhiteSpace(txtvalormax.Text))
                    {
                        MessageBox.Show("É necessário ambos os campos preenchidos para que o relatório possa carregar", "Atenção", MessageBoxButtons.OK);
                        txtvalormin.Focus();
                    }
                    else
                    {
                        int venda1 = Convert.ToInt32(txtvalormin.Text);
                        int venda2 = Convert.ToInt32(txtvalormax.Text);

                        if (venda1 > venda2)
                        {
                            MessageBox.Show("Corrija a ordem dos campos para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                            txtvalormin.Focus();
                        }
                        else
                        {
                            classreportvendaBindingSource.DataSource = crv.reportvalores(venda1, venda2);
                            rvvendad.RefreshReport();
                        }
                    }

                    break;
            }

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frepvendadetalhada_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
