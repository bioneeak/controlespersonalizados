
namespace controlespersonalizados
{
    partial class frepcliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frepcliente));
            this.classclienteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btrep = new System.Windows.Forms.Button();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbsexo = new System.Windows.Forms.GroupBox();
            this.rbfem = new System.Windows.Forms.RadioButton();
            this.rbmasc = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.cbcidade = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.gbidade = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtidade2 = new System.Windows.Forms.TextBox();
            this.txtidade1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbreport = new System.Windows.Forms.ComboBox();
            this.gbvenda = new System.Windows.Forms.GroupBox();
            this.dtpcad2 = new System.Windows.Forms.DateTimePicker();
            this.dtpcad1 = new System.Windows.Forms.DateTimePicker();
            this.rvcliente = new Microsoft.Reporting.WinForms.ReportViewer();
            this.txtnome = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.classclienteBindingSource)).BeginInit();
            this.gbstatus.SuspendLayout();
            this.gbsexo.SuspendLayout();
            this.gbidade.SuspendLayout();
            this.gbvenda.SuspendLayout();
            this.SuspendLayout();
            // 
            // classclienteBindingSource
            // 
            this.classclienteBindingSource.DataSource = typeof(controlespersonalizados.classcliente);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(5, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1069, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "________________";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1048, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 7;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            this.label2.MouseLeave += new System.EventHandler(this.label2_MouseLeave);
            this.label2.MouseHover += new System.EventHandler(this.label2_MouseHover);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 30);
            this.label1.TabIndex = 6;
            this.label1.Text = "RELATÓRIO DE CLIENTE";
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
            this.btrep.Location = new System.Drawing.Point(90, 588);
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
            this.gbstatus.Location = new System.Drawing.Point(27, 392);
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
            // gbsexo
            // 
            this.gbsexo.Controls.Add(this.rbfem);
            this.gbsexo.Controls.Add(this.rbmasc);
            this.gbsexo.Enabled = false;
            this.gbsexo.Location = new System.Drawing.Point(27, 484);
            this.gbsexo.Name = "gbsexo";
            this.gbsexo.Size = new System.Drawing.Size(328, 86);
            this.gbsexo.TabIndex = 23;
            this.gbsexo.TabStop = false;
            this.gbsexo.Text = "SEXO";
            // 
            // rbfem
            // 
            this.rbfem.AutoSize = true;
            this.rbfem.Location = new System.Drawing.Point(203, 37);
            this.rbfem.Name = "rbfem";
            this.rbfem.Size = new System.Drawing.Size(88, 27);
            this.rbfem.TabIndex = 1;
            this.rbfem.Text = "FEMININO";
            this.rbfem.UseVisualStyleBackColor = true;
            // 
            // rbmasc
            // 
            this.rbmasc.AutoSize = true;
            this.rbmasc.Checked = true;
            this.rbmasc.Location = new System.Drawing.Point(25, 37);
            this.rbmasc.Name = "rbmasc";
            this.rbmasc.Size = new System.Drawing.Size(102, 27);
            this.rbmasc.TabIndex = 0;
            this.rbmasc.TabStop = true;
            this.rbmasc.Text = "MASCULINO";
            this.rbmasc.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(37, 350);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 23);
            this.label8.TabIndex = 21;
            this.label8.Text = "NOME";
            // 
            // cbcidade
            // 
            this.cbcidade.BackColor = System.Drawing.Color.White;
            this.cbcidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcidade.Enabled = false;
            this.cbcidade.FormattingEnabled = true;
            this.cbcidade.Location = new System.Drawing.Point(111, 307);
            this.cbcidade.Name = "cbcidade";
            this.cbcidade.Size = new System.Drawing.Size(244, 28);
            this.cbcidade.TabIndex = 20;
            this.cbcidade.SelectedIndexChanged += new System.EventHandler(this.cbcidade_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(37, 310);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 23);
            this.label7.TabIndex = 19;
            this.label7.Text = "CIDADE";
            // 
            // gbidade
            // 
            this.gbidade.Controls.Add(this.label6);
            this.gbidade.Controls.Add(this.label5);
            this.gbidade.Controls.Add(this.txtidade2);
            this.gbidade.Controls.Add(this.txtidade1);
            this.gbidade.Enabled = false;
            this.gbidade.Location = new System.Drawing.Point(220, 139);
            this.gbidade.Name = "gbidade";
            this.gbidade.Size = new System.Drawing.Size(135, 143);
            this.gbidade.TabIndex = 18;
            this.gbidade.TabStop = false;
            this.gbidade.Text = "IDADE";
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
            // txtidade2
            // 
            this.txtidade2.Location = new System.Drawing.Point(61, 95);
            this.txtidade2.Name = "txtidade2";
            this.txtidade2.Size = new System.Drawing.Size(42, 27);
            this.txtidade2.TabIndex = 1;
            // 
            // txtidade1
            // 
            this.txtidade1.Location = new System.Drawing.Point(61, 39);
            this.txtidade1.Name = "txtidade1";
            this.txtidade1.Size = new System.Drawing.Size(42, 27);
            this.txtidade1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 23);
            this.label3.TabIndex = 17;
            this.label3.Text = "TIPO DE RELATÓRIO:";
            // 
            // cbreport
            // 
            this.cbreport.BackColor = System.Drawing.Color.White;
            this.cbreport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbreport.FormattingEnabled = true;
            this.cbreport.Location = new System.Drawing.Point(167, 80);
            this.cbreport.Name = "cbreport";
            this.cbreport.Size = new System.Drawing.Size(188, 28);
            this.cbreport.TabIndex = 16;
            this.cbreport.SelectedIndexChanged += new System.EventHandler(this.cbrep_SelectedIndexChanged);
            // 
            // gbvenda
            // 
            this.gbvenda.Controls.Add(this.dtpcad2);
            this.gbvenda.Controls.Add(this.dtpcad1);
            this.gbvenda.Enabled = false;
            this.gbvenda.Location = new System.Drawing.Point(27, 139);
            this.gbvenda.Name = "gbvenda";
            this.gbvenda.Size = new System.Drawing.Size(174, 143);
            this.gbvenda.TabIndex = 15;
            this.gbvenda.TabStop = false;
            this.gbvenda.Text = "DATA DE VENDA";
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
            // rvcliente
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.classclienteBindingSource;
            this.rvcliente.LocalReport.DataSources.Add(reportDataSource1);
            this.rvcliente.LocalReport.ReportEmbeddedResource = "controlespersonalizados.repcliente.rdlc";
            this.rvcliente.Location = new System.Drawing.Point(391, 80);
            this.rvcliente.Name = "rvcliente";
            this.rvcliente.ServerReport.BearerToken = null;
            this.rvcliente.Size = new System.Drawing.Size(675, 559);
            this.rvcliente.TabIndex = 27;
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(111, 347);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(244, 27);
            this.txtnome.TabIndex = 28;
            // 
            // frepcliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1090, 666);
            this.ControlBox = false;
            this.Controls.Add(this.txtnome);
            this.Controls.Add(this.rvcliente);
            this.Controls.Add(this.btrep);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbsexo);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbcidade);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gbidade);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbreport);
            this.Controls.Add(this.gbvenda);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frepcliente";
            this.Load += new System.EventHandler(this.frepcliente_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frepcliente_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.classclienteBindingSource)).EndInit();
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbsexo.ResumeLayout(false);
            this.gbsexo.PerformLayout();
            this.gbidade.ResumeLayout(false);
            this.gbidade.PerformLayout();
            this.gbvenda.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btrep;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.GroupBox gbsexo;
        private System.Windows.Forms.RadioButton rbfem;
        private System.Windows.Forms.RadioButton rbmasc;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbcidade;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gbidade;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtidade2;
        private System.Windows.Forms.TextBox txtidade1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbreport;
        private System.Windows.Forms.GroupBox gbvenda;
        private System.Windows.Forms.DateTimePicker dtpcad2;
        private System.Windows.Forms.DateTimePicker dtpcad1;
        private Microsoft.Reporting.WinForms.ReportViewer rvcliente;
        private System.Windows.Forms.BindingSource classclienteBindingSource;
        private System.Windows.Forms.TextBox txtnome;
    }
}