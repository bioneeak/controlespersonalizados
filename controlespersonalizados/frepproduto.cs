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
    public partial class frepproduto : Form
    {
        public frepproduto()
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

        private void frepproduto_Load(object sender, EventArgs e)
        {
            cbrep.Items.Add("Data de Cadastro");
            cbrep.Items.Add("Quantidade");
            cbrep.Items.Add("Marca");
            cbrep.Items.Add("Modelo");
            cbrep.Items.Add("Status");
            cbrep.Items.Add("Personalizado");

            cbrep.SelectedItem = "Status";

            classmarca cmarca = new classmarca();
            cbmarca.DataSource = cmarca.buscarmarca();
            cbmarca.DisplayMember = "nome_marca";
            cbmarca.ValueMember = "cod_marca";

            cbmarca.SelectedIndex = 1;

            classmodelo cmodelo = new classmodelo();
            cbmodelo.DataSource = cmodelo.buscarmodelo();
            cbmodelo.DisplayMember = "nome_modelo";
            cbmodelo.ValueMember = "cod_modelo";

            cbmodelo.SelectedIndex = 1;
        }

        private void cbrep_SelectedIndexChanged(object sender, EventArgs e)
        {
            string pesquisa = cbrep.SelectedItem.ToString();

            switch (pesquisa)
            {
                case "Data de Cadastro":
                    gbcad.Enabled = true;
                    gbqntd.Enabled = false;
                    cbmarca.Enabled = false;
                    cbmodelo.Enabled = false;
                    gbstatus.Enabled = false;
                    gbpersonalizado.Enabled = false;
                    break;
                case "Quantidade":
                    gbcad.Enabled = false;
                    gbqntd.Enabled = true;
                    cbmarca.Enabled = false;
                    cbmodelo.Enabled = false;
                    gbstatus.Enabled = false;
                    gbpersonalizado.Enabled = false;
                    break;
                case "Marca":
                    gbcad.Enabled = false;
                    gbqntd.Enabled = false;
                    cbmarca.Enabled = true;
                    cbmodelo.Enabled = false;
                    gbstatus.Enabled = false;
                    gbpersonalizado.Enabled = false;
                    break;
                case "Modelo":
                    gbcad.Enabled = false;
                    gbqntd.Enabled = false;
                    cbmarca.Enabled = false;
                    cbmodelo.Enabled = true;
                    gbstatus.Enabled = false;
                    gbpersonalizado.Enabled = false;
                    break;
                case "Status":
                    gbcad.Enabled = false;
                    gbqntd.Enabled = false;
                    cbmarca.Enabled = false;
                    cbmodelo.Enabled = false;
                    gbstatus.Enabled = true;
                    gbpersonalizado.Enabled = false;
                    break;
                case "Personalizado":
                    gbcad.Enabled = false;
                    gbqntd.Enabled = false;
                    cbmarca.Enabled = false;
                    cbmodelo.Enabled = false;
                    gbstatus.Enabled = false;
                    gbpersonalizado.Enabled = true;
                    break;
            }
        }

        private void btrep_Click(object sender, EventArgs e)
        {
            string pesquisa = cbrep.SelectedItem.ToString();
            classproduto cproduto = new classproduto();

            switch (pesquisa)
            {
                case "Data de Cadastro":

                    DateTime cad1 = Convert.ToDateTime(dtpcad1.Text);
                    DateTime cad2 = Convert.ToDateTime(dtpcad2.Text);

                    if (cad1 >= cad2)
                    {
                        MessageBox.Show("Corrija a ordem dos campos para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        dtpcad1.Focus();
                    }
                    else
                    {
                        classprodutoBindingSource.DataSource = cproduto.reportcad(cad1, cad2);
                        this.rvproduto.RefreshReport();
                    }

                    break;
                case "Quantidade":

                    if(string.IsNullOrWhiteSpace(txtqntd1.Text) || string.IsNullOrWhiteSpace(txtqntd2.Text))
                    {
                        MessageBox.Show("Um dos campos estão vazios, preencha-o para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        int qntd1 = Convert.ToInt32(txtqntd1.Text);
                        int qntd2 = Convert.ToInt32(txtqntd2.Text);

                        if(qntd1 > qntd2)
                        {
                            MessageBox.Show("Corrija a ordem dos campos para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                            txtqntd1.Focus();
                        }
                        else
                        {
                            classprodutoBindingSource.DataSource = cproduto.reportqntd(qntd1, qntd2);
                            this.rvproduto.RefreshReport();
                        }
                    }

                    break;
                case "Marca":

                    int marca = Convert.ToInt32(cbmarca.SelectedValue);

                    classprodutoBindingSource.DataSource = cproduto.reportmarca(marca);
                    this.rvproduto.RefreshReport();

                    break;
                case "Modelo":

                    int modelo = Convert.ToInt32(cbmodelo.SelectedValue);

                    classprodutoBindingSource.DataSource = cproduto.reportmodelo(modelo);
                    this.rvproduto.RefreshReport();

                    break;
                case "Status":

                    if(rbativo.Checked)
                    {
                        classprodutoBindingSource.DataSource = cproduto.reportstatus(1);
                        this.rvproduto.RefreshReport();
                    }
                    else
                    {
                        classprodutoBindingSource.DataSource = cproduto.reportstatus(0);
                        this.rvproduto.RefreshReport();
                    }

                    break;
                case "Personalizado":

                    if(rbsim.Checked)
                    {
                        classprodutoBindingSource.DataSource = cproduto.reportpersonalizado(1);
                        this.rvproduto.RefreshReport();
                    }
                    else
                    {
                        classprodutoBindingSource.DataSource = cproduto.reportpersonalizado(0);
                        this.rvproduto.RefreshReport();
                    }

                    break;


            }
        }

        private void txtqntd1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtqntd2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void frepproduto_MouseDown(object sender, MouseEventArgs e)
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
