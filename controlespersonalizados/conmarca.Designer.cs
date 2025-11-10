
namespace controlespersonalizados
{
    partial class conmarca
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(conmarca));
            this.dgvmarca = new System.Windows.Forms.DataGridView();
            this.btcon = new System.Windows.Forms.Button();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbnome = new System.Windows.Forms.GroupBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.gbselecao = new System.Windows.Forms.GroupBox();
            this.cbcon = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmarca)).BeginInit();
            this.gbstatus.SuspendLayout();
            this.gbnome.SuspendLayout();
            this.gbselecao.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvmarca
            // 
            this.dgvmarca.AllowUserToAddRows = false;
            this.dgvmarca.AllowUserToDeleteRows = false;
            this.dgvmarca.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Kanit", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvmarca.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvmarca.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvmarca.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvmarca.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmarca.Location = new System.Drawing.Point(405, 86);
            this.dgvmarca.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvmarca.MultiSelect = false;
            this.dgvmarca.Name = "dgvmarca";
            this.dgvmarca.ReadOnly = true;
            this.dgvmarca.RowHeadersVisible = false;
            this.dgvmarca.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvmarca.Size = new System.Drawing.Size(362, 397);
            this.dgvmarca.TabIndex = 17;
            this.dgvmarca.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvmarca_CellMouseDoubleClick);
            // 
            // btcon
            // 
            this.btcon.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcon.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcon.Location = new System.Drawing.Point(105, 437);
            this.btcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcon.Name = "btcon";
            this.btcon.Size = new System.Drawing.Size(160, 46);
            this.btcon.TabIndex = 16;
            this.btcon.Text = "PESQUISAR";
            this.btcon.UseVisualStyleBackColor = true;
            this.btcon.Click += new System.EventHandler(this.btcon_Click);
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(17, 302);
            this.gbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Size = new System.Drawing.Size(343, 98);
            this.gbstatus.TabIndex = 15;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "STATUS";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(173, 45);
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
            this.rbativo.Location = new System.Drawing.Point(88, 45);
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
            this.gbnome.Location = new System.Drawing.Point(17, 194);
            this.gbnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Name = "gbnome";
            this.gbnome.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Size = new System.Drawing.Size(343, 98);
            this.gbnome.TabIndex = 14;
            this.gbnome.TabStop = false;
            this.gbnome.Text = "NOME";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(36, 43);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(269, 27);
            this.txtnome.TabIndex = 0;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // gbselecao
            // 
            this.gbselecao.Controls.Add(this.cbcon);
            this.gbselecao.Location = new System.Drawing.Point(17, 86);
            this.gbselecao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbselecao.Name = "gbselecao";
            this.gbselecao.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbselecao.Size = new System.Drawing.Size(343, 98);
            this.gbselecao.TabIndex = 13;
            this.gbselecao.TabStop = false;
            this.gbselecao.Text = "SELEÇÃO DE CONSULTA";
            // 
            // cbcon
            // 
            this.cbcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcon.FormattingEnabled = true;
            this.cbcon.Location = new System.Drawing.Point(92, 44);
            this.cbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbcon.Name = "cbcon";
            this.cbcon.Size = new System.Drawing.Size(160, 28);
            this.cbcon.TabIndex = 0;
            this.cbcon.SelectedIndexChanged += new System.EventHandler(this.cbcon_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 30);
            this.label1.TabIndex = 18;
            this.label1.Text = "CONSULTA DE MARCA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F);
            this.label2.Location = new System.Drawing.Point(739, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 19;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(751, 15);
            this.label4.TabIndex = 20;
            this.label4.Text = "_________________________________________________________________________________" +
    "___________________________________________\r\n";
            // 
            // conmarca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(786, 504);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvmarca);
            this.Controls.Add(this.btcon);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbnome);
            this.Controls.Add(this.gbselecao);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "conmarca";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.conmarca_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.conmarca_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvmarca)).EndInit();
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbnome.ResumeLayout(false);
            this.gbnome.PerformLayout();
            this.gbselecao.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.DataGridView dgvmarca;
        public System.Windows.Forms.Button btcon;
        public System.Windows.Forms.GroupBox gbstatus;
        public System.Windows.Forms.GroupBox gbnome;
        public System.Windows.Forms.TextBox txtnome;
        public System.Windows.Forms.GroupBox gbselecao;
        public System.Windows.Forms.ComboBox cbcon;
        public System.Windows.Forms.RadioButton rbinativo;
        public System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
    }
}