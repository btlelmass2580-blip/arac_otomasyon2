namespace arac_otomasyon2
{
    partial class Form_Kiralama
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Kiralama));
            this.elmaS2ARAÇDataSet1 = new arac_otomasyon2.ELMAS2ARAÇDataSet();
            this.elmaS2ARAÇDataSet2 = new arac_otomasyon2.ELMAS2ARAÇDataSet();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_calculate = new System.Windows.Forms.Button();
            this.combo_customer = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_rent_date = new System.Windows.Forms.DateTimePicker();
            this.txt_total_days = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.combo_car = new System.Windows.Forms.ComboBox();
            this.dtp_return_date = new System.Windows.Forms.DateTimePicker();
            this.txt_total_price = new System.Windows.Forms.TextBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_select = new System.Windows.Forms.Button();
            this.btn_starting_update = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.elmaS2ARAÇDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.elmaS2ARAÇDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // elmaS2ARAÇDataSet1
            // 
            this.elmaS2ARAÇDataSet1.DataSetName = "ELMAS2ARAÇDataSet";
            this.elmaS2ARAÇDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // elmaS2ARAÇDataSet2
            // 
            this.elmaS2ARAÇDataSet2.DataSetName = "ELMAS2ARAÇDataSet";
            this.elmaS2ARAÇDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1239, 278);
            this.dataGridView1.TabIndex = 0;
            // 
            // btn_calculate
            // 
            this.btn_calculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_calculate.ForeColor = System.Drawing.Color.Gray;
            this.btn_calculate.Location = new System.Drawing.Point(276, 191);
            this.btn_calculate.Name = "btn_calculate";
            this.btn_calculate.Size = new System.Drawing.Size(188, 60);
            this.btn_calculate.TabIndex = 1;
            this.btn_calculate.Text = "TUTAR HESAPLA";
            this.btn_calculate.UseVisualStyleBackColor = true;
            this.btn_calculate.Click += new System.EventHandler(this.btn_calculate_Click_1);
            // 
            // combo_customer
            // 
            this.combo_customer.FormattingEnabled = true;
            this.combo_customer.Location = new System.Drawing.Point(31, 339);
            this.combo_customer.Name = "combo_customer";
            this.combo_customer.Size = new System.Drawing.Size(238, 24);
            this.combo_customer.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(28, 320);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "MÜŞTERİ SEÇİNİZ";
            // 
            // dtp_rent_date
            // 
            this.dtp_rent_date.Location = new System.Drawing.Point(31, 431);
            this.dtp_rent_date.Name = "dtp_rent_date";
            this.dtp_rent_date.Size = new System.Drawing.Size(238, 22);
            this.dtp_rent_date.TabIndex = 4;
            // 
            // txt_total_days
            // 
            this.txt_total_days.Location = new System.Drawing.Point(31, 523);
            this.txt_total_days.Name = "txt_total_days";
            this.txt_total_days.Size = new System.Drawing.Size(238, 22);
            this.txt_total_days.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(416, 320);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "ARAÇ SEÇİNİZ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(28, 412);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "ALIŞ TARİHİ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(416, 412);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "TESLİM TARİHİ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.Gray;
            this.label5.Location = new System.Drawing.Point(28, 504);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "TOPLAM GÜN";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(416, 507);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(124, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "TOPLAM TUTAR";
            // 
            // combo_car
            // 
            this.combo_car.FormattingEnabled = true;
            this.combo_car.Location = new System.Drawing.Point(419, 339);
            this.combo_car.Name = "combo_car";
            this.combo_car.Size = new System.Drawing.Size(238, 24);
            this.combo_car.TabIndex = 11;
            // 
            // dtp_return_date
            // 
            this.dtp_return_date.Location = new System.Drawing.Point(419, 431);
            this.dtp_return_date.Name = "dtp_return_date";
            this.dtp_return_date.Size = new System.Drawing.Size(238, 22);
            this.dtp_return_date.TabIndex = 12;
            // 
            // txt_total_price
            // 
            this.txt_total_price.Location = new System.Drawing.Point(419, 530);
            this.txt_total_price.Name = "txt_total_price";
            this.txt_total_price.Size = new System.Drawing.Size(238, 22);
            this.txt_total_price.TabIndex = 13;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_save.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_save.ForeColor = System.Drawing.Color.Gray;
            this.btn_save.Location = new System.Drawing.Point(58, 31);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(121, 59);
            this.btn_save.TabIndex = 14;
            this.btn_save.Text = "KİRALA";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click_1);
            // 
            // btn_select
            // 
            this.btn_select.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_select.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_select.ForeColor = System.Drawing.Color.Gray;
            this.btn_select.Location = new System.Drawing.Point(266, 101);
            this.btn_select.Name = "btn_select";
            this.btn_select.Size = new System.Drawing.Size(121, 59);
            this.btn_select.TabIndex = 15;
            this.btn_select.Text = "LİSTELE";
            this.btn_select.UseVisualStyleBackColor = false;
            this.btn_select.Click += new System.EventHandler(this.btn_select_Click_1);
            // 
            // btn_starting_update
            // 
            this.btn_starting_update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_starting_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_starting_update.ForeColor = System.Drawing.Color.Gray;
            this.btn_starting_update.Location = new System.Drawing.Point(20, 191);
            this.btn_starting_update.Name = "btn_starting_update";
            this.btn_starting_update.Size = new System.Drawing.Size(200, 60);
            this.btn_starting_update.TabIndex = 16;
            this.btn_starting_update.Text = "GÜNCELLEME BAŞLAT";
            this.btn_starting_update.UseVisualStyleBackColor = false;
            this.btn_starting_update.Click += new System.EventHandler(this.btn_starting_update_Click_1);
            // 
            // btn_update
            // 
            this.btn_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_update.ForeColor = System.Drawing.Color.Gray;
            this.btn_update.Location = new System.Drawing.Point(266, 34);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(121, 56);
            this.btn_update.TabIndex = 17;
            this.btn_update.Text = "GÜNCELLE";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click_1);
            // 
            // btn_delete
            // 
            this.btn_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_delete.ForeColor = System.Drawing.Color.Gray;
            this.btn_delete.Location = new System.Drawing.Point(58, 101);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(121, 59);
            this.btn_delete.TabIndex = 18;
            this.btn_delete.Text = "SİL";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click_1);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.Gray;
            this.button1.Location = new System.Drawing.Point(809, 626);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(442, 47);
            this.button1.TabIndex = 19;
            this.button1.Text = "İSTATİSTİKLERİ GÖRMEK İÇİN TIKLAYINIZ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btn_calculate);
            this.groupBox1.Controls.Add(this.btn_save);
            this.groupBox1.Controls.Add(this.btn_delete);
            this.groupBox1.Controls.Add(this.btn_select);
            this.groupBox1.Controls.Add(this.btn_update);
            this.groupBox1.Controls.Add(this.btn_starting_update);
            this.groupBox1.Location = new System.Drawing.Point(762, 320);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(489, 268);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            // 
            // Form_Kiralama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1263, 685);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txt_total_price);
            this.Controls.Add(this.dtp_return_date);
            this.Controls.Add(this.combo_car);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_total_days);
            this.Controls.Add(this.dtp_rent_date);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.combo_customer);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form_Kiralama";
            this.Text = "Form_Kiralama";
            this.Load += new System.EventHandler(this.Form_Kiralama_Load);
            ((System.ComponentModel.ISupportInitialize)(this.elmaS2ARAÇDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.elmaS2ARAÇDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ELMAS2ARAÇDataSet elmaS2ARAÇDataSet1;
        private ELMAS2ARAÇDataSet elmaS2ARAÇDataSet2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_calculate;
        private System.Windows.Forms.ComboBox combo_customer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_rent_date;
        private System.Windows.Forms.TextBox txt_total_days;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox combo_car;
        private System.Windows.Forms.DateTimePicker dtp_return_date;
        private System.Windows.Forms.TextBox txt_total_price;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_select;
        private System.Windows.Forms.Button btn_starting_update;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}