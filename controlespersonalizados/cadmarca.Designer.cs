
namespace controlespersonalizados
{
    partial class cadmarca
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cadmarca));
            this.txtcod = new System.Windows.Forms.TextBox();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbstatus = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lbdatacad = new System.Windows.Forms.Label();
            this.btcad = new System.Windows.Forms.Button();
            this.btdelete = new System.Windows.Forms.Button();
            this.btupdate = new System.Windows.Forms.Button();
            this.lbtitulo = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtcod
            // 
            this.txtcod.Location = new System.Drawing.Point(151, 121);
            this.txtcod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtcod.Name = "txtcod";
            this.txtcod.ReadOnly = true;
            this.txtcod.Size = new System.Drawing.Size(47, 27);
            this.txtcod.TabIndex = 1;
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(151, 172);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.MaxLength = 30;
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(199, 27);
            this.txtnome.TabIndex = 2;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(86, 125);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "CÓDIGO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(86, 177);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "*NOME";
            // 
            // cbstatus
            // 
            this.cbstatus.AutoSize = true;
            this.cbstatus.Checked = true;
            this.cbstatus.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbstatus.Enabled = false;
            this.cbstatus.Location = new System.Drawing.Point(160, 233);
            this.cbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbstatus.Name = "cbstatus";
            this.cbstatus.Size = new System.Drawing.Size(68, 27);
            this.cbstatus.TabIndex = 5;
            this.cbstatus.Text = "ATIVO";
            this.cbstatus.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(86, 233);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "STATUS";
            // 
            // lbdatacad
            // 
            this.lbdatacad.AutoSize = true;
            this.lbdatacad.Location = new System.Drawing.Point(105, 314);
            this.lbdatacad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbdatacad.Name = "lbdatacad";
            this.lbdatacad.Size = new System.Drawing.Size(212, 23);
            this.lbdatacad.TabIndex = 8;
            this.lbdatacad.Text = "Data de  Cadastro: 00/00/0000";
            // 
            // btcad
            // 
            this.btcad.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcad.Font = new System.Drawing.Font("Kanit", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcad.Location = new System.Drawing.Point(35, 386);
            this.btcad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcad.Name = "btcad";
            this.btcad.Size = new System.Drawing.Size(108, 38);
            this.btcad.TabIndex = 9;
            this.btcad.Text = "CADASTRAR";
            this.btcad.UseVisualStyleBackColor = true;
            this.btcad.Click += new System.EventHandler(this.btcad_Click);
            // 
            // btdelete
            // 
            this.btdelete.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btdelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btdelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btdelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btdelete.Font = new System.Drawing.Font("Kanit", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btdelete.Location = new System.Drawing.Point(267, 386);
            this.btdelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btdelete.Name = "btdelete";
            this.btdelete.Size = new System.Drawing.Size(108, 38);
            this.btdelete.TabIndex = 10;
            this.btdelete.Text = "EXCLUIR";
            this.btdelete.UseVisualStyleBackColor = true;
            this.btdelete.Click += new System.EventHandler(this.btdelete_Click);
            // 
            // btupdate
            // 
            this.btupdate.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btupdate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btupdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btupdate.Font = new System.Drawing.Font("Kanit", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btupdate.Location = new System.Drawing.Point(151, 386);
            this.btupdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btupdate.Name = "btupdate";
            this.btupdate.Size = new System.Drawing.Size(108, 38);
            this.btupdate.TabIndex = 11;
            this.btupdate.Text = "ATUALIZAR";
            this.btupdate.UseVisualStyleBackColor = true;
            this.btupdate.Click += new System.EventHandler(this.btupdate_Click);
            // 
            // lbtitulo
            // 
            this.lbtitulo.AutoSize = true;
            this.lbtitulo.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtitulo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbtitulo.Location = new System.Drawing.Point(7, 9);
            this.lbtitulo.Name = "lbtitulo";
            this.lbtitulo.Size = new System.Drawing.Size(197, 30);
            this.lbtitulo.TabIndex = 40;
            this.lbtitulo.Text = "CADASTRO DE MARCA";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(392, 9);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(26, 30);
            this.label20.TabIndex = 41;
            this.label20.Text = "X";
            this.label20.Click += new System.EventHandler(this.label20_Click);
            this.label20.MouseLeave += new System.EventHandler(this.label20_MouseLeave);
            this.label20.MouseHover += new System.EventHandler(this.label20_MouseHover);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(9, 31);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(409, 15);
            this.label19.TabIndex = 42;
            this.label19.Text = "___________________________________________________________________";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Kanit", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(9, 46);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(203, 17);
            this.label17.TabIndex = 43;
            this.label17.Text = "Todos os campos com * são obrigatórios";
            // 
            // cadmarca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(429, 448);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.lbtitulo);
            this.Controls.Add(this.btupdate);
            this.Controls.Add(this.btdelete);
            this.Controls.Add(this.btcad);
            this.Controls.Add(this.lbdatacad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbstatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtnome);
            this.Controls.Add(this.txtcod);
            this.Font = new System.Drawing.Font("Kanit", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "cadmarca";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.cadmarca_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cadmarca_MouseDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Button btdelete;
        public System.Windows.Forms.Button btupdate;
        public System.Windows.Forms.TextBox txtcod;
        public System.Windows.Forms.TextBox txtnome;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.CheckBox cbstatus;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label lbdatacad;
        public System.Windows.Forms.Button btcad;
        private System.Windows.Forms.Label lbtitulo;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label17;
    }
}