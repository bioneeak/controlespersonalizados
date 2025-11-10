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
    public partial class frepfunc : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd,
                         int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public frepfunc()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void frepfunc_Load(object sender, EventArgs e)
        {
            cbrep.Items.Add("Data de Admissão");
            cbrep.Items.Add("Idade");
            cbrep.Items.Add("Cidade");
            cbrep.Items.Add("Setor");
            cbrep.Items.Add("Status");
            cbrep.Items.Add("Sexo");

            cbrep.SelectedItem = "Status";

            classfunc cfunc = new classfunc();

            cbcidade.DataSource = cfunc.buscarcidade();
            cbcidade.DisplayMember = "cidade";
            cbcidade.ValueMember = "cidade";
            cbcidade.SelectedIndex = 0;

            classsetor csetor = new classsetor();
            cbsetor.DataSource = csetor.buscarsetor();
            cbsetor.DisplayMember = "nome_setor";
            cbsetor.ValueMember = "cod_setor";


            this.rvfunc.RefreshReport();
        }

        private void btrep_Click(object sender, EventArgs e)
        {
            classfunc cfunc = new classfunc();
            string report = cbrep.SelectedItem.ToString();

            switch(report)
            {
                case "Data de Admissão":
                    DateTime admissao1 = Convert.ToDateTime(dtpadmissao1.Text);
                    DateTime admissao2 = Convert.ToDateTime(dtpadmissao2.Text);

                    if(admissao1 >= admissao2)
                    {
                        MessageBox.Show("Corrija a ordem dos campos para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                    }
                    else
                    {
                        classfuncBindingSource.DataSource = cfunc.reportadmissao(admissao1, admissao2);
                        this.rvfunc.RefreshReport();
                    }

                    break;
                case "Idade":
                   if(txtidade1.Text == "" || txtidade2.Text == "")
                   {
                        MessageBox.Show("Preencha os campos de idade para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        txtidade1.Focus();
                   }
                   else
                    {
                        int idade1 = Convert.ToInt32(txtidade1.Text);
                        int idade2 = Convert.ToInt32(txtidade2.Text);

                        if(idade1 >= idade2)
                        {
                            MessageBox.Show("Corrija os campos de idade para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        }
                        else
                        {
                        classfuncBindingSource.DataSource = cfunc.reportidade(idade1, idade2);
                        this.rvfunc.RefreshReport();
                        }
                    }
                    break;
                case "Cidade":
                    if(cbcidade.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selecione uma cidade para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        cbcidade.Focus();
                    }
                    else
                    {
                        classfuncBindingSource.DataSource = cfunc.reportcidade(cbcidade.SelectedValue.ToString());
                        this.rvfunc.RefreshReport();
                    }
                    break;
                case "Setor":
                    if(cbsetor.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selecione um setor para que seja possível gerar o relatório", "Atenção", MessageBoxButtons.OK);
                        cbsetor.Focus();
                    }
                    else
                    {
                        classfuncBindingSource.DataSource = cfunc.reportsetor(Convert.ToInt32(cbsetor.SelectedValue));
                        this.rvfunc.RefreshReport();
                    }
                    break;
                case "Status":
                    if (rbativo.Checked)
                    {
                        classfuncBindingSource.DataSource = cfunc.reportstatus(1);
                        this.rvfunc.RefreshReport();
                    }
                    else
                    {
                        classfuncBindingSource.DataSource = cfunc.reportstatus(0);
                        this.rvfunc.RefreshReport();
                    }
                    break;
                case "Sexo":
                    if(rbmasc.Checked)
                    {
                        classfuncBindingSource.DataSource = cfunc.reportsexo("M");
                        this.rvfunc.RefreshReport();
                    }
                    else
                    {
                        classfuncBindingSource.DataSource = cfunc.reportsexo("F");
                        this.rvfunc.RefreshReport();
                    }
                    break;
            }
        }

        private void cbrep_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbrep.Text)
            {
                case "Data de Admissão":
                    gbadmissao.Enabled = true;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    cbsetor.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Idade":
                    gbadmissao.Enabled = false;
                    gbidade.Enabled = true;
                    cbcidade.Enabled = false;
                    cbsetor.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Cidade":
                    gbadmissao.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = true;
                    cbsetor.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Setor":
                    gbadmissao.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    cbsetor.Enabled = true;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = false;
                    break;
                case "Status":
                    gbadmissao.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    cbsetor.Enabled = false;
                    gbstatus.Enabled = true;
                    gbsexo.Enabled = false;
                    break;
                case "Sexo":
                    gbadmissao.Enabled = false;
                    gbidade.Enabled = false;
                    cbcidade.Enabled = false;
                    cbsetor.Enabled = false;
                    gbstatus.Enabled = false;
                    gbsexo.Enabled = true;
                    break;
            }
        }

        private void cbcidade_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frepfunc_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
