
namespace controlespersonalizados
{
    partial class concliente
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(concliente));
            this.dgvcliente = new System.Windows.Forms.DataGridView();
            this.btcon = new System.Windows.Forms.Button();
            this.gbtelefone = new System.Windows.Forms.GroupBox();
            this.msktelefone = new System.Windows.Forms.MaskedTextBox();
            this.gbestadocivil = new System.Windows.Forms.GroupBox();
            this.cbestadocivil = new System.Windows.Forms.ComboBox();
            this.gbcep = new System.Windows.Forms.GroupBox();
            this.mskcep = new System.Windows.Forms.MaskedTextBox();
            this.gbnome = new System.Windows.Forms.GroupBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbcon = new System.Windows.Forms.GroupBox();
            this.cbcon = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvcliente)).BeginInit();
            this.gbtelefone.SuspendLayout();
            this.gbestadocivil.SuspendLayout();
            this.gbcep.SuspendLayout();
            this.gbnome.SuspendLayout();
            this.gbstatus.SuspendLayout();
            this.gbcon.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvcliente
            // 
            this.dgvcliente.AllowUserToAddRows = false;
            this.dgvcliente.AllowUserToDeleteRows = false;
            this.dgvcliente.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Kanit", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvcliente.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvcliente.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvcliente.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvcliente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvcliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvcliente.Location = new System.Drawing.Point(547, 86);
            this.dgvcliente.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvcliente.MultiSelect = false;
            this.dgvcliente.Name = "dgvcliente";
            this.dgvcliente.ReadOnly = true;
            this.dgvcliente.RowHeadersVisible = false;
            this.dgvcliente.RowHeadersWidth = 51;
            this.dgvcliente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvcliente.Size = new System.Drawing.Size(503, 417);
            this.dgvcliente.TabIndex = 15;
            this.dgvcliente.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvcliente_CellContentClick);
            this.dgvcliente.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvcliente_CellContentDoubleClick);
            this.dgvcliente.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvcliente_CellDoubleClick);
            // 
            // btcon
            // 
            this.btcon.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcon.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcon.ForeColor = System.Drawing.Color.Black;
            this.btcon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btcon.Location = new System.Drawing.Point(173, 433);
            this.btcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcon.Name = "btcon";
            this.btcon.Size = new System.Drawing.Size(193, 55);
            this.btcon.TabIndex = 14;
            this.btcon.Text = "CONSULTAR";
            this.btcon.UseVisualStyleBackColor = true;
            this.btcon.Click += new System.EventHandler(this.btcon_Click);
            // 
            // gbtelefone
            // 
            this.gbtelefone.Controls.Add(this.msktelefone);
            this.gbtelefone.Enabled = false;
            this.gbtelefone.Location = new System.Drawing.Point(293, 292);
            this.gbtelefone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbtelefone.Name = "gbtelefone";
            this.gbtelefone.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbtelefone.Size = new System.Drawing.Size(216, 99);
            this.gbtelefone.TabIndex = 12;
            this.gbtelefone.TabStop = false;
            this.gbtelefone.Text = "TELEFONE";
            // 
            // msktelefone
            // 
            this.msktelefone.Location = new System.Drawing.Point(53, 44);
            this.msktelefone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.msktelefone.Mask = "(00)00000-0000";
            this.msktelefone.Name = "msktelefone";
            this.msktelefone.Size = new System.Drawing.Size(112, 27);
            this.msktelefone.TabIndex = 0;
            this.msktelefone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.msktelefone_KeyPress);
            // 
            // gbestadocivil
            // 
            this.gbestadocivil.Controls.Add(this.cbestadocivil);
            this.gbestadocivil.Enabled = false;
            this.gbestadocivil.Location = new System.Drawing.Point(13, 292);
            this.gbestadocivil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbestadocivil.Name = "gbestadocivil";
            this.gbestadocivil.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbestadocivil.Size = new System.Drawing.Size(251, 99);
            this.gbestadocivil.TabIndex = 10;
            this.gbestadocivil.TabStop = false;
            this.gbestadocivil.Text = "ESTADO CIVIL";
            // 
            // cbestadocivil
            // 
            this.cbestadocivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbestadocivil.FormattingEnabled = true;
            this.cbestadocivil.Location = new System.Drawing.Point(25, 44);
            this.cbestadocivil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbestadocivil.Name = "cbestadocivil";
            this.cbestadocivil.Size = new System.Drawing.Size(200, 28);
            this.cbestadocivil.TabIndex = 1;
            // 
            // gbcep
            // 
            this.gbcep.Controls.Add(this.mskcep);
            this.gbcep.Enabled = false;
            this.gbcep.Location = new System.Drawing.Point(355, 183);
            this.gbcep.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcep.Name = "gbcep";
            this.gbcep.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcep.Size = new System.Drawing.Size(154, 99);
            this.gbcep.TabIndex = 13;
            this.gbcep.TabStop = false;
            this.gbcep.Text = "CEP";
            // 
            // mskcep
            // 
            this.mskcep.Location = new System.Drawing.Point(37, 44);
            this.mskcep.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.mskcep.Mask = "00000-000";
            this.mskcep.Name = "mskcep";
            this.mskcep.Size = new System.Drawing.Size(80, 27);
            this.mskcep.TabIndex = 0;
            this.mskcep.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mskcep_KeyPress);
            // 
            // gbnome
            // 
            this.gbnome.Controls.Add(this.txtnome);
            this.gbnome.Enabled = false;
            this.gbnome.Location = new System.Drawing.Point(13, 183);
            this.gbnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Name = "gbnome";
            this.gbnome.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Size = new System.Drawing.Size(315, 99);
            this.gbnome.TabIndex = 11;
            this.gbnome.TabStop = false;
            this.gbnome.Text = "NOME";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(25, 44);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(257, 27);
            this.txtnome.TabIndex = 0;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(304, 74);
            this.gbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Size = new System.Drawing.Size(205, 99);
            this.gbstatus.TabIndex = 9;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "STATUS";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(109, 45);
            this.rbinativo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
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
            this.rbativo.Location = new System.Drawing.Point(26, 45);
            this.rbativo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbativo.Name = "rbativo";
            this.rbativo.Size = new System.Drawing.Size(67, 27);
            this.rbativo.TabIndex = 0;
            this.rbativo.TabStop = true;
            this.rbativo.Text = "ATIVO";
            this.rbativo.UseVisualStyleBackColor = true;
            // 
            // gbcon
            // 
            this.gbcon.Controls.Add(this.cbcon);
            this.gbcon.Location = new System.Drawing.Point(13, 74);
            this.gbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcon.Name = "gbcon";
            this.gbcon.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcon.Size = new System.Drawing.Size(251, 99);
            this.gbcon.TabIndex = 8;
            this.gbcon.TabStop = false;
            this.gbcon.Text = "TIPO DE CONSULTA";
            this.gbcon.Enter += new System.EventHandler(this.gbcon_Enter);
            // 
            // cbcon
            // 
            this.cbcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcon.FormattingEnabled = true;
            this.cbcon.Location = new System.Drawing.Point(25, 45);
            this.cbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbcon.Name = "cbcon";
            this.cbcon.Size = new System.Drawing.Size(200, 28);
            this.cbcon.TabIndex = 0;
            this.cbcon.SelectedIndexChanged += new System.EventHandler(this.cbcon_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1051, 15);
            this.label4.TabIndex = 18;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "_____________";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F);
            this.label2.Location = new System.Drawing.Point(1031, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 17;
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
            this.label1.Location = new System.Drawing.Point(13, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 30);
            this.label1.TabIndex = 16;
            this.label1.Text = "CONSULTA DE CLIENTE";
            // 
            // concliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1063, 517);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvcliente);
            this.Controls.Add(this.btcon);
            this.Controls.Add(this.gbtelefone);
            this.Controls.Add(this.gbestadocivil);
            this.Controls.Add(this.gbcep);
            this.Controls.Add(this.gbnome);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbcon);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "concliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.concliente_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.concliente_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvcliente)).EndInit();
            this.gbtelefone.ResumeLayout(false);
            this.gbtelefone.PerformLayout();
            this.gbestadocivil.ResumeLayout(false);
            this.gbcep.ResumeLayout(false);
            this.gbcep.PerformLayout();
            this.gbnome.ResumeLayout(false);
            this.gbnome.PerformLayout();
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbcon.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvcliente;
        private System.Windows.Forms.Button btcon;
        private System.Windows.Forms.GroupBox gbtelefone;
        private System.Windows.Forms.MaskedTextBox msktelefone;
        private System.Windows.Forms.GroupBox gbestadocivil;
        private System.Windows.Forms.ComboBox cbestadocivil;
        private System.Windows.Forms.GroupBox gbcep;
        private System.Windows.Forms.MaskedTextBox mskcep;
        private System.Windows.Forms.GroupBox gbnome;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.GroupBox gbcon;
        private System.Windows.Forms.ComboBox cbcon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}