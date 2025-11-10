
namespace controlespersonalizados
{
    partial class cadmodelo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cadmodelo));
            this.btcad = new System.Windows.Forms.Button();
            this.lbdatacad = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbstatus = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtnome = new System.Windows.Forms.TextBox();
            this.txtcod = new System.Windows.Forms.TextBox();
            this.btdelete = new System.Windows.Forms.Button();
            this.btupdate = new System.Windows.Forms.Button();
            this.lbtitulo = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btcad
            // 
            this.btcad.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btcad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btcad.Font = new System.Drawing.Font("Kanit", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcad.Location = new System.Drawing.Point(18, 367);
            this.btcad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btcad.Name = "btcad";
            this.btcad.Size = new System.Drawing.Size(118, 40);
            this.btcad.TabIndex = 20;
            this.btcad.Text = "CADASTRAR";
            this.btcad.UseVisualStyleBackColor = true;
            this.btcad.Click += new System.EventHandler(this.btcad_Click);
            // 
            // lbdatacad
            // 
            this.lbdatacad.AutoSize = true;
            this.lbdatacad.Location = new System.Drawing.Point(93, 291);
            this.lbdatacad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbdatacad.Name = "lbdatacad";
            this.lbdatacad.Size = new System.Drawing.Size(209, 23);
            this.lbdatacad.TabIndex = 19;
            this.lbdatacad.Text = "Data de Cadastro: 00/00/0000";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(82, 231);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 23);
            this.label4.TabIndex = 17;
            this.label4.Text = "STATUS";
            // 
            // cbstatus
            // 
            this.cbstatus.AutoSize = true;
            this.cbstatus.Checked = true;
            this.cbstatus.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbstatus.Enabled = false;
            this.cbstatus.Location = new System.Drawing.Point(158, 229);
            this.cbstatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbstatus.Name = "cbstatus";
            this.cbstatus.Size = new System.Drawing.Size(68, 27);
            this.cbstatus.TabIndex = 16;
            this.cbstatus.Text = "ATIVO";
            this.cbstatus.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(81, 171);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 23);
            this.label3.TabIndex = 15;
            this.label3.Text = "*NOME";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(81, 135);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 23);
            this.label2.TabIndex = 14;
            this.label2.Text = "CÓDIGO";
            // 
            // txtnome
            // 
            this.txtnome.Location = new System.Drawing.Point(147, 167);
            this.txtnome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtnome.MaxLength = 30;
            this.txtnome.Name = "txtnome";
            this.txtnome.Size = new System.Drawing.Size(171, 27);
            this.txtnome.TabIndex = 13;
            this.txtnome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnome_KeyPress);
            // 
            // txtcod
            // 
            this.txtcod.Location = new System.Drawing.Point(147, 130);
            this.txtcod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtcod.Name = "txtcod";
            this.txtcod.ReadOnly = true;
            this.txtcod.Size = new System.Drawing.Size(47, 27);
            this.txtcod.TabIndex = 12;
            // 
            // btdelete
            // 
            this.btdelete.Enabled = false;
            this.btdelete.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btdelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btdelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btdelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btdelete.Font = new System.Drawing.Font("Kanit", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btdelete.Location = new System.Drawing.Point(270, 367);
            this.btdelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btdelete.Name = "btdelete";
            this.btdelete.Size = new System.Drawing.Size(118, 40);
            this.btdelete.TabIndex = 21;
            this.btdelete.Text = "EXCLUIR";
            this.btdelete.UseVisualStyleBackColor = true;
            this.btdelete.Click += new System.EventHandler(this.btdelete_Click);
            // 
            // btupdate
            // 
            this.btupdate.Enabled = false;
            this.btupdate.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btupdate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DodgerBlue;
            this.btupdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btupdate.Font = new System.Drawing.Font("Kanit", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btupdate.Location = new System.Drawing.Point(144, 367);
            this.btupdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btupdate.Name = "btupdate";
            this.btupdate.Size = new System.Drawing.Size(118, 40);
            this.btupdate.TabIndex = 22;
            this.btupdate.Text = "ATUALIZAR";
            this.btupdate.UseVisualStyleBackColor = true;
            this.btupdate.Click += new System.EventHandler(this.btupdate_Click);
            // 
            // lbtitulo
            // 
            this.lbtitulo.AutoSize = true;
            this.lbtitulo.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtitulo.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lbtitulo.Location = new System.Drawing.Point(5, 9);
            this.lbtitulo.Name = "lbtitulo";
            this.lbtitulo.Size = new System.Drawing.Size(206, 30);
            this.lbtitulo.TabIndex = 40;
            this.lbtitulo.Text = "CADASTRO DE MODELO";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Kanit", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(363, 9);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(26, 30);
            this.label20.TabIndex = 41;
            this.label20.Text = "X";
            this.label20.Click += new System.EventHandler(this.label20_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(7, 31);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(385, 30);
            this.label19.TabIndex = 42;
            this.label19.Text = "_______________________________________________________________\r\n\r\n";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Kanit", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(7, 46);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(203, 17);
            this.label17.TabIndex = 43;
            this.label17.Text = "Todos os campos com * são obrigatórios";
            // 
            // cadmodelo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(401, 435);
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
            this.Name = "cadmodelo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.cadmodelo_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.cadmodelo_MouseDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Button btdelete;
        public System.Windows.Forms.Button btupdate;
        public System.Windows.Forms.Button btcad;
        public System.Windows.Forms.Label lbdatacad;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.CheckBox cbstatus;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtnome;
        public System.Windows.Forms.TextBox txtcod;
        private System.Windows.Forms.Label lbtitulo;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label17;
    }
}