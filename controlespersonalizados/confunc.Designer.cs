
namespace controlespersonalizados
{
    partial class confunc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(confunc));
            this.gbcon = new System.Windows.Forms.GroupBox();
            this.cbcon = new System.Windows.Forms.ComboBox();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbsetor = new System.Windows.Forms.GroupBox();
            this.cbsetor = new System.Windows.Forms.ComboBox();
            this.gbnome = new System.Windows.Forms.GroupBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.gbbairro = new System.Windows.Forms.GroupBox();
            this.txtbairro = new System.Windows.Forms.TextBox();
            this.gbestadocivil = new System.Windows.Forms.GroupBox();
            this.cbestadocivil = new System.Windows.Forms.ComboBox();
            this.btcon = new System.Windows.Forms.Button();
            this.dgvfunc = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbcon.SuspendLayout();
            this.gbstatus.SuspendLayout();
            this.gbsetor.SuspendLayout();
            this.gbnome.SuspendLayout();
            this.gbbairro.SuspendLayout();
            this.gbestadocivil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvfunc)).BeginInit();
            this.SuspendLayout();
            // 
            // gbcon
            // 
            this.gbcon.Controls.Add(this.cbcon);
            this.gbcon.Location = new System.Drawing.Point(15, 89);
            this.gbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcon.Name = "gbcon";
            this.gbcon.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcon.Size = new System.Drawing.Size(251, 98);
            this.gbcon.TabIndex = 1;
            this.gbcon.TabStop = false;
            this.gbcon.Text = "Tipo de Consulta:";
            // 
            // cbcon
            // 
            this.cbcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcon.FormattingEnabled = true;
            this.cbcon.Location = new System.Drawing.Point(25, 41);
            this.cbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbcon.Name = "cbcon";
            this.cbcon.Size = new System.Drawing.Size(200, 28);
            this.cbcon.TabIndex = 0;
            this.cbcon.SelectedIndexChanged += new System.EventHandler(this.cbcon_SelectedIndexChanged);
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(279, 89);
            this.gbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Size = new System.Drawing.Size(332, 98);
            this.gbstatus.TabIndex = 2;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "Status";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(198, 41);
            this.rbinativo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbinativo.Name = "rbinativo";
            this.rbinativo.Size = new System.Drawing.Size(71, 27);
            this.rbinativo.TabIndex = 1;
            this.rbinativo.Text = "Inativo";
            this.rbinativo.UseVisualStyleBackColor = true;
            // 
            // rbativo
            // 
            this.rbativo.AutoSize = true;
            this.rbativo.Checked = true;
            this.rbativo.Location = new System.Drawing.Point(61, 41);
            this.rbativo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbativo.Name = "rbativo";
            this.rbativo.Size = new System.Drawing.Size(61, 27);
            this.rbativo.TabIndex = 0;
            this.rbativo.TabStop = true;
            this.rbativo.Text = "Ativo";
            this.rbativo.UseVisualStyleBackColor = true;
            // 
            // gbsetor
            // 
            this.gbsetor.Controls.Add(this.cbsetor);
            this.gbsetor.Enabled = false;
            this.gbsetor.Location = new System.Drawing.Point(360, 197);
            this.gbsetor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbsetor.Name = "gbsetor";
            this.gbsetor.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbsetor.Size = new System.Drawing.Size(251, 98);
            this.gbsetor.TabIndex = 4;
            this.gbsetor.TabStop = false;
            this.gbsetor.Text = "Setor:";
            // 
            // cbsetor
            // 
            this.cbsetor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbsetor.FormattingEnabled = true;
            this.cbsetor.Location = new System.Drawing.Point(27, 41);
            this.cbsetor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbsetor.Name = "cbsetor";
            this.cbsetor.Size = new System.Drawing.Size(200, 28);
            this.cbsetor.TabIndex = 1;
            // 
            // gbnome
            // 
            this.gbnome.Controls.Add(this.txtnome);
            this.gbnome.Enabled = false;
            this.gbnome.Location = new System.Drawing.Point(15, 197);
            this.gbnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Name = "gbnome";
            this.gbnome.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Size = new System.Drawing.Size(332, 98);
            this.gbnome.TabIndex = 3;
            this.gbnome.TabStop = false;
            this.gbnome.Text = "Nome";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(27, 41);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(279, 27);
            this.txtnome.TabIndex = 0;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // gbbairro
            // 
            this.gbbairro.Controls.Add(this.txtbairro);
            this.gbbairro.Enabled = false;
            this.gbbairro.Location = new System.Drawing.Point(298, 305);
            this.gbbairro.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbbairro.Name = "gbbairro";
            this.gbbairro.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbbairro.Size = new System.Drawing.Size(313, 98);
            this.gbbairro.TabIndex = 4;
            this.gbbairro.TabStop = false;
            this.gbbairro.Text = "Bairro";
            // 
            // txtbairro
            // 
            this.txtbairro.Location = new System.Drawing.Point(26, 41);
            this.txtbairro.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtbairro.Name = "txtbairro";
            this.txtbairro.Size = new System.Drawing.Size(263, 27);
            this.txtbairro.TabIndex = 1;
            this.txtbairro.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbairro_KeyPress);
            // 
            // gbestadocivil
            // 
            this.gbestadocivil.Controls.Add(this.cbestadocivil);
            this.gbestadocivil.Enabled = false;
            this.gbestadocivil.Location = new System.Drawing.Point(15, 305);
            this.gbestadocivil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbestadocivil.Name = "gbestadocivil";
            this.gbestadocivil.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbestadocivil.Size = new System.Drawing.Size(251, 98);
            this.gbestadocivil.TabIndex = 3;
            this.gbestadocivil.TabStop = false;
            this.gbestadocivil.Text = "Estado Civil";
            // 
            // cbestadocivil
            // 
            this.cbestadocivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbestadocivil.FormattingEnabled = true;
            this.cbestadocivil.Location = new System.Drawing.Point(21, 41);
            this.cbestadocivil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbestadocivil.Name = "cbestadocivil";
            this.cbestadocivil.Size = new System.Drawing.Size(200, 28);
            this.cbestadocivil.TabIndex = 1;
            // 
            // btcon
            // 
            this.btcon.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcon.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcon.Location = new System.Drawing.Point(208, 429);
            this.btcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcon.Name = "btcon";
            this.btcon.Size = new System.Drawing.Size(155, 53);
            this.btcon.TabIndex = 5;
            this.btcon.Text = "CONSULTAR";
            this.btcon.UseVisualStyleBackColor = true;
            this.btcon.Click += new System.EventHandler(this.btcon_Click);
            // 
            // dgvfunc
            // 
            this.dgvfunc.AllowUserToAddRows = false;
            this.dgvfunc.AllowUserToDeleteRows = false;
            this.dgvfunc.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Kanit", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvfunc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvfunc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvfunc.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvfunc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvfunc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvfunc.Location = new System.Drawing.Point(636, 89);
            this.dgvfunc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvfunc.MultiSelect = false;
            this.dgvfunc.Name = "dgvfunc";
            this.dgvfunc.ReadOnly = true;
            this.dgvfunc.RowHeadersVisible = false;
            this.dgvfunc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvfunc.Size = new System.Drawing.Size(562, 393);
            this.dgvfunc.TabIndex = 6;
            this.dgvfunc.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvfunc_CellContentClick);
            this.dgvfunc.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvfunc_CellDoubleClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1189, 15);
            this.label4.TabIndex = 21;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "____________________________________";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F);
            this.label2.Location = new System.Drawing.Point(1172, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 20;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(13, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 30);
            this.label1.TabIndex = 19;
            this.label1.Text = "CONSULTA DE FUNCIONÁRIO";
            // 
            // confunc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1219, 505);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvfunc);
            this.Controls.Add(this.btcon);
            this.Controls.Add(this.gbbairro);
            this.Controls.Add(this.gbestadocivil);
            this.Controls.Add(this.gbsetor);
            this.Controls.Add(this.gbnome);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbcon);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "confunc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.confunc_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.confunc_MouseDown);
            this.gbcon.ResumeLayout(false);
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbsetor.ResumeLayout(false);
            this.gbnome.ResumeLayout(false);
            this.gbnome.PerformLayout();
            this.gbbairro.ResumeLayout(false);
            this.gbbairro.PerformLayout();
            this.gbestadocivil.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvfunc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox gbcon;
        private System.Windows.Forms.ComboBox cbcon;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.GroupBox gbsetor;
        private System.Windows.Forms.ComboBox cbsetor;
        private System.Windows.Forms.GroupBox gbnome;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.GroupBox gbbairro;
        private System.Windows.Forms.TextBox txtbairro;
        private System.Windows.Forms.GroupBox gbestadocivil;
        private System.Windows.Forms.ComboBox cbestadocivil;
        private System.Windows.Forms.Button btcon;
        private System.Windows.Forms.DataGridView dgvfunc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}