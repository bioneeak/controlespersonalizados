
namespace controlespersonalizados
{
    partial class frepvendadetalhada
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frepvendadetalhada));
            this.classreportvendaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbreport = new System.Windows.Forms.ComboBox();
            this.gbvenda = new System.Windows.Forms.GroupBox();
            this.dtpvenda2 = new System.Windows.Forms.DateTimePicker();
            this.dtpvenda1 = new System.Windows.Forms.DateTimePicker();
            this.txtcliente = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbfunc = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbpagamento = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gbvalor = new System.Windows.Forms.GroupBox();
            this.txtvalormax = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtvalormin = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.rvvendad = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.classreportvendaBindingSource)).BeginInit();
            this.gbvenda.SuspendLayout();
            this.gbvalor.SuspendLayout();
            this.SuspendLayout();
            // 
            // classreportvendaBindingSource
            // 
            this.classreportvendaBindingSource.DataSource = typeof(controlespersonalizados.classreportvenda);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 30);
            this.label1.TabIndex = 7;
            this.label1.Text = "RELATÓRIO DE VENDA DETALHADA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1007, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 23);
            this.label2.TabIndex = 8;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1015, 15);
            this.label4.TabIndex = 9;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "_______";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 23);
            this.label3.TabIndex = 19;
            this.label3.Text = "TIPO DE RELATÓRIO:";
            // 
            // cbreport
            // 
            this.cbreport.BackColor = System.Drawing.Color.White;
            this.cbreport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbreport.FormattingEnabled = true;
            this.cbreport.Location = new System.Drawing.Point(157, 80);
            this.cbreport.Name = "cbreport";
            this.cbreport.Size = new System.Drawing.Size(188, 28);
            this.cbreport.TabIndex = 18;
            this.cbreport.SelectedIndexChanged += new System.EventHandler(this.cbreport_SelectedIndexChanged);
            // 
            // gbvenda
            // 
            this.gbvenda.Controls.Add(this.dtpvenda2);
            this.gbvenda.Controls.Add(this.dtpvenda1);
            this.gbvenda.Enabled = false;
            this.gbvenda.Location = new System.Drawing.Point(17, 144);
            this.gbvenda.Name = "gbvenda";
            this.gbvenda.Size = new System.Drawing.Size(328, 86);
            this.gbvenda.TabIndex = 20;
            this.gbvenda.TabStop = false;
            this.gbvenda.Text = "DATA DE VENDA";
            // 
            // dtpvenda2
            // 
            this.dtpvenda2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpvenda2.Location = new System.Drawing.Point(180, 37);
            this.dtpvenda2.Name = "dtpvenda2";
            this.dtpvenda2.Size = new System.Drawing.Size(122, 27);
            this.dtpvenda2.TabIndex = 1;
            // 
            // dtpvenda1
            // 
            this.dtpvenda1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpvenda1.Location = new System.Drawing.Point(25, 37);
            this.dtpvenda1.Name = "dtpvenda1";
            this.dtpvenda1.Size = new System.Drawing.Size(122, 27);
            this.dtpvenda1.TabIndex = 0;
            // 
            // txtcliente
            // 
            this.txtcliente.Location = new System.Drawing.Point(130, 311);
            this.txtcliente.Name = "txtcliente";
            this.txtcliente.Size = new System.Drawing.Size(215, 27);
            this.txtcliente.TabIndex = 32;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(27, 314);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 23);
            this.label8.TabIndex = 31;
            this.label8.Text = "CLIENTE";
            // 
            // cbfunc
            // 
            this.cbfunc.BackColor = System.Drawing.Color.White;
            this.cbfunc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbfunc.Enabled = false;
            this.cbfunc.FormattingEnabled = true;
            this.cbfunc.Location = new System.Drawing.Point(130, 256);
            this.cbfunc.Name = "cbfunc";
            this.cbfunc.Size = new System.Drawing.Size(215, 28);
            this.cbfunc.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(27, 259);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 23);
            this.label7.TabIndex = 29;
            this.label7.Text = "FUNCIONÁRIO";
            // 
            // cbpagamento
            // 
            this.cbpagamento.BackColor = System.Drawing.Color.White;
            this.cbpagamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbpagamento.Enabled = false;
            this.cbpagamento.FormattingEnabled = true;
            this.cbpagamento.Location = new System.Drawing.Point(130, 368);
            this.cbpagamento.Name = "cbpagamento";
            this.cbpagamento.Size = new System.Drawing.Size(215, 28);
            this.cbpagamento.TabIndex = 34;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 371);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 23);
            this.label5.TabIndex = 33;
            this.label5.Text = "PAGAMENTO";
            // 
            // gbvalor
            // 
            this.gbvalor.Controls.Add(this.txtvalormax);
            this.gbvalor.Controls.Add(this.label10);
            this.gbvalor.Controls.Add(this.txtvalormin);
            this.gbvalor.Controls.Add(this.label9);
            this.gbvalor.Enabled = false;
            this.gbvalor.Location = new System.Drawing.Point(17, 431);
            this.gbvalor.Name = "gbvalor";
            this.gbvalor.Size = new System.Drawing.Size(328, 123);
            this.gbvalor.TabIndex = 37;
            this.gbvalor.TabStop = false;
            this.gbvalor.Text = "VALORES";
            // 
            // txtvalormax
            // 
            this.txtvalormax.Location = new System.Drawing.Point(209, 75);
            this.txtvalormax.Name = "txtvalormax";
            this.txtvalormax.Size = new System.Drawing.Size(78, 27);
            this.txtvalormax.TabIndex = 40;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 78);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(111, 23);
            this.label10.TabIndex = 39;
            this.label10.Text = "VALOR MÁXIMO";
            // 
            // txtvalormin
            // 
            this.txtvalormin.Location = new System.Drawing.Point(209, 32);
            this.txtvalormin.Name = "txtvalormin";
            this.txtvalormin.Size = new System.Drawing.Size(78, 27);
            this.txtvalormin.TabIndex = 38;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(104, 23);
            this.label9.TabIndex = 37;
            this.label9.Text = "VALOR MÍNIMO";
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(96, 594);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(183, 47);
            this.button1.TabIndex = 38;
            this.button1.Text = "GERAR RELATÓRIO";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // rvvendad
            // 
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.classreportvendaBindingSource;
            this.rvvendad.LocalReport.DataSources.Add(reportDataSource1);
            this.rvvendad.LocalReport.ReportEmbeddedResource = "controlespersonalizados.repvendadetalhada.rdlc";
            this.rvvendad.Location = new System.Drawing.Point(388, 80);
            this.rvvendad.Name = "rvvendad";
            this.rvvendad.ServerReport.BearerToken = null;
            this.rvvendad.Size = new System.Drawing.Size(638, 580);
            this.rvvendad.TabIndex = 39;
            // 
            // frepvendadetalhada
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1049, 692);
            this.ControlBox = false;
            this.Controls.Add(this.rvvendad);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gbvalor);
            this.Controls.Add(this.cbpagamento);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtcliente);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbfunc);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gbvenda);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbreport);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frepvendadetalhada";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frepvenda_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.frepvendadetalhada_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.classreportvendaBindingSource)).EndInit();
            this.gbvenda.ResumeLayout(false);
            this.gbvalor.ResumeLayout(false);
            this.gbvalor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbreport;
        private System.Windows.Forms.GroupBox gbvenda;
        private System.Windows.Forms.DateTimePicker dtpvenda2;
        private System.Windows.Forms.DateTimePicker dtpvenda1;
        private System.Windows.Forms.TextBox txtcliente;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbfunc;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbpagamento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox gbvalor;
        private System.Windows.Forms.TextBox txtvalormax;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtvalormin;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private Microsoft.Reporting.WinForms.ReportViewer rvvendad;
        private System.Windows.Forms.BindingSource classreportvendaBindingSource;
    }
}