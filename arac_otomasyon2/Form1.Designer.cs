namespace arac_otomasyon2
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.btn_connection = new System.Windows.Forms.Button();
            this.pnlsol = new System.Windows.Forms.Panel();
            this.pbGorsel = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlsol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGorsel)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Old Antic Decorative", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(12, 312);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "ARAÇ KİRALAMAK İÇİN LÜTFEN \r\nAŞAĞIDAKİ ALANA TIKLAYINIZ\r\n";
            // 
            // btn_connection
            // 
            this.btn_connection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btn_connection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_connection.ForeColor = System.Drawing.Color.Gray;
            this.btn_connection.Location = new System.Drawing.Point(16, 375);
            this.btn_connection.Name = "btn_connection";
            this.btn_connection.Size = new System.Drawing.Size(170, 48);
            this.btn_connection.TabIndex = 1;
            this.btn_connection.Text = "ARAÇ KİRALA➡️";
            this.btn_connection.UseVisualStyleBackColor = false;
            this.btn_connection.Click += new System.EventHandler(this.btn_connection_Click);
            // 
            // pnlsol
            // 
            this.pnlsol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.pnlsol.Controls.Add(this.label3);
            this.pnlsol.Controls.Add(this.label2);
            this.pnlsol.Controls.Add(this.label1);
            this.pnlsol.Controls.Add(this.btn_connection);
            this.pnlsol.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlsol.Location = new System.Drawing.Point(0, 0);
            this.pnlsol.Name = "pnlsol";
            this.pnlsol.Size = new System.Drawing.Size(460, 589);
            this.pnlsol.TabIndex = 2;
            // 
            // pbGorsel
            // 
            this.pbGorsel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbGorsel.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pbGorsel.ErrorImage")));
            this.pbGorsel.Image = ((System.Drawing.Image)(resources.GetObject("pbGorsel.Image")));
            this.pbGorsel.InitialImage = ((System.Drawing.Image)(resources.GetObject("pbGorsel.InitialImage")));
            this.pbGorsel.Location = new System.Drawing.Point(460, 0);
            this.pbGorsel.Name = "pbGorsel";
            this.pbGorsel.Size = new System.Drawing.Size(390, 589);
            this.pbGorsel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGorsel.TabIndex = 3;
            this.pbGorsel.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Old Antic Decorative", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(3, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(401, 36);
            this.label2.TabIndex = 2;
            this.label2.Text = "💎 ELMAS  ARAÇ  KİRALAMA";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Old Antic Decorative", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(3, 256);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(348, 56);
            this.label3.TabIndex = 3;
            this.label3.Text = "HOŞGELDİNİZ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(850, 589);
            this.Controls.Add(this.pbGorsel);
            this.Controls.Add(this.pnlsol);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ELMAS ARAÇ KİRALAMA";
            this.pnlsol.ResumeLayout(false);
            this.pnlsol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGorsel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_connection;
        private System.Windows.Forms.Panel pnlsol;
        private System.Windows.Forms.PictureBox pbGorsel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}

