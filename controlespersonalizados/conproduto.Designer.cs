
namespace controlespersonalizados
{
    partial class conproduto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(conproduto));
            this.gbcon = new System.Windows.Forms.GroupBox();
            this.cbcon = new System.Windows.Forms.ComboBox();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbnome = new System.Windows.Forms.GroupBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.gbperso = new System.Windows.Forms.GroupBox();
            this.rbnao = new System.Windows.Forms.RadioButton();
            this.rbsim = new System.Windows.Forms.RadioButton();
            this.gbmarca = new System.Windows.Forms.GroupBox();
            this.cbmarca = new System.Windows.Forms.ComboBox();
            this.gbmodelo = new System.Windows.Forms.GroupBox();
            this.cbmodelo = new System.Windows.Forms.ComboBox();
            this.btcon = new System.Windows.Forms.Button();
            this.dgvproduto = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbcon.SuspendLayout();
            this.gbstatus.SuspendLayout();
            this.gbnome.SuspendLayout();
            this.gbperso.SuspendLayout();
            this.gbmarca.SuspendLayout();
            this.gbmodelo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvproduto)).BeginInit();
            this.SuspendLayout();
            // 
            // gbcon
            // 
            this.gbcon.Controls.Add(this.cbcon);
            this.gbcon.Location = new System.Drawing.Point(17, 85);
            this.gbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcon.Name = "gbcon";
            this.gbcon.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbcon.Size = new System.Drawing.Size(215, 81);
            this.gbcon.TabIndex = 1;
            this.gbcon.TabStop = false;
            this.gbcon.Text = "SELEÇÃO DE CONSULTA";
            // 
            // cbcon
            // 
            this.cbcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcon.FormattingEnabled = true;
            this.cbcon.Location = new System.Drawing.Point(27, 35);
            this.cbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbcon.Name = "cbcon";
            this.cbcon.Size = new System.Drawing.Size(160, 28);
            this.cbcon.TabIndex = 0;
            this.cbcon.SelectedIndexChanged += new System.EventHandler(this.cbcon_SelectedIndexChanged);
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(254, 85);
            this.gbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Size = new System.Drawing.Size(215, 81);
            this.gbstatus.TabIndex = 2;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "STATUS";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(115, 35);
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
            this.rbativo.Location = new System.Drawing.Point(26, 35);
            this.rbativo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbativo.Name = "rbativo";
            this.rbativo.Size = new System.Drawing.Size(67, 27);
            this.rbativo.TabIndex = 0;
            this.rbativo.TabStop = true;
            this.rbativo.Text = "ATIVO";
            this.rbativo.UseVisualStyleBackColor = true;
            // 
            // gbnome
            // 
            this.gbnome.Controls.Add(this.txtnome);
            this.gbnome.Enabled = false;
            this.gbnome.Location = new System.Drawing.Point(17, 176);
            this.gbnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Name = "gbnome";
            this.gbnome.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Size = new System.Drawing.Size(271, 81);
            this.gbnome.TabIndex = 3;
            this.gbnome.TabStop = false;
            this.gbnome.Text = "NOME";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(29, 35);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(216, 27);
            this.txtnome.TabIndex = 0;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // gbperso
            // 
            this.gbperso.Controls.Add(this.rbnao);
            this.gbperso.Controls.Add(this.rbsim);
            this.gbperso.Enabled = false;
            this.gbperso.Location = new System.Drawing.Point(301, 176);
            this.gbperso.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbperso.Name = "gbperso";
            this.gbperso.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbperso.Size = new System.Drawing.Size(168, 81);
            this.gbperso.TabIndex = 4;
            this.gbperso.TabStop = false;
            this.gbperso.Text = "PERSONALIZADO";
            // 
            // rbnao
            // 
            this.rbnao.AutoSize = true;
            this.rbnao.Location = new System.Drawing.Point(95, 35);
            this.rbnao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbnao.Name = "rbnao";
            this.rbnao.Size = new System.Drawing.Size(56, 27);
            this.rbnao.TabIndex = 2;
            this.rbnao.Text = "NÃO";
            this.rbnao.UseVisualStyleBackColor = true;
            // 
            // rbsim
            // 
            this.rbsim.AutoSize = true;
            this.rbsim.Checked = true;
            this.rbsim.Location = new System.Drawing.Point(19, 35);
            this.rbsim.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbsim.Name = "rbsim";
            this.rbsim.Size = new System.Drawing.Size(50, 27);
            this.rbsim.TabIndex = 1;
            this.rbsim.TabStop = true;
            this.rbsim.Text = "SIM";
            this.rbsim.UseVisualStyleBackColor = true;
            // 
            // gbmarca
            // 
            this.gbmarca.Controls.Add(this.cbmarca);
            this.gbmarca.Enabled = false;
            this.gbmarca.Location = new System.Drawing.Point(254, 267);
            this.gbmarca.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbmarca.Name = "gbmarca";
            this.gbmarca.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbmarca.Size = new System.Drawing.Size(215, 81);
            this.gbmarca.TabIndex = 4;
            this.gbmarca.TabStop = false;
            this.gbmarca.Text = "Marca";
            // 
            // cbmarca
            // 
            this.cbmarca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbmarca.FormattingEnabled = true;
            this.cbmarca.Location = new System.Drawing.Point(26, 35);
            this.cbmarca.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbmarca.Name = "cbmarca";
            this.cbmarca.Size = new System.Drawing.Size(161, 28);
            this.cbmarca.TabIndex = 1;
            // 
            // gbmodelo
            // 
            this.gbmodelo.Controls.Add(this.cbmodelo);
            this.gbmodelo.Enabled = false;
            this.gbmodelo.Location = new System.Drawing.Point(17, 267);
            this.gbmodelo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbmodelo.Name = "gbmodelo";
            this.gbmodelo.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbmodelo.Size = new System.Drawing.Size(215, 81);
            this.gbmodelo.TabIndex = 5;
            this.gbmodelo.TabStop = false;
            this.gbmodelo.Text = "Modelo";
            // 
            // cbmodelo
            // 
            this.cbmodelo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbmodelo.FormattingEnabled = true;
            this.cbmodelo.Location = new System.Drawing.Point(30, 35);
            this.cbmodelo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbmodelo.Name = "cbmodelo";
            this.cbmodelo.Size = new System.Drawing.Size(160, 28);
            this.cbmodelo.TabIndex = 2;
            // 
            // btcon
            // 
            this.btcon.BackColor = System.Drawing.Color.White;
            this.btcon.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcon.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcon.Location = new System.Drawing.Point(160, 379);
            this.btcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcon.Name = "btcon";
            this.btcon.Size = new System.Drawing.Size(153, 50);
            this.btcon.TabIndex = 6;
            this.btcon.Text = "CONSULTAR";
            this.btcon.UseVisualStyleBackColor = false;
            this.btcon.Click += new System.EventHandler(this.btcon_Click);
            // 
            // dgvproduto
            // 
            this.dgvproduto.AllowUserToAddRows = false;
            this.dgvproduto.AllowUserToDeleteRows = false;
            this.dgvproduto.AllowUserToResizeColumns = false;
            this.dgvproduto.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Kanit", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvproduto.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvproduto.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvproduto.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvproduto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvproduto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvproduto.GridColor = System.Drawing.Color.DarkGray;
            this.dgvproduto.Location = new System.Drawing.Point(491, 85);
            this.dgvproduto.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvproduto.MultiSelect = false;
            this.dgvproduto.Name = "dgvproduto";
            this.dgvproduto.ReadOnly = true;
            this.dgvproduto.RowHeadersVisible = false;
            this.dgvproduto.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvproduto.Size = new System.Drawing.Size(565, 344);
            this.dgvproduto.TabIndex = 7;
            this.dgvproduto.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvproduto_CellDoubleClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(5, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1051, 15);
            this.label4.TabIndex = 21;
            this.label4.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "_____________";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F);
            this.label2.Location = new System.Drawing.Point(1030, 10);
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
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 30);
            this.label1.TabIndex = 19;
            this.label1.Text = "CONSULTA DE PRODUTO";
            // 
            // conproduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1073, 448);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvproduto);
            this.Controls.Add(this.btcon);
            this.Controls.Add(this.gbmodelo);
            this.Controls.Add(this.gbmarca);
            this.Controls.Add(this.gbperso);
            this.Controls.Add(this.gbnome);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbcon);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "conproduto";
            this.Load += new System.EventHandler(this.conproduto_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.conproduto_MouseDown);
            this.gbcon.ResumeLayout(false);
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbnome.ResumeLayout(false);
            this.gbnome.PerformLayout();
            this.gbperso.ResumeLayout(false);
            this.gbperso.PerformLayout();
            this.gbmarca.ResumeLayout(false);
            this.gbmodelo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvproduto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox gbcon;
        private System.Windows.Forms.ComboBox cbcon;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.GroupBox gbnome;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.GroupBox gbperso;
        private System.Windows.Forms.GroupBox gbmarca;
        private System.Windows.Forms.ComboBox cbmarca;
        private System.Windows.Forms.GroupBox gbmodelo;
        private System.Windows.Forms.ComboBox cbmodelo;
        private System.Windows.Forms.Button btcon;
        private System.Windows.Forms.DataGridView dgvproduto;
        private System.Windows.Forms.RadioButton rbnao;
        private System.Windows.Forms.RadioButton rbsim;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}