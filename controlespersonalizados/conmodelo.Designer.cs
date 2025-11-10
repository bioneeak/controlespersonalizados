
namespace controlespersonalizados
{
    partial class conmodelo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(conmodelo));
            this.dgvmodelo = new System.Windows.Forms.DataGridView();
            this.btcon = new System.Windows.Forms.Button();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.gbnome = new System.Windows.Forms.GroupBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.gbselecao = new System.Windows.Forms.GroupBox();
            this.cbcon = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmodelo)).BeginInit();
            this.gbstatus.SuspendLayout();
            this.gbnome.SuspendLayout();
            this.gbselecao.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvmodelo
            // 
            this.dgvmodelo.AllowUserToAddRows = false;
            this.dgvmodelo.AllowUserToDeleteRows = false;
            this.dgvmodelo.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Kanit", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvmodelo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvmodelo.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvmodelo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvmodelo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmodelo.GridColor = System.Drawing.Color.DarkGray;
            this.dgvmodelo.Location = new System.Drawing.Point(361, 74);
            this.dgvmodelo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvmodelo.MultiSelect = false;
            this.dgvmodelo.Name = "dgvmodelo";
            this.dgvmodelo.ReadOnly = true;
            this.dgvmodelo.RowHeadersVisible = false;
            this.dgvmodelo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvmodelo.Size = new System.Drawing.Size(402, 401);
            this.dgvmodelo.TabIndex = 11;
            this.dgvmodelo.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvmodelo_CellMouseDoubleClick);
            // 
            // btcon
            // 
            this.btcon.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcon.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcon.Location = new System.Drawing.Point(90, 428);
            this.btcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcon.Name = "btcon";
            this.btcon.Size = new System.Drawing.Size(160, 47);
            this.btcon.TabIndex = 10;
            this.btcon.Text = "PESQUISAR";
            this.btcon.UseVisualStyleBackColor = true;
            this.btcon.Click += new System.EventHandler(this.btcon_Click);
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(15, 280);
            this.gbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Size = new System.Drawing.Size(319, 93);
            this.gbstatus.TabIndex = 9;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "STATUS";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(164, 42);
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
            this.rbativo.Location = new System.Drawing.Point(79, 42);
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
            this.gbnome.Location = new System.Drawing.Point(15, 177);
            this.gbnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Name = "gbnome";
            this.gbnome.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Size = new System.Drawing.Size(319, 93);
            this.gbnome.TabIndex = 8;
            this.gbnome.TabStop = false;
            this.gbnome.Text = "NOME";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(31, 42);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.MaxLength = 30;
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(249, 27);
            this.txtnome.TabIndex = 0;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // gbselecao
            // 
            this.gbselecao.Controls.Add(this.cbcon);
            this.gbselecao.Location = new System.Drawing.Point(15, 74);
            this.gbselecao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbselecao.Name = "gbselecao";
            this.gbselecao.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbselecao.Size = new System.Drawing.Size(319, 93);
            this.gbselecao.TabIndex = 7;
            this.gbselecao.TabStop = false;
            this.gbselecao.Text = "SELEÇÃO DE CONSULTA";
            // 
            // cbcon
            // 
            this.cbcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbcon.FormattingEnabled = true;
            this.cbcon.Location = new System.Drawing.Point(78, 44);
            this.cbcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbcon.Name = "cbcon";
            this.cbcon.Size = new System.Drawing.Size(160, 28);
            this.cbcon.TabIndex = 0;
            this.cbcon.SelectedIndexChanged += new System.EventHandler(this.cbcon_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(751, 15);
            this.label4.TabIndex = 23;
            this.label4.Text = "_________________________________________________________________________________" +
    "___________________________________________\r\n";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F);
            this.label2.Location = new System.Drawing.Point(737, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 22;
            this.label2.Text = "X";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(10, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 30);
            this.label1.TabIndex = 21;
            this.label1.Text = "CONSULTA DE MODELO";
            // 
            // conmodelo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(785, 495);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvmodelo);
            this.Controls.Add(this.btcon);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbnome);
            this.Controls.Add(this.gbselecao);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "conmodelo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "conmodelo";
            this.Load += new System.EventHandler(this.conmodelo_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.conmodelo_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvmodelo)).EndInit();
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            this.gbnome.ResumeLayout(false);
            this.gbnome.PerformLayout();
            this.gbselecao.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvmodelo;
        private System.Windows.Forms.Button btcon;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.GroupBox gbnome;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.GroupBox gbselecao;
        private System.Windows.Forms.ComboBox cbcon;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}