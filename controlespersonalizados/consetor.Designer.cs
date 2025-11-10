
namespace controlespersonalizados
{
    partial class consetor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(consetor));
            this.gbselecao = new System.Windows.Forms.GroupBox();
            this.cbpesquisar = new System.Windows.Forms.ComboBox();
            this.gbnome = new System.Windows.Forms.GroupBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.gbstatus = new System.Windows.Forms.GroupBox();
            this.rbinativo = new System.Windows.Forms.RadioButton();
            this.rbativo = new System.Windows.Forms.RadioButton();
            this.btcad = new System.Windows.Forms.Button();
            this.dgvsetor = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbselecao.SuspendLayout();
            this.gbnome.SuspendLayout();
            this.gbstatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsetor)).BeginInit();
            this.SuspendLayout();
            // 
            // gbselecao
            // 
            this.gbselecao.Controls.Add(this.cbpesquisar);
            this.gbselecao.Location = new System.Drawing.Point(24, 76);
            this.gbselecao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbselecao.Name = "gbselecao";
            this.gbselecao.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbselecao.Size = new System.Drawing.Size(256, 92);
            this.gbselecao.TabIndex = 1;
            this.gbselecao.TabStop = false;
            this.gbselecao.Text = "SELEÇÃO DE CONSULTA";
            // 
            // cbpesquisar
            // 
            this.cbpesquisar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbpesquisar.FormattingEnabled = true;
            this.cbpesquisar.Location = new System.Drawing.Point(43, 40);
            this.cbpesquisar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbpesquisar.Name = "cbpesquisar";
            this.cbpesquisar.Size = new System.Drawing.Size(160, 28);
            this.cbpesquisar.TabIndex = 0;
            this.cbpesquisar.SelectedIndexChanged += new System.EventHandler(this.cbpesquisar_SelectedIndexChanged);
            // 
            // gbnome
            // 
            this.gbnome.Controls.Add(this.txtnome);
            this.gbnome.Location = new System.Drawing.Point(24, 178);
            this.gbnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Name = "gbnome";
            this.gbnome.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbnome.Size = new System.Drawing.Size(256, 92);
            this.gbnome.TabIndex = 2;
            this.gbnome.TabStop = false;
            this.gbnome.Text = "NOME";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(17, 40);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(220, 27);
            this.txtnome.TabIndex = 0;
            // 
            // gbstatus
            // 
            this.gbstatus.Controls.Add(this.rbinativo);
            this.gbstatus.Controls.Add(this.rbativo);
            this.gbstatus.Location = new System.Drawing.Point(24, 290);
            this.gbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Name = "gbstatus";
            this.gbstatus.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbstatus.Size = new System.Drawing.Size(256, 92);
            this.gbstatus.TabIndex = 3;
            this.gbstatus.TabStop = false;
            this.gbstatus.Text = "STATUS";
            // 
            // rbinativo
            // 
            this.rbinativo.AutoSize = true;
            this.rbinativo.Location = new System.Drawing.Point(132, 41);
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
            this.rbativo.Location = new System.Drawing.Point(43, 41);
            this.rbativo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbativo.Name = "rbativo";
            this.rbativo.Size = new System.Drawing.Size(67, 27);
            this.rbativo.TabIndex = 0;
            this.rbativo.TabStop = true;
            this.rbativo.Text = "ATIVO";
            this.rbativo.UseVisualStyleBackColor = true;
            // 
            // btcad
            // 
            this.btcad.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcad.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcad.ForeColor = System.Drawing.Color.Black;
            this.btcad.Location = new System.Drawing.Point(67, 424);
            this.btcad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcad.Name = "btcad";
            this.btcad.Size = new System.Drawing.Size(160, 50);
            this.btcad.TabIndex = 4;
            this.btcad.Text = "PESQUISAR";
            this.btcad.UseVisualStyleBackColor = true;
            this.btcad.Click += new System.EventHandler(this.btcad_Click);
            this.btcad.MouseLeave += new System.EventHandler(this.btcad_MouseLeave);
            this.btcad.MouseHover += new System.EventHandler(this.btcad_MouseHover);
            // 
            // dgvsetor
            // 
            this.dgvsetor.AllowUserToAddRows = false;
            this.dgvsetor.AllowUserToDeleteRows = false;
            this.dgvsetor.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Kanit", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvsetor.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvsetor.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvsetor.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvsetor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsetor.GridColor = System.Drawing.Color.DarkGray;
            this.dgvsetor.Location = new System.Drawing.Point(336, 76);
            this.dgvsetor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvsetor.MultiSelect = false;
            this.dgvsetor.Name = "dgvsetor";
            this.dgvsetor.ReadOnly = true;
            this.dgvsetor.RowHeadersVisible = false;
            this.dgvsetor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvsetor.Size = new System.Drawing.Size(461, 418);
            this.dgvsetor.TabIndex = 5;
            this.dgvsetor.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsetor_CellContentClick);
            this.dgvsetor.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsetor_CellDoubleClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(787, 15);
            this.label4.TabIndex = 11;
            this.label4.Text = "_________________________________________________________________________________" +
    "_________________________________________________";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(771, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 30);
            this.label2.TabIndex = 10;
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
            this.label1.Location = new System.Drawing.Point(19, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 30);
            this.label1.TabIndex = 9;
            this.label1.Text = "CONSULTA DE SETOR";
            // 
            // consetor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(822, 518);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgvsetor);
            this.Controls.Add(this.btcad);
            this.Controls.Add(this.gbstatus);
            this.Controls.Add(this.gbnome);
            this.Controls.Add(this.gbselecao);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "consetor";
            this.Text = "consetor";
            this.Load += new System.EventHandler(this.consetor_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.consetor_MouseDown);
            this.gbselecao.ResumeLayout(false);
            this.gbnome.ResumeLayout(false);
            this.gbnome.PerformLayout();
            this.gbstatus.ResumeLayout(false);
            this.gbstatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsetor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox gbselecao;
        private System.Windows.Forms.ComboBox cbpesquisar;
        private System.Windows.Forms.GroupBox gbnome;
        private System.Windows.Forms.TextBox txtnome;
        private System.Windows.Forms.GroupBox gbstatus;
        private System.Windows.Forms.RadioButton rbinativo;
        private System.Windows.Forms.RadioButton rbativo;
        private System.Windows.Forms.Button btcad;
        private System.Windows.Forms.DataGridView dgvsetor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}