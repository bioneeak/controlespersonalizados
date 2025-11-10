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
    public partial class frepcliente : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public frepcliente()
        {
            InitializeComponent();
        }

        private void frepcliente_Load(object sender, EventArgs e)
        {
            cbreport.Items.Add("Data de Cadastro");
            cbreport.Items.Add("Idade");
            cbreport.Items.Add("Cidade");
            cbreport.Items.Add("Nome");
            cbreport.Items.Add("Status");
            cbreport.Items.Add("Sexo");

            cbreport.SelectedItem = "Status";

            classcliente ccliente = new classcliente();
            cbcidade.DataSource = ccliente.concidade();
            cbcidade.DisplayMember = "cidade";
            cbcidade.ValueMember = "cidade";
            this.rvcliente.RefreshReport();
        }

        private void cbrep_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cbreport.Text)
            {
                case "Data de Cadastro":
                    gbvenda.Enabled = true;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    txtnome.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Idade":
                    gbvenda.Enabled = false;
                    gbidade.Enabled = true;
                    cbcidade.Enabled = false;
                    txtnome.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Cidade":
                    gbvenda.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = true;
                    txtnome.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Nome":
                    gbvenda.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    txtnome.Enabled = true;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Status":
                    gbvenda.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    txtnome.Enabled = false;
                    gbstatus.Enabled = true;
                    gbsexo.Enabled = false;
                    break;
                case "Sexo":
                    gbvenda.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    txtnome.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = true;
                    break;
            }
        }

        private void btrep_Click(object sender, EventArgs e)
        {
            classcliente ccliente = new classcliente();
            string report = cbreport.SelectedItem.ToString();

            switch (report)
            {
                case "Data de Cadastro":
                    {
                        DateTime cad1 = Convert.ToDateTime(dtpcad1.Text);
                        DateTime cad2 = Convert.ToDateTime(dtpcad2.Text);

                        classclienteBindingSource.DataSource = ccliente.reportcadastro(cad1, cad2);
                        this.rvcliente.RefreshReport();
                    }
                    break;
                case "Idade":
                    if (txtidade1.Text == "" || txtidade2.Text == "")
                    {
                        MessageBox.Show("Preencha os campos de idade para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        txtidade1.Focus();
                    }
                    else
                    {
                        int idade1 = Convert.ToInt32(txtidade1.Text);
                        int idade2 = Convert.ToInt32(txtidade2.Text);

                        if (idade1 >= idade2)
                        {
                            MessageBox.Show("Corrija os campos de idade para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        }
                        else
                        {
                            classclienteBindingSource.DataSource = ccliente.reportidade(idade1, idade2);
                            this.rvcliente.RefreshReport();
                        }
                    }
                    break;
                case "Cidade":
                    if (cbcidade.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selecione uma cidade para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        cbcidade.Focus();
                    }
                    else
                    {
                        string cidade = Convert.ToString(cbcidade.SelectedValue);

                        classclienteBindingSource.DataSource = ccliente.reportcidade(cidade);
                        this.rvcliente.RefreshReport();
                    }
                    break;
                case "Nome":
                    {
                        if (txtnome.Text == "")
                        {
                            MessageBox.Show("Digite um nome válido para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                            txtnome.Focus();
                        }
                        else
                        {
                            string nome = txtnome.Text;

                            classclienteBindingSource.DataSource = ccliente.reportnome(nome);
                            this.rvcliente.RefreshReport();
                        }
                    }
                    break;
                case "Status":
                    if (rbativo.Checked)
                    {
                        classclienteBindingSource.DataSource = ccliente.reportstatus(1);
                        this.rvcliente.RefreshReport();
                    }
                    else
                    {
                        classclienteBindingSource.DataSource = ccliente.reportstatus(0);
                        this.rvcliente.RefreshReport();
                    }
                    break;
                case "Sexo":
                    if (rbmasc.Checked)
                    {
                        classclienteBindingSource.DataSource = ccliente.reportsexo("M");
                        this.rvcliente.RefreshReport();
                    }
                    else
                    {
                        classclienteBindingSource.DataSource = ccliente.reportsexo("F");
                        this.rvcliente.RefreshReport();
                    }
                    break;
            }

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

        private void btrep_MouseHover(object sender, EventArgs e)
        {
            btrep.ForeColor = Color.White;
            btrep.BackColor = Color.DodgerBlue;
        }

        private void btrep_MouseLeave(object sender, EventArgs e)
        {
            btrep.ForeColor = Color.DodgerBlue;
            btrep.BackColor = Color.White;
        }

        private void frepcliente_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void cbcidade_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}
