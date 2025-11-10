
namespace controlespersonalizados
{
    partial class frepproduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frepproduto));
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbrep = new System.Windows.Forms.ComboBox();
            this.btrep = new System.Windows.Forms.Button();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbpersonalizado = new System.Windows.Forms.GroupBox();
            this.rbnao = new System.Windows.Forms.RadioButton();
            this.rbsim = new System.Windows.Forms.RadioButton();
            this.cbmodelo = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbmarca = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.gbqntd = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtqntd2 = new System.Windows.Forms.TextBox();
            this.txtqntd1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.gbcad = new System.Windows.Forms.GroupBox();
            this.dtpcad2 = new System.Windows.Forms.DateTimePicker();
            this.dtpcad1 = new System.Windows.Forms.DateTimePicker();
            this.rvproduto = new Microsoft.Reporting.WinForms.ReportViewer();
            this.classprodutoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gbstatus.SuspendLayout();
            this.gbpersonalizado.SuspendLayout();
            this.gbqntd.SuspendLayout();
            this.gbcad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.classprodutoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1015, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "_______";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(997, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 7;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 30);
            this.label1.TabIndex = 6;
            this.label1.Text = "RELATÓRIO DE PRODUTO";
            // 
            // cbrep
            // 
            this.cbrep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbrep.FormattingEnabled = true;
            this.cbrep.Location = new System.Drawing.Point(161, 83);
            this.cbrep.Name = "cbrep";
            this.cbrep.Size = new System.Drawing.Size(188, 28);
            this.cbrep.TabIndex = 26;
            this.cbrep.SelectedIndexChanged += new System.EventHandler(this.cbrep_SelectedIndexChanged);
            // 
            // btrep
            // 
            this.btrep.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btrep.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btrep.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btrep.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btrep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btrep.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btrep.ForeColor = System.Drawing.Color.Black;
            this.btrep.Location = new System.Drawing.Point(87, 591);
            this.btrep.Name = "btrep";
            this.btrep.Size = new System.Drawing.Size(198, 51);
            this.btrep.TabIndex = 25;
            this.btrep.Text = "GERAR RELATÓRIO";
            this.btrep.UseVisualStyleBackColor = false;
            this.btrep.Click += new System.EventHandler(this.btrep_Click);
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(21, 395);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Size = new System.Drawing.Size(328, 86);
            this.gbstatus.TabIndex = 24;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "STATUS";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(203, 37);
            this.rbinativo.Name = "rbinativo";
            this.rbinativo.Size = new System.Drawing.Size(79, 27);
            this.rbinativo.TabIndex = 1;
            this.rbinativo.Text = "INATIVO";
            this.rbinativo.UseVisualStyleBackColor = true;
            // 
            // rbativo
            // 
            this.rbativo.AutoSize = true;
            this.rbativo.Checked = true;
            this.rbativo.Location = new System.Drawing.Point(25, 37);
            this.rbativo.Name = "rbativo";
            this.rbativo.Size = new System.Drawing.Size(67, 27);
            this.rbativo.TabIndex = 0;
            this.rbativo.TabStop = true;
            this.rbativo.Text = "ATIVO";
            this.rbativo.UseVisualStyleBackColor = true;
            // 
            // gbpersonalizado
            // 
            this.gbpersonalizado.Controls.Add(this.rbnao);
            this.gbpersonalizado.Controls.Add(this.rbsim);
            this.gbpersonalizado.Enabled = false;
            this.gbpersonalizado.Location = new System.Drawing.Point(21, 487);
            this.gbpersonalizado.Name = "gbpersonalizado";
            this.gbpersonalizado.Size = new System.Drawing.Size(328, 86);
            this.gbpersonalizado.TabIndex = 23;
            this.gbpersonalizado.TabStop = false;
            this.gbpersonalizado.Text = "PERSONALIZADO";
            // 
            // rbnao
            // 
            this.rbnao.AutoSize = true;
            this.rbnao.Location = new System.Drawing.Point(203, 37);
            this.rbnao.Name = "rbnao";
            this.rbnao.Size = new System.Drawing.Size(56, 27);
            this.rbnao.TabIndex = 1;
            this.rbnao.Text = "NÃO";
            this.rbnao.UseVisualStyleBackColor = true;
            // 
            // rbsim
            // 
            this.rbsim.AutoSize = true;
            this.rbsim.Checked = true;
            this.rbsim.Location = new System.Drawing.Point(25, 37);
            this.rbsim.Name = "rbsim";
            this.rbsim.Size = new System.Drawing.Size(50, 27);
            this.rbsim.TabIndex = 0;
            this.rbsim.TabStop = true;
            this.rbsim.Text = "SIM";
            this.rbsim.UseVisualStyleBackColor = true;
            // 
            // cbmodelo
            // 
            this.cbmodelo.BackColor = System.Drawing.Color.White;
            this.cbmodelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbmodelo.Enabled = false;
            this.cbmodelo.FormattingEnabled = true;
            this.cbmodelo.Location = new System.Drawing.Point(105, 344);
            this.cbmodelo.Name = "cbmodelo";
            this.cbmodelo.Size = new System.Drawing.Size(244, 28);
            this.cbmodelo.TabIndex = 22;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 344);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 23);
            this.label8.TabIndex = 21;
            this.label8.Text = "MODELO";
            // 
            // cbmarca
            // 
            this.cbmarca.BackColor = System.Drawing.Color.White;
            this.cbmarca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbmarca.Enabled = false;
            this.cbmarca.FormattingEnabled = true;
            this.cbmarca.Location = new System.Drawing.Point(105, 301);
            this.cbmarca.Name = "cbmarca";
            this.cbmarca.Size = new System.Drawing.Size(244, 28);
            this.cbmarca.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(31, 304);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 23);
            this.label7.TabIndex = 19;
            this.label7.Text = "MARCA";
            // 
            // gbqntd
            // 
            this.gbqntd.Controls.Add(this.label6);
            this.gbqntd.Controls.Add(this.label5);
            this.gbqntd.Controls.Add(this.txtqntd2);
            this.gbqntd.Controls.Add(this.txtqntd1);
            this.gbqntd.Enabled = false;
            this.gbqntd.Location = new System.Drawing.Point(214, 142);
            this.gbqntd.Name = "gbqntd";
            this.gbqntd.Size = new System.Drawing.Size(135, 143);
            this.gbqntd.TabIndex = 18;
            this.gbqntd.TabStop = false;
            this.gbqntd.Text = "QUANTIDADE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 98);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 23);
            this.label6.TabIndex = 3;
            this.label6.Text = "ATÉ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 23);
            this.label5.TabIndex = 2;
            this.label5.Text = "DE";
            // 
            // txtqntd2
            // 
            this.txtqntd2.Location = new System.Drawing.Point(61, 95);
            this.txtqntd2.Name = "txtqntd2";
            this.txtqntd2.Size = new System.Drawing.Size(42, 27);
            this.txtqntd2.TabIndex = 1;
            this.txtqntd2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtqntd2_KeyPress);
            // 
            // txtqntd1
            // 
            this.txtqntd1.Location = new System.Drawing.Point(61, 39);
            this.txtqntd1.Name = "txtqntd1";
            this.txtqntd1.Size = new System.Drawing.Size(42, 27);
            this.txtqntd1.TabIndex = 0;
            this.txtqntd1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtqntd1_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 23);
            this.label3.TabIndex = 17;
            this.label3.Text = "TIPO DE RELATÓRIO:";
            // 
            // gbcad
            // 
            this.gbcad.Controls.Add(this.dtpcad2);
            this.gbcad.Controls.Add(this.dtpcad1);
            this.gbcad.Enabled = false;
            this.gbcad.Location = new System.Drawing.Point(21, 142);
            this.gbcad.Name = "gbcad";
            this.gbcad.Size = new System.Drawing.Size(174, 143);
            this.gbcad.TabIndex = 16;
            this.gbcad.TabStop = false;
            this.gbcad.Text = "DATA DE CADASTRO";
            // 
            // dtpcad2
            // 
            this.dtpcad2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpcad2.Location = new System.Drawing.Point(25, 95);
            this.dtpcad2.Name = "dtpcad2";
            this.dtpcad2.Size = new System.Drawing.Size(122, 27);
            this.dtpcad2.TabIndex = 1;
            // 
            // dtpcad1
            // 
            this.dtpcad1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpcad1.Location = new System.Drawing.Point(25, 39);
            this.dtpcad1.Name = "dtpcad1";
            this.dtpcad1.Size = new System.Drawing.Size(122, 27);
            this.dtpcad1.TabIndex = 0;
            // 
            // rvproduto
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.classprodutoBindingSource;
            this.rvproduto.LocalReport.DataSources.Add(reportDataSource1);
            this.rvproduto.LocalReport.ReportEmbeddedResource = "controlespersonalizados.repproduto.rdlc";
            this.rvproduto.Location = new System.Drawing.Point(382, 83);
            this.rvproduto.Name = "rvproduto";
            this.rvproduto.ServerReport.BearerToken = null;
            this.rvproduto.Size = new System.Drawing.Size(641, 559);
            this.rvproduto.TabIndex = 27;
            // 
            // classprodutoBindingSource
            // 
            this.classprodutoBindingSource.DataSource = typeof(controlespersonalizados.classproduto);
            // 
            // frepproduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1049, 668);
            this.ControlBox = false;
            this.Controls.Add(this.rvproduto);
            this.Controls.Add(this.cbrep);
            this.Controls.Add(this.btrep);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbpersonalizado);
            this.Controls.Add(this.cbmodelo);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbmarca);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gbqntd);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.gbcad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frepproduto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frepproduto_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frepproduto_MouseDown);
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbpersonalizado.ResumeLayout(false);
            this.gbpersonalizado.PerformLayout();
            this.gbqntd.ResumeLayout(false);
            this.gbqntd.PerformLayout();
            this.gbcad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.classprodutoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbrep;
        private System.Windows.Forms.Button btrep;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.GroupBox gbpersonalizado;
        private System.Windows.Forms.RadioButton rbnao;
        private System.Windows.Forms.RadioButton rbsim;
        private System.Windows.Forms.ComboBox cbmodelo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbmarca;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gbqntd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtqntd2;
        private System.Windows.Forms.TextBox txtqntd1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbcad;
        private System.Windows.Forms.DateTimePicker dtpcad2;
        private System.Windows.Forms.DateTimePicker dtpcad1;
        private Microsoft.Reporting.WinForms.ReportViewer rvproduto;
        private System.Windows.Forms.BindingSource classprodutoBindingSource;
    }
}