namespace arac_otomasyon2
{
    partial class Form_Istatistikler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Istatistikler));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_en_pahali_arac = new System.Windows.Forms.Button();
            this.btn_en_cok_kiralayan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(776, 191);
            this.dataGridView1.TabIndex = 0;
            // 
            // btn_en_pahali_arac
            // 
            this.btn_en_pahali_arac.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_en_pahali_arac.ForeColor = System.Drawing.Color.Gray;
            this.btn_en_pahali_arac.Location = new System.Drawing.Point(160, 238);
            this.btn_en_pahali_arac.Name = "btn_en_pahali_arac";
            this.btn_en_pahali_arac.Size = new System.Drawing.Size(487, 62);
            this.btn_en_pahali_arac.TabIndex = 3;
            this.btn_en_pahali_arac.Text = "EN PAHALI ARACI GÖSTER";
            this.btn_en_pahali_arac.UseVisualStyleBackColor = true;
            this.btn_en_pahali_arac.Click += new System.EventHandler(this.btn_en_pahali_arac_Click_1);
            // 
            // btn_en_cok_kiralayan
            // 
            this.btn_en_cok_kiralayan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_en_cok_kiralayan.ForeColor = System.Drawing.Color.Gray;
            this.btn_en_cok_kiralayan.Location = new System.Drawing.Point(160, 328);
            this.btn_en_cok_kiralayan.Name = "btn_en_cok_kiralayan";
            this.btn_en_cok_kiralayan.Size = new System.Drawing.Size(487, 60);
            this.btn_en_cok_kiralayan.TabIndex = 4;
            this.btn_en_cok_kiralayan.Text = "EN ÇOK KİRALAYAN MÜŞTERİYİ GÖSTER";
            this.btn_en_cok_kiralayan.UseVisualStyleBackColor = true;
            this.btn_en_cok_kiralayan.Click += new System.EventHandler(this.btn_en_cok_kiralayan_Click_1);
            // 
            // Form_Istatistikler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(799, 461);
            this.Controls.Add(this.btn_en_cok_kiralayan);
            this.Controls.Add(this.btn_en_pahali_arac);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form_Istatistikler";
            this.Text = "Form_Istatistikler";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_en_pahali_arac;
        private System.Windows.Forms.Button btn_en_cok_kiralayan;
    }
}