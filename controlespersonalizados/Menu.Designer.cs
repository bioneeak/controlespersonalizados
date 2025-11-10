
namespace controlespersonalizados
{
    partial class menu
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(menu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menufunc = new System.Windows.Forms.ToolStripMenuItem();
            this.submenusetor = new System.Windows.Forms.ToolStripMenuItem();
            this.cadsetor = new System.Windows.Forms.ToolStripMenuItem();
            this.consetor = new System.Windows.Forms.ToolStripMenuItem();
            this.submenufunc = new System.Windows.Forms.ToolStripMenuItem();
            this.cadfunc = new System.Windows.Forms.ToolStripMenuItem();
            this.confunc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuproduto = new System.Windows.Forms.ToolStripMenuItem();
            this.submenumodelo = new System.Windows.Forms.ToolStripMenuItem();
            this.cadmodelo = new System.Windows.Forms.ToolStripMenuItem();
            this.conmodelo = new System.Windows.Forms.ToolStripMenuItem();
            this.submenumarca = new System.Windows.Forms.ToolStripMenuItem();
            this.cadmarca = new System.Windows.Forms.ToolStripMenuItem();
            this.conmarca = new System.Windows.Forms.ToolStripMenuItem();
            this.submenuproduto = new System.Windows.Forms.ToolStripMenuItem();
            this.cadproduto = new System.Windows.Forms.ToolStripMenuItem();
            this.conproduto = new System.Windows.Forms.ToolStripMenuItem();
            this.menucliente = new System.Windows.Forms.ToolStripMenuItem();
            this.cadcliente = new System.Windows.Forms.ToolStripMenuItem();
            this.concliente = new System.Windows.Forms.ToolStripMenuItem();
            this.menuvenda = new System.Windows.Forms.ToolStripMenuItem();
            this.menureport = new System.Windows.Forms.ToolStripMenuItem();
            this.submenureportfunc = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsetor = new System.Windows.Forms.ToolStripMenuItem();
            this.reportfunc = new System.Windows.Forms.ToolStripMenuItem();
            this.submenureportcliente = new System.Windows.Forms.ToolStripMenuItem();
            this.submenureportvenda = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbtitulo = new System.Windows.Forms.Label();
            this.submenureportproduto = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menufunc,
            this.menuproduto,
            this.menucliente,
            this.menuvenda,
            this.menureport});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 5, 0, 5);
            this.menuStrip1.Size = new System.Drawing.Size(984, 37);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // menufunc
            // 
            this.menufunc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.submenusetor,
            this.submenufunc});
            this.menufunc.Font = new System.Drawing.Font("Kanit", 10F);
            this.menufunc.Name = "menufunc";
            this.menufunc.Size = new System.Drawing.Size(109, 27);
            this.menufunc.Text = "FUNCIONÁRIO";
            this.menufunc.MouseLeave += new System.EventHandler(this.menufunc_MouseLeave);
            this.menufunc.MouseHover += new System.EventHandler(this.menufunc_MouseHover);
            // 
            // submenusetor
            // 
            this.submenusetor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadsetor,
            this.consetor});
            this.submenusetor.Name = "submenusetor";
            this.submenusetor.Size = new System.Drawing.Size(167, 28);
            this.submenusetor.Text = "SETOR";
            this.submenusetor.MouseLeave += new System.EventHandler(this.submenusetor_MouseLeave);
            this.submenusetor.MouseHover += new System.EventHandler(this.submenusetor_MouseHover);
            // 
            // cadsetor
            // 
            this.cadsetor.Name = "cadsetor";
            this.cadsetor.Size = new System.Drawing.Size(202, 28);
            this.cadsetor.Text = "CADASTRAR SETOR";
            this.cadsetor.Click += new System.EventHandler(this.cadsetor_Click);
            this.cadsetor.MouseLeave += new System.EventHandler(this.cadsetor_MouseLeave);
            this.cadsetor.MouseHover += new System.EventHandler(this.cadsetor_MouseHover);
            // 
            // consetor
            // 
            this.consetor.Name = "consetor";
            this.consetor.Size = new System.Drawing.Size(202, 28);
            this.consetor.Text = "CONSULTAR SETOR";
            this.consetor.Click += new System.EventHandler(this.consetor_Click);
            this.consetor.MouseLeave += new System.EventHandler(this.consetor_MouseLeave);
            this.consetor.MouseHover += new System.EventHandler(this.consetor_MouseHover);
            // 
            // submenufunc
            // 
            this.submenufunc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadfunc,
            this.confunc});
            this.submenufunc.Name = "submenufunc";
            this.submenufunc.Size = new System.Drawing.Size(167, 28);
            this.submenufunc.Text = "FUNCIONÁRIO";
            this.submenufunc.MouseLeave += new System.EventHandler(this.submenufunc_MouseLeave);
            this.submenufunc.MouseHover += new System.EventHandler(this.submenufunc_MouseHover);
            // 
            // cadfunc
            // 
            this.cadfunc.Name = "cadfunc";
            this.cadfunc.Size = new System.Drawing.Size(246, 28);
            this.cadfunc.Text = "CADASTRAR FUNCIONÁRIO";
            this.cadfunc.Click += new System.EventHandler(this.cadfunc_Click);
            this.cadfunc.MouseLeave += new System.EventHandler(this.cadfunc_MouseLeave);
            this.cadfunc.MouseHover += new System.EventHandler(this.cadfunc_MouseHover);
            // 
            // confunc
            // 
            this.confunc.Name = "confunc";
            this.confunc.Size = new System.Drawing.Size(246, 28);
            this.confunc.Text = "CONSULTAR FUNCIONÁRIO";
            this.confunc.Click += new System.EventHandler(this.confunc_Click);
            this.confunc.MouseLeave += new System.EventHandler(this.confunc_MouseLeave);
            this.confunc.MouseHover += new System.EventHandler(this.confunc_MouseHover);
            // 
            // menuproduto
            // 
            this.menuproduto.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.submenumodelo,
            this.submenumarca,
            this.submenuproduto});
            this.menuproduto.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuproduto.Name = "menuproduto";
            this.menuproduto.Size = new System.Drawing.Size(85, 27);
            this.menuproduto.Text = "PRODUTO";
            this.menuproduto.MouseLeave += new System.EventHandler(this.menuproduto_MouseLeave);
            this.menuproduto.MouseHover += new System.EventHandler(this.menuproduto_MouseHover);
            // 
            // submenumodelo
            // 
            this.submenumodelo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadmodelo,
            this.conmodelo});
            this.submenumodelo.Name = "submenumodelo";
            this.submenumodelo.Size = new System.Drawing.Size(143, 28);
            this.submenumodelo.Text = "MODELO";
            this.submenumodelo.MouseLeave += new System.EventHandler(this.submenumodelo_MouseLeave);
            this.submenumodelo.MouseHover += new System.EventHandler(this.submenumodelo_MouseHover);
            // 
            // cadmodelo
            // 
            this.cadmodelo.Name = "cadmodelo";
            this.cadmodelo.Size = new System.Drawing.Size(214, 28);
            this.cadmodelo.Text = "CADASTRAR MODELO";
            this.cadmodelo.Click += new System.EventHandler(this.cadmodelo_Click);
            this.cadmodelo.MouseLeave += new System.EventHandler(this.cadmodelo_MouseLeave);
            this.cadmodelo.MouseHover += new System.EventHandler(this.cadmodelo_MouseHover);
            // 
            // conmodelo
            // 
            this.conmodelo.Name = "conmodelo";
            this.conmodelo.Size = new System.Drawing.Size(214, 28);
            this.conmodelo.Text = "CONSULTAR MODELO";
            this.conmodelo.Click += new System.EventHandler(this.conmodelo_Click);
            this.conmodelo.MouseLeave += new System.EventHandler(this.conmodelo_MouseLeave);
            this.conmodelo.MouseHover += new System.EventHandler(this.conmodelo_MouseHover);
            // 
            // submenumarca
            // 
            this.submenumarca.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadmarca,
            this.conmarca});
            this.submenumarca.Name = "submenumarca";
            this.submenumarca.Size = new System.Drawing.Size(143, 28);
            this.submenumarca.Text = "MARCA";
            this.submenumarca.MouseLeave += new System.EventHandler(this.submenumarca_MouseLeave);
            this.submenumarca.MouseHover += new System.EventHandler(this.submenumarca_MouseHover);
            // 
            // cadmarca
            // 
            this.cadmarca.Name = "cadmarca";
            this.cadmarca.Size = new System.Drawing.Size(206, 28);
            this.cadmarca.Text = "CADASTRAR MARCA";
            this.cadmarca.Click += new System.EventHandler(this.cadmarca_Click);
            this.cadmarca.MouseLeave += new System.EventHandler(this.cadmarca_MouseLeave);
            this.cadmarca.MouseHover += new System.EventHandler(this.cadmarca_MouseHover);
            // 
            // conmarca
            // 
            this.conmarca.Name = "conmarca";
            this.conmarca.Size = new System.Drawing.Size(206, 28);
            this.conmarca.Text = "CONSULTAR MARCA";
            this.conmarca.Click += new System.EventHandler(this.conmarca_Click);
            this.conmarca.MouseLeave += new System.EventHandler(this.conmarca_MouseLeave);
            this.conmarca.MouseHover += new System.EventHandler(this.conmarca_MouseHover);
            // 
            // submenuproduto
            // 
            this.submenuproduto.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadproduto,
            this.conproduto});
            this.submenuproduto.Name = "submenuproduto";
            this.submenuproduto.Size = new System.Drawing.Size(143, 28);
            this.submenuproduto.Text = "PRODUTO";
            this.submenuproduto.MouseLeave += new System.EventHandler(this.submenuproduto_MouseLeave);
            this.submenuproduto.MouseHover += new System.EventHandler(this.submenuproduto_MouseHover);
            // 
            // cadproduto
            // 
            this.cadproduto.Name = "cadproduto";
            this.cadproduto.Size = new System.Drawing.Size(222, 28);
            this.cadproduto.Text = "CADASTRAR PRODUTO";
            this.cadproduto.Click += new System.EventHandler(this.cadproduto_Click);
            this.cadproduto.MouseLeave += new System.EventHandler(this.cadproduto_MouseLeave);
            this.cadproduto.MouseHover += new System.EventHandler(this.cadproduto_MouseHover);
            // 
            // conproduto
            // 
            this.conproduto.Name = "conproduto";
            this.conproduto.Size = new System.Drawing.Size(222, 28);
            this.conproduto.Text = "CONSULTAR PRODUTO";
            this.conproduto.Click += new System.EventHandler(this.conproduto_Click);
            this.conproduto.MouseLeave += new System.EventHandler(this.conproduto_MouseLeave);
            this.conproduto.MouseHover += new System.EventHandler(this.conproduto_MouseHover);
            // 
            // menucliente
            // 
            this.menucliente.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadcliente,
            this.concliente});
            this.menucliente.Font = new System.Drawing.Font("Kanit", 10F);
            this.menucliente.Name = "menucliente";
            this.menucliente.Size = new System.Drawing.Size(73, 27);
            this.menucliente.Text = "CLIENTE";
            this.menucliente.MouseLeave += new System.EventHandler(this.menucliente_MouseLeave);
            this.menucliente.MouseHover += new System.EventHandler(this.menucliente_MouseHover);
            // 
            // cadcliente
            // 
            this.cadcliente.Name = "cadcliente";
            this.cadcliente.Size = new System.Drawing.Size(210, 28);
            this.cadcliente.Text = "CADASTRAR CLIENTE";
            this.cadcliente.Click += new System.EventHandler(this.cadcliente_Click);
            this.cadcliente.MouseLeave += new System.EventHandler(this.cadcliente_MouseLeave);
            this.cadcliente.MouseHover += new System.EventHandler(this.cadcliente_MouseHover);
            // 
            // concliente
            // 
            this.concliente.Name = "concliente";
            this.concliente.Size = new System.Drawing.Size(210, 28);
            this.concliente.Text = "CONSULTAR CLIENTE";
            this.concliente.Click += new System.EventHandler(this.concliente_Click);
            this.concliente.MouseLeave += new System.EventHandler(this.concliente_MouseLeave);
            this.concliente.MouseHover += new System.EventHandler(this.concliente_MouseHover);
            // 
            // menuvenda
            // 
            this.menuvenda.Font = new System.Drawing.Font("Kanit", 10F);
            this.menuvenda.Name = "menuvenda";
            this.menuvenda.Size = new System.Drawing.Size(67, 27);
            this.menuvenda.Text = "VENDA";
            this.menuvenda.Click += new System.EventHandler(this.menuvenda_Click);
            // 
            // menureport
            // 
            this.menureport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.submenureportproduto,
            this.submenureportfunc,
            this.submenureportcliente,
            this.submenureportvenda});
            this.menureport.Font = new System.Drawing.Font("Kanit", 10F);
            this.menureport.Name = "menureport";
            this.menureport.Size = new System.Drawing.Size(95, 27);
            this.menureport.Text = "RELATÓRIO";
            this.menureport.MouseLeave += new System.EventHandler(this.menureport_MouseLeave);
            this.menureport.MouseHover += new System.EventHandler(this.menureport_MouseHover);
            // 
            // submenureportfunc
            // 
            this.submenureportfunc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reportsetor,
            this.reportfunc});
            this.submenureportfunc.Name = "submenureportfunc";
            this.submenureportfunc.Size = new System.Drawing.Size(206, 28);
            this.submenureportfunc.Text = "FUNCIONÁRIO";
            this.submenureportfunc.MouseLeave += new System.EventHandler(this.submenureportfunc_MouseLeave);
            this.submenureportfunc.MouseHover += new System.EventHandler(this.submenureportfunc_MouseHover);
            // 
            // reportsetor
            // 
            this.reportsetor.Name = "reportsetor";
            this.reportsetor.Size = new System.Drawing.Size(167, 28);
            this.reportsetor.Text = "SETOR";
            this.reportsetor.Click += new System.EventHandler(this.setorToolStripMenuItem_Click);
            this.reportsetor.MouseLeave += new System.EventHandler(this.reportsetor_MouseLeave);
            this.reportsetor.MouseHover += new System.EventHandler(this.reportsetor_MouseHover);
            // 
            // reportfunc
            // 
            this.reportfunc.Name = "reportfunc";
            this.reportfunc.Size = new System.Drawing.Size(167, 28);
            this.reportfunc.Text = "FUNCIONÁRIO";
            this.reportfunc.Click += new System.EventHandler(this.funcionárioToolStripMenuItem1_Click);
            this.reportfunc.MouseLeave += new System.EventHandler(this.reportfunc_MouseLeave);
            this.reportfunc.MouseHover += new System.EventHandler(this.reportfunc_MouseHover);
            // 
            // submenureportcliente
            // 
            this.submenureportcliente.Name = "submenureportcliente";
            this.submenureportcliente.Size = new System.Drawing.Size(206, 28);
            this.submenureportcliente.Text = "CLIENTE";
            this.submenureportcliente.Click += new System.EventHandler(this.cLIENTEToolStripMenuItem_Click);
            this.submenureportcliente.MouseLeave += new System.EventHandler(this.submenureportcliente_MouseLeave);
            this.submenureportcliente.MouseHover += new System.EventHandler(this.submenureportcliente_MouseHover);
            // 
            // submenureportvenda
            // 
            this.submenureportvenda.Name = "submenureportvenda";
            this.submenureportvenda.Size = new System.Drawing.Size(206, 28);
            this.submenureportvenda.Text = "VENDA DETALHADA";
            this.submenureportvenda.Click += new System.EventHandler(this.submenureportvenda_Click);
            this.submenureportvenda.MouseLeave += new System.EventHandler(this.submenureportvenda_MouseLeave);
            this.submenureportvenda.MouseHover += new System.EventHandler(this.submenureportvenda_MouseHover);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(2515, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "x";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1868, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "x";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            this.label2.MouseLeave += new System.EventHandler(this.label2_MouseLeave);
            this.label2.MouseHover += new System.EventHandler(this.label2_MouseHover);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.DodgerBlue;
            this.label3.Font = new System.Drawing.Font("Kanit", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(32, 855);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(258, 68);
            this.label3.TabIndex = 3;
            this.label3.Text = "BEM VINDO!";
            // 
            // lbtitulo
            // 
            this.lbtitulo.AutoSize = true;
            this.lbtitulo.BackColor = System.Drawing.Color.DodgerBlue;
            this.lbtitulo.Font = new System.Drawing.Font("Kanit", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtitulo.ForeColor = System.Drawing.Color.White;
            this.lbtitulo.Location = new System.Drawing.Point(32, 906);
            this.lbtitulo.Name = "lbtitulo";
            this.lbtitulo.Size = new System.Drawing.Size(583, 68);
            this.lbtitulo.TabIndex = 4;
            this.lbtitulo.Text = "DATA DE HOJE: 00/00/0000";
            // 
            // submenureportproduto
            // 
            this.submenureportproduto.Name = "submenureportproduto";
            this.submenureportproduto.Size = new System.Drawing.Size(206, 28);
            this.submenureportproduto.Text = "PRODUTO";
            this.submenureportproduto.Click += new System.EventHandler(this.pRODUTOToolStripMenuItem_Click);
            // 
            // menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::controlespersonalizados.Properties.Resources._44676_persona_31;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.ControlBox = false;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lbtitulo);
            this.Controls.Add(this.label3);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "menu";
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.menu_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menufunc;
        private System.Windows.Forms.ToolStripMenuItem menuproduto;
        private System.Windows.Forms.ToolStripMenuItem menuvenda;
        private System.Windows.Forms.ToolStripMenuItem submenuproduto;
        private System.Windows.Forms.ToolStripMenuItem cadproduto;
        private System.Windows.Forms.ToolStripMenuItem conproduto;
        private System.Windows.Forms.ToolStripMenuItem submenumodelo;
        private System.Windows.Forms.ToolStripMenuItem cadmodelo;
        private System.Windows.Forms.ToolStripMenuItem conmodelo;
        private System.Windows.Forms.ToolStripMenuItem submenumarca;
        private System.Windows.Forms.ToolStripMenuItem cadmarca;
        private System.Windows.Forms.ToolStripMenuItem conmarca;
        private System.Windows.Forms.ToolStripMenuItem submenufunc;
        private System.Windows.Forms.ToolStripMenuItem cadfunc;
        private System.Windows.Forms.ToolStripMenuItem confunc;
        private System.Windows.Forms.ToolStripMenuItem submenusetor;
        private System.Windows.Forms.ToolStripMenuItem cadsetor;
        private System.Windows.Forms.ToolStripMenuItem consetor;
        private System.Windows.Forms.ToolStripMenuItem menucliente;
        private System.Windows.Forms.ToolStripMenuItem cadcliente;
        private System.Windows.Forms.ToolStripMenuItem concliente;
        private System.Windows.Forms.ToolStripMenuItem menureport;
        private System.Windows.Forms.ToolStripMenuItem submenureportfunc;
        private System.Windows.Forms.ToolStripMenuItem reportsetor;
        private System.Windows.Forms.ToolStripMenuItem reportfunc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbtitulo;
        private System.Windows.Forms.ToolStripMenuItem submenureportcliente;
        private System.Windows.Forms.ToolStripMenuItem submenureportvenda;
        private System.Windows.Forms.ToolStripMenuItem submenureportproduto;
    }
}

