namespace arac_otomasyon2
{
    partial class Form_User_Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_User_Login));
            this.customer_name = new System.Windows.Forms.Label();
            this.customer_surname = new System.Windows.Forms.Label();
            this.customer_age = new System.Windows.Forms.Label();
            this.gender_id = new System.Windows.Forms.Label();
            this.city_id = new System.Windows.Forms.Label();
            this.customer_tel = new System.Windows.Forms.Label();
            this.customer_mail = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.txt_age = new System.Windows.Forms.TextBox();
            this.txt_mail = new System.Windows.Forms.TextBox();
            this.txt_surname = new System.Windows.Forms.TextBox();
            this.txt_drive_license_no = new System.Windows.Forms.TextBox();
            this.combo_gender = new System.Windows.Forms.ComboBox();
            this.combo_city = new System.Windows.Forms.ComboBox();
            this.masked_tel = new System.Windows.Forms.MaskedTextBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_select = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_starting_update = new System.Windows.Forms.Button();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.btn_araclar_gecis = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // customer_name
            // 
            this.customer_name.AutoSize = true;
            this.customer_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.customer_name.ForeColor = System.Drawing.Color.Gray;
            this.customer_name.Location = new System.Drawing.Point(28, 279);
            this.customer_name.Name = "customer_name";
            this.customer_name.Size = new System.Drawing.Size(61, 16);
            this.customer_name.TabIndex = 0;
            this.customer_name.Text = "İSMİNİZ";
            this.customer_name.Click += new System.EventHandler(this.customer_name_Click);
            // 
            // customer_surname
            // 
            this.customer_surname.AutoSize = true;
            this.customer_surname.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.customer_surname.ForeColor = System.Drawing.Color.Gray;
            this.customer_surname.Location = new System.Drawing.Point(317, 279);
            this.customer_surname.Name = "customer_surname";
            this.customer_surname.Size = new System.Drawing.Size(92, 16);
            this.customer_surname.TabIndex = 1;
            this.customer_surname.Text = "SOYİSMİNİZ";
            // 
            // customer_age
            // 
            this.customer_age.AutoSize = true;
            this.customer_age.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.customer_age.ForeColor = System.Drawing.Color.Gray;
            this.customer_age.Location = new System.Drawing.Point(28, 369);
            this.customer_age.Name = "customer_age";
            this.customer_age.Size = new System.Drawing.Size(65, 16);
            this.customer_age.TabIndex = 2;
            this.customer_age.Text = "YAŞINIZ";
            // 
            // gender_id
            // 
            this.gender_id.AutoSize = true;
            this.gender_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gender_id.ForeColor = System.Drawing.Color.Gray;
            this.gender_id.Location = new System.Drawing.Point(317, 369);
            this.gender_id.Name = "gender_id";
            this.gender_id.Size = new System.Drawing.Size(104, 16);
            this.gender_id.TabIndex = 3;
            this.gender_id.Text = "CİNSİYETİNİZ";
            // 
            // city_id
            // 
            this.city_id.AutoSize = true;
            this.city_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.city_id.ForeColor = System.Drawing.Color.Gray;
            this.city_id.Location = new System.Drawing.Point(28, 458);
            this.city_id.Name = "city_id";
            this.city_id.Size = new System.Drawing.Size(77, 16);
            this.city_id.TabIndex = 4;
            this.city_id.Text = "ŞEHRİNİZ";
            // 
            // customer_tel
            // 
            this.customer_tel.AutoSize = true;
            this.customer_tel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.customer_tel.ForeColor = System.Drawing.Color.Gray;
            this.customer_tel.Location = new System.Drawing.Point(317, 463);
            this.customer_tel.Name = "customer_tel";
            this.customer_tel.Size = new System.Drawing.Size(169, 16);
            this.customer_tel.TabIndex = 5;
            this.customer_tel.Text = "TELEFON NUMARANIZ";
            // 
            // customer_mail
            // 
            this.customer_mail.AutoSize = true;
            this.customer_mail.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.customer_mail.ForeColor = System.Drawing.Color.Gray;
            this.customer_mail.Location = new System.Drawing.Point(28, 551);
            this.customer_mail.Name = "customer_mail";
            this.customer_mail.Size = new System.Drawing.Size(125, 16);
            this.customer_mail.TabIndex = 6;
            this.customer_mail.Text = "MAİL ADRESİNİZ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.Gray;
            this.label8.Location = new System.Drawing.Point(317, 552);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(231, 16);
            this.label8.TabIndex = 7;
            this.label8.Text = "SÜRÜCÜ BELGESİ NUMARANIZ";
            // 
            // txt_name
            // 
            this.txt_name.BackColor = System.Drawing.Color.White;
            this.txt_name.Location = new System.Drawing.Point(31, 298);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(242, 22);
            this.txt_name.TabIndex = 8;
            this.txt_name.TextChanged += new System.EventHandler(this.txt_name_TextChanged);
            // 
            // txt_age
            // 
            this.txt_age.Location = new System.Drawing.Point(31, 388);
            this.txt_age.Name = "txt_age";
            this.txt_age.Size = new System.Drawing.Size(242, 22);
            this.txt_age.TabIndex = 9;
            // 
            // txt_mail
            // 
            this.txt_mail.Location = new System.Drawing.Point(31, 570);
            this.txt_mail.Name = "txt_mail";
            this.txt_mail.Size = new System.Drawing.Size(242, 22);
            this.txt_mail.TabIndex = 10;
            // 
            // txt_surname
            // 
            this.txt_surname.Location = new System.Drawing.Point(320, 298);
            this.txt_surname.Name = "txt_surname";
            this.txt_surname.Size = new System.Drawing.Size(242, 22);
            this.txt_surname.TabIndex = 11;
            // 
            // txt_drive_license_no
            // 
            this.txt_drive_license_no.Location = new System.Drawing.Point(320, 570);
            this.txt_drive_license_no.Name = "txt_drive_license_no";
            this.txt_drive_license_no.Size = new System.Drawing.Size(242, 22);
            this.txt_drive_license_no.TabIndex = 12;
            // 
            // combo_gender
            // 
            this.combo_gender.FormattingEnabled = true;
            this.combo_gender.Location = new System.Drawing.Point(320, 388);
            this.combo_gender.Name = "combo_gender";
            this.combo_gender.Size = new System.Drawing.Size(242, 24);
            this.combo_gender.TabIndex = 13;
            // 
            // combo_city
            // 
            this.combo_city.FormattingEnabled = true;
            this.combo_city.Location = new System.Drawing.Point(31, 477);
            this.combo_city.Name = "combo_city";
            this.combo_city.Size = new System.Drawing.Size(242, 24);
            this.combo_city.TabIndex = 14;
            // 
            // masked_tel
            // 
            this.masked_tel.Location = new System.Drawing.Point(320, 482);
            this.masked_tel.Mask = "(999) 000-0000";
            this.masked_tel.Name = "masked_tel";
            this.masked_tel.Size = new System.Drawing.Size(242, 22);
            this.masked_tel.TabIndex = 15;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_save.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_save.ForeColor = System.Drawing.Color.Gray;
            this.btn_save.Location = new System.Drawing.Point(20, 32);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(145, 75);
            this.btn_save.TabIndex = 16;
            this.btn_save.Text = "➕KAYDOL";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1261, 245);
            this.dataGridView1.TabIndex = 17;
            // 
            // btn_select
            // 
            this.btn_select.BackColor = System.Drawing.Color.Transparent;
            this.btn_select.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_select.ForeColor = System.Drawing.Color.Gray;
            this.btn_select.Location = new System.Drawing.Point(298, 37);
            this.btn_select.Name = "btn_select";
            this.btn_select.Size = new System.Drawing.Size(132, 75);
            this.btn_select.TabIndex = 18;
            this.btn_select.Text = "♻️LİSTELE\n";
            this.btn_select.UseVisualStyleBackColor = false;
            this.btn_select.Click += new System.EventHandler(this.btn_select_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btn_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_delete.ForeColor = System.Drawing.Color.Gray;
            this.btn_delete.Location = new System.Drawing.Point(298, 128);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(132, 75);
            this.btn_delete.TabIndex = 19;
            this.btn_delete.Text = "🗑️SİL";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_update.ForeColor = System.Drawing.Color.Gray;
            this.btn_update.Location = new System.Drawing.Point(20, 133);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(145, 75);
            this.btn_update.TabIndex = 20;
            this.btn_update.Text = "✏️GÜNCELLE";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_starting_update
            // 
            this.btn_starting_update.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_starting_update.ForeColor = System.Drawing.Color.Gray;
            this.btn_starting_update.Location = new System.Drawing.Point(81, 214);
            this.btn_starting_update.Name = "btn_starting_update";
            this.btn_starting_update.Size = new System.Drawing.Size(309, 56);
            this.btn_starting_update.TabIndex = 21;
            this.btn_starting_update.Text = "📄 GÜNCELLEMEYİ BAŞLAT";
            this.btn_starting_update.UseVisualStyleBackColor = true;
            this.btn_starting_update.Click += new System.EventHandler(this.button4_Click);
            // 
            // groupBox
            // 
            this.groupBox.BackColor = System.Drawing.Color.Transparent;
            this.groupBox.Controls.Add(this.btn_delete);
            this.groupBox.Controls.Add(this.btn_select);
            this.groupBox.Controls.Add(this.btn_save);
            this.groupBox.Controls.Add(this.btn_update);
            this.groupBox.Controls.Add(this.btn_starting_update);
            this.groupBox.Location = new System.Drawing.Point(682, 298);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(488, 294);
            this.groupBox.TabIndex = 22;
            this.groupBox.TabStop = false;
            // 
            // btn_araclar_gecis
            // 
            this.btn_araclar_gecis.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_araclar_gecis.ForeColor = System.Drawing.Color.Gray;
            this.btn_araclar_gecis.Location = new System.Drawing.Point(881, 613);
            this.btn_araclar_gecis.Name = "btn_araclar_gecis";
            this.btn_araclar_gecis.Size = new System.Drawing.Size(289, 47);
            this.btn_araclar_gecis.TabIndex = 23;
            this.btn_araclar_gecis.Text = "ARAÇ İŞLEMLERİNE GEÇİNİZ";
            this.btn_araclar_gecis.UseVisualStyleBackColor = true;
            this.btn_araclar_gecis.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form_User_Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1328, 692);
            this.Controls.Add(this.btn_araclar_gecis);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.masked_tel);
            this.Controls.Add(this.combo_city);
            this.Controls.Add(this.combo_gender);
            this.Controls.Add(this.txt_drive_license_no);
            this.Controls.Add(this.txt_surname);
            this.Controls.Add(this.txt_mail);
            this.Controls.Add(this.txt_age);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.customer_mail);
            this.Controls.Add(this.customer_tel);
            this.Controls.Add(this.city_id);
            this.Controls.Add(this.gender_id);
            this.Controls.Add(this.customer_age);
            this.Controls.Add(this.customer_surname);
            this.Controls.Add(this.customer_name);
            this.Name = "Form_User_Login";
            this.Text = "Form_User_Login";
            this.Load += new System.EventHandler(this.Form_User_Login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label customer_name;
        private System.Windows.Forms.Label customer_surname;
        private System.Windows.Forms.Label customer_age;
        private System.Windows.Forms.Label gender_id;
        private System.Windows.Forms.Label city_id;
        private System.Windows.Forms.Label customer_tel;
        private System.Windows.Forms.Label customer_mail;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.TextBox txt_age;
        private System.Windows.Forms.TextBox txt_mail;
        private System.Windows.Forms.TextBox txt_surname;
        private System.Windows.Forms.TextBox txt_drive_license_no;
        private System.Windows.Forms.ComboBox combo_gender;
        private System.Windows.Forms.ComboBox combo_city;
        private System.Windows.Forms.MaskedTextBox masked_tel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_select;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_starting_update;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.Button btn_araclar_gecis;
    }
}