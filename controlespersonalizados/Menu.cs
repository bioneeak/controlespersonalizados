using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace controlespersonalizados
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void cadmarca_Click(object sender, EventArgs e)
        {
            if(Application.OpenForms.OfType<cadmarca>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Cadastro já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                cadmarca cmarca = new cadmarca();
                cmarca.MdiParent = this;
                cmarca.Show();
            }

        }

        private void cadmodelo_Click(object sender, EventArgs e)
        {
            if(Application.OpenForms.OfType<cadmodelo>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Cadastro já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                cadmodelo cmodelo = new cadmodelo();
                cmodelo.MdiParent = this;
                cmodelo.Show();
            }
        }

        private void cadproduto_Click(object sender, EventArgs e)
        {
            if(Application.OpenForms.OfType<cadproduto>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Cadastro já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                cadproduto cproduto = new cadproduto();
                cproduto.MdiParent = this;
                cproduto.Show();
            }
        }

        private void menu_Load(object sender, EventArgs e)
        {
            lbtitulo.Text = "DATA DE HOJE: " + DateTime.Now.ToShortDateString();
        }

        private void cadsetor_Click(object sender, EventArgs e)
        {
            if(Application.OpenForms.OfType<cadsetor>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Cadastro já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                cadsetor csetor = new cadsetor();
                csetor.MdiParent = this;
                csetor.Show();
            }
        }

        private void cadfunc_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<cadfunc>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Cadastro já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                cadfunc cfunc = new cadfunc();
                cfunc.MdiParent = this;
                cfunc.Show();
            }
        }

        private void cadcliente_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<cadcliente>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Cadastro já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                cadcliente ccliente = new cadcliente();
                ccliente.MdiParent = this;
                ccliente.Show();
            }
        }

        private void consetor_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<consetor>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Consulta já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                consetor csetor = new consetor();
                csetor.MdiParent = this;
                csetor.Show();
            }
        }

        private void confunc_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<confunc>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Consulta já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                confunc cfunc = new confunc();
                cfunc.MdiParent = this;
                cfunc.Show();
            }
        }

        private void concliente_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<concliente>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Consulta já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                concliente ccliente = new concliente();
                ccliente.MdiParent = this;
                ccliente.Show();
            }
        }

        private void conmodelo_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<conmodelo>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Consulta já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                conmodelo cmodelo = new conmodelo();
                cmodelo.MdiParent = this;
                cmodelo.Show();
            }
        }

        private void conmarca_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<conmarca>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Consulta já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                conmarca cmarca = new conmarca();
                cmarca.MdiParent = this;
                cmarca.Show();
            }
        }

        private void conproduto_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<conproduto>().Count() > 0)
            {
                MessageBox.Show("O Formulário de Consulta já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                conproduto cproduto = new conproduto();
                cproduto.MdiParent = this;
                cproduto.Show();
            }
        }

        private void setorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frepsetor>().Count() > 0)
            {
                MessageBox.Show("O Relatório já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                frepsetor rsetor = new frepsetor();
                rsetor.MdiParent = this;
                rsetor.Show();
            }
        }


        private void funcionárioToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frepfunc>().Count() > 0)
            {
                MessageBox.Show("O Relatório já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                frepfunc rfunc = new frepfunc();
                rfunc.MdiParent = this;
                rfunc.Show();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Tem Certeza que deseja sair?","Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem Certeza que deseja sair?", "Atenção", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void label2_MouseHover(object sender, EventArgs e)
        {
            label2.ForeColor = Color.DodgerBlue;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.ForeColor = Color.Black;
        }

        private void menufunc_MouseHover(object sender, EventArgs e)
        {
            menufunc.ForeColor = Color.DodgerBlue;
        }

        private void menufunc_MouseLeave(object sender, EventArgs e)
        {
            menufunc.ForeColor = Color.Black;
        }

        private void submenufunc_MouseHover(object sender, EventArgs e)
        {
            submenufunc.ForeColor = Color.DodgerBlue;
        }

        private void submenufunc_MouseLeave(object sender, EventArgs e)
        {
            submenufunc.ForeColor = Color.Black;
        }

        private void cadfunc_MouseHover(object sender, EventArgs e)
        {
            cadfunc.ForeColor = Color.DodgerBlue;
        }

        private void cadfunc_MouseLeave(object sender, EventArgs e)
        {
            cadfunc.ForeColor = Color.Black;
        }

        private void confunc_MouseHover(object sender, EventArgs e)
        {
            confunc.ForeColor = Color.DodgerBlue;
        }

        private void confunc_MouseLeave(object sender, EventArgs e)
        {
            confunc.ForeColor = Color.Black;
        }

        private void submenusetor_MouseHover(object sender, EventArgs e)
        {
            submenusetor.ForeColor = Color.DodgerBlue;
        }

        private void submenusetor_MouseLeave(object sender, EventArgs e)
        {
            submenusetor.ForeColor = Color.Black;
        }

        private void cadsetor_MouseHover(object sender, EventArgs e)
        {
            cadsetor.ForeColor = Color.DodgerBlue;
        }

        private void cadsetor_MouseLeave(object sender, EventArgs e)
        {
            cadsetor.ForeColor = Color.Black;
        }

        private void consetor_MouseHover(object sender, EventArgs e)
        {
            consetor.ForeColor = Color.DodgerBlue;
        }

        private void consetor_MouseLeave(object sender, EventArgs e)
        {
            consetor.ForeColor = Color.Black;
        }

        private void menuproduto_MouseHover(object sender, EventArgs e)
        {
            menuproduto.ForeColor = Color.DodgerBlue;
        }

        private void menuproduto_MouseLeave(object sender, EventArgs e)
        {
            menuproduto.ForeColor = Color.Black;
        }

        private void submenuproduto_MouseHover(object sender, EventArgs e)
        {
            submenuproduto.ForeColor = Color.DodgerBlue;
        }

        private void submenuproduto_MouseLeave(object sender, EventArgs e)
        {
            submenuproduto.ForeColor = Color.Black;
        }

        private void cadproduto_MouseHover(object sender, EventArgs e)
        {
            cadproduto.ForeColor = Color.DodgerBlue;
        }

        private void cadproduto_MouseLeave(object sender, EventArgs e)
        {
            cadproduto.ForeColor = Color.Black;
        }

        private void conproduto_MouseHover(object sender, EventArgs e)
        {
            conproduto.ForeColor = Color.DodgerBlue;
        }

        private void conproduto_MouseLeave(object sender, EventArgs e)
        {
            conproduto.ForeColor = Color.Black;
        }

        private void submenumodelo_MouseHover(object sender, EventArgs e)
        {
            submenumodelo.ForeColor = Color.DodgerBlue;
        }

        private void submenumodelo_MouseLeave(object sender, EventArgs e)
        {
            submenumodelo.ForeColor = Color.Black;
        }

        private void submenumarca_MouseHover(object sender, EventArgs e)
        {
            submenumarca.ForeColor = Color.DodgerBlue;
        }

        private void submenumarca_MouseLeave(object sender, EventArgs e)
        {
            submenumarca.ForeColor = Color.Black;
        }

        private void cadmarca_MouseHover(object sender, EventArgs e)
        {
            cadmarca.ForeColor = Color.DodgerBlue;
        }

        private void cadmarca_MouseLeave(object sender, EventArgs e)
        {
            cadmarca.ForeColor = Color.Black;
        }

        private void conmarca_MouseHover(object sender, EventArgs e)
        {
            conmarca.ForeColor = Color.DodgerBlue;
        }

        private void conmarca_MouseLeave(object sender, EventArgs e)
        {
            conmarca.ForeColor = Color.Black;
        }

        private void cadmodelo_MouseHover(object sender, EventArgs e)
        {
            cadmodelo.ForeColor = Color.DodgerBlue;
        }

        private void cadmodelo_MouseLeave(object sender, EventArgs e)
        {
            cadmodelo.ForeColor = Color.Black;
        }

        private void conmodelo_MouseHover(object sender, EventArgs e)
        {
            conmodelo.ForeColor = Color.DodgerBlue;
        }

        private void conmodelo_MouseLeave(object sender, EventArgs e)
        {
            conmodelo.ForeColor = Color.Black;
        }

        private void menucliente_MouseHover(object sender, EventArgs e)
        {
            menucliente.ForeColor = Color.DodgerBlue;
        }

        private void menucliente_MouseLeave(object sender, EventArgs e)
        {
            menucliente.ForeColor = Color.Black;
        }

        private void cadcliente_MouseHover(object sender, EventArgs e)
        {
            cadcliente.ForeColor = Color.DodgerBlue;
        }

        private void cadcliente_MouseLeave(object sender, EventArgs e)
        {
            cadcliente.ForeColor = Color.Black;
        }

        private void concliente_MouseHover(object sender, EventArgs e)
        {
            concliente.ForeColor = Color.DodgerBlue;
        }

        private void concliente_MouseLeave(object sender, EventArgs e)
        {
            concliente.ForeColor = Color.Black;
        }

        private void menureport_MouseHover(object sender, EventArgs e)
        {
            menureport.ForeColor = Color.DodgerBlue;
        }

        private void menureport_MouseLeave(object sender, EventArgs e)
        {
            menureport.ForeColor = Color.Black;
        }

        private void submenureportfunc_MouseHover(object sender, EventArgs e)
        {
            submenureportfunc.ForeColor = Color.DodgerBlue;
        }

        private void submenureportfunc_MouseLeave(object sender, EventArgs e)
        {
            submenureportfunc.ForeColor = Color.Black;
        }

        private void reportsetor_MouseHover(object sender, EventArgs e)
        {
            reportsetor.ForeColor = Color.DodgerBlue;
        }

        private void reportsetor_MouseLeave(object sender, EventArgs e)
        {
            reportsetor.ForeColor = Color.Black;
        }

        private void reportfunc_MouseHover(object sender, EventArgs e)
        {
            reportfunc.ForeColor = Color.DodgerBlue;
        }

        private void reportfunc_MouseLeave(object sender, EventArgs e)
        {
            reportfunc.ForeColor = Color.Black;
        }

        private void cLIENTEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frepcliente>().Count() > 0)
            {
                MessageBox.Show("O Relatório já está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                frepcliente rcliente = new frepcliente();
                rcliente.MdiParent = this;
                rcliente.Show();
            }
        }

        private void submenureportcliente_MouseHover(object sender, EventArgs e)
        {
            submenureportcliente.ForeColor = Color.DodgerBlue;
        }

        private void submenureportcliente_MouseLeave(object sender, EventArgs e)
        {
            submenureportcliente.ForeColor = Color.Black;
        }

        private void menuvenda_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<fvenda>().Count() > 0)
            {
                MessageBox.Show("A Venda está aberta!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                fvenda fvenda = new fvenda();
                fvenda.MdiParent = this;
                fvenda.Show();
            }
        }

        private void submenureportvenda_MouseHover(object sender, EventArgs e)
        {
            submenureportvenda.ForeColor = Color.DodgerBlue;
        }

        private void submenureportvenda_MouseLeave(object sender, EventArgs e)
        {
            submenureportvenda.ForeColor = Color.Black;
        }

        private void repvenda_Click(object sender, EventArgs e)
        {

        }

        private void submenureportvenda_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frepvendadetalhada>().Count() > 0)
            {
                MessageBox.Show("O Relatório está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                frepvendadetalhada rvenda = new frepvendadetalhada();
                rvenda.MdiParent = this;
                rvenda.Show();
            }
        }

        private void pRODUTOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frepproduto>().Count() > 0)
            {
                MessageBox.Show("O Relatório está aberto!", "Atenção", MessageBoxButtons.OK);
            }
            else
            {
                frepproduto rproduto = new frepproduto();
                rproduto.MdiParent = this;
                rproduto.Show();
            }
        }
    }
}
