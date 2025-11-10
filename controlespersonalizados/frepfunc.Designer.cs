
namespace controlespersonalizados
{
    partial class frepfunc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frepfunc));
            this.classfuncBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbadmissao = new System.Windows.Forms.GroupBox();
            this.dtpadmissao2 = new System.Windows.Forms.DateTimePicker();
            this.dtpadmissao1 = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gbidade = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtidade2 = new System.Windows.Forms.TextBox();
            this.txtidade1 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbcidade = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbsetor = new System.Windows.Forms.ComboBox();
            this.gbsexo = new System.Windows.Forms.GroupBox();
            this.rbfem = new System.Windows.Forms.RadioButton();
            this.rbmasc = new System.Windows.Forms.RadioButton();
            this.rvfunc = new Microsoft.Reporting.WinForms.ReportViewer();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.btrep = new System.Windows.Forms.Button();
            this.cbrep = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.classfuncBindingSource)).BeginInit();
            this.gbadmissao.SuspendLayout();
            this.gbidade.SuspendLayout();
            this.gbsexo.SuspendLayout();
            this.gbstatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // classfuncBindingSource
            // 
            this.classfuncBindingSource.DataSource = typeof(controlespersonalizados.classfunc);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(11, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(258, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "RELATÓRIO DE FUNCIONÁRIO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1047, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 1;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // gbadmissao
            // 
            this.gbadmissao.Controls.Add(this.dtpadmissao2);
            this.gbadmissao.Controls.Add(this.dtpadmissao1);
            this.gbadmissao.Enabled = false;
            this.gbadmissao.Location = new System.Drawing.Point(16, 141);
            this.gbadmissao.Name = "gbadmissao";
            this.gbadmissao.Size = new System.Drawing.Size(174, 143);
            this.gbadmissao.TabIndex = 2;
            this.gbadmissao.TabStop = false;
            this.gbadmissao.Text = "DATA DE ADMISSÃO";
            // 
            // dtpadmissao2
            // 
            this.dtpadmissao2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpadmissao2.Location = new System.Drawing.Point(25, 95);
            this.dtpadmissao2.Name = "dtpadmissao2";
            this.dtpadmissao2.Size = new System.Drawing.Size(122, 27);
            this.dtpadmissao2.TabIndex = 1;
            // 
            // dtpadmissao1
            // 
            this.dtpadmissao1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpadmissao1.Location = new System.Drawing.Point(25, 39);
            this.dtpadmissao1.Name = "dtpadmissao1";
            this.dtpadmissao1.Size = new System.Drawing.Size(122, 27);
            this.dtpadmissao1.TabIndex = 0;
            this.dtpadmissao1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "TIPO DE RELATÓRIO:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(5, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1069, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "________________";
            // 
            // gbidade
            // 
            this.gbidade.Controls.Add(this.label6);
            this.gbidade.Controls.Add(this.label5);
            this.gbidade.Controls.Add(this.txtidade2);
            this.gbidade.Controls.Add(this.txtidade1);
            this.gbidade.Enabled = false;
            this.gbidade.Location = new System.Drawing.Point(209, 141);
            this.gbidade.Name = "gbidade";
            this.gbidade.Size = new System.Drawing.Size(135, 143);
            this.gbidade.TabIndex = 6;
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
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(26, 303);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 23);
            this.label7.TabIndex = 7;
            this.label7.Text = "CIDADE";
            // 
            // cbcidade
            // 
            this.cbcidade.BackColor = System.Drawing.Color.White;
            this.cbcidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcidade.Enabled = false;
            this.cbcidade.FormattingEnabled = true;
            this.cbcidade.Location = new System.Drawing.Point(100, 300);
            this.cbcidade.Name = "cbcidade";
            this.cbcidade.Size = new System.Drawing.Size(244, 28);
            this.cbcidade.TabIndex = 8;
            this.cbcidade.SelectedIndexChanged += new System.EventHandler(this.cbcidade_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(26, 343);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 23);
            this.label8.TabIndex = 9;
            this.label8.Text = "SETOR";
            // 
            // cbsetor
            // 
            this.cbsetor.BackColor = System.Drawing.Color.White;
            this.cbsetor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbsetor.Enabled = false;
            this.cbsetor.FormattingEnabled = true;
            this.cbsetor.Location = new System.Drawing.Point(100, 343);
            this.cbsetor.Name = "cbsetor";
            this.cbsetor.Size = new System.Drawing.Size(244, 28);
            this.cbsetor.TabIndex = 10;
            // 
            // gbsexo
            // 
            this.gbsexo.Controls.Add(this.rbfem);
            this.gbsexo.Controls.Add(this.rbmasc);
            this.gbsexo.Enabled = false;
            this.gbsexo.Location = new System.Drawing.Point(16, 486);
            this.gbsexo.Name = "gbsexo";
            this.gbsexo.Size = new System.Drawing.Size(328, 86);
            this.gbsexo.TabIndex = 11;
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
            // rvfunc
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.classfuncBindingSource;
            this.rvfunc.LocalReport.DataSources.Add(reportDataSource1);
            this.rvfunc.LocalReport.ReportEmbeddedResource = "controlespersonalizados.repfunc.rdlc";
            this.rvfunc.Location = new System.Drawing.Point(379, 82);
            this.rvfunc.Name = "rvfunc";
            this.rvfunc.ServerReport.BearerToken = null;
            this.rvfunc.Size = new System.Drawing.Size(694, 559);
            this.rvfunc.TabIndex = 12;
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(16, 394);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Size = new System.Drawing.Size(328, 86);
            this.gbstatus.TabIndex = 13;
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
            // btrep
            // 
            this.btrep.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btrep.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btrep.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btrep.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btrep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btrep.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btrep.ForeColor = System.Drawing.Color.Black;
            this.btrep.Location = new System.Drawing.Point(82, 590);
            this.btrep.Name = "btrep";
            this.btrep.Size = new System.Drawing.Size(198, 51);
            this.btrep.TabIndex = 14;
            this.btrep.Text = "GERAR RELATÓRIO";
            this.btrep.UseVisualStyleBackColor = false;
            this.btrep.Click += new System.EventHandler(this.btrep_Click);
            // 
            // cbrep
            // 
            this.cbrep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbrep.FormattingEnabled = true;
            this.cbrep.Location = new System.Drawing.Point(156, 82);
            this.cbrep.Name = "cbrep";
            this.cbrep.Size = new System.Drawing.Size(188, 28);
            this.cbrep.TabIndex = 15;
            this.cbrep.SelectedIndexChanged += new System.EventHandler(this.cbrep_SelectedIndexChanged);
            // 
            // frepfunc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1096, 666);
            this.ControlBox = false;
            this.Controls.Add(this.cbrep);
            this.Controls.Add(this.btrep);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.rvfunc);
            this.Controls.Add(this.gbsexo);
            this.Controls.Add(this.cbsetor);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbcidade);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gbidade);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.gbadmissao);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frepfunc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frepfunc_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frepfunc_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.classfuncBindingSource)).EndInit();
            this.gbadmissao.ResumeLayout(false);
            this.gbidade.ResumeLayout(false);
            this.gbidade.PerformLayout();
            this.gbsexo.ResumeLayout(false);
            this.gbsexo.PerformLayout();
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbadmissao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpadmissao1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpadmissao2;
        private System.Windows.Forms.GroupBox gbidade;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtidade2;
        private System.Windows.Forms.TextBox txtidade1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbcidade;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbsetor;
        private System.Windows.Forms.GroupBox gbsexo;
        private System.Windows.Forms.RadioButton rbfem;
        private System.Windows.Forms.RadioButton rbmasc;
        private Microsoft.Reporting.WinForms.ReportViewer rvfunc;
        private System.Windows.Forms.BindingSource classfuncBindingSource;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.Button btrep;
        private System.Windows.Forms.ComboBox cbrep;
    }
}