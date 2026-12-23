using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;


namespace arac_otomasyon2
{
    public partial class Form_User_Login : Form
    {
        private string connectionString;
        public Form_User_Login()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["ELMAS2ARAÇConnectionString"].ConnectionString;
        }

        private void ComboLoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query1 = "SELECT gender_name FROM Table_Gender";
                    SqlDataAdapter da1 = new SqlDataAdapter(query1, connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);

                    combo_gender.DataSource = dt1;
                    combo_gender.DisplayMember = "gender_name";
                    combo_gender.ValueMember = "gender_name";
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query2 = "SELECT city_name FROM Table_Cities";
                    SqlDataAdapter da2 = new SqlDataAdapter(query2, connection);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);

                    combo_city.DataSource = dt2;
                    combo_city.DisplayMember = "city_name";
                    combo_city.ValueMember = "city_name";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex);
            }

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string c_name = txt_name.Text.ToString();
            string c_surname = txt_surname.Text.ToString();
            int c_age = int.Parse(txt_age.Text.ToString());
            string c_gender = combo_gender.SelectedValue.ToString();
            int c_gender_id = combo_gender.SelectedIndex + 1;
            string c_city = combo_city.SelectedValue.ToString();
            int c_city_id = combo_city.SelectedIndex + 1;
            string c_tel = masked_tel.Text.ToString();
            c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "");
            c_tel = "0" + c_tel;
            string c_mail = txt_mail.Text.ToString();
            string c_license = txt_drive_license_no.Text.ToString();


            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // 2. İçteki using (Burada da aynı isim olan 'connection' yazmalı)
                    using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Customer", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@customer_name", c_name);
                        cmd.Parameters.AddWithValue("@customer_surname", c_surname);
                        cmd.Parameters.AddWithValue("@customer_age", c_age);
                        cmd.Parameters.AddWithValue("@gender_id", c_gender_id);
                        cmd.Parameters.AddWithValue("@city_id", c_city_id);
                        cmd.Parameters.AddWithValue("@customer_tel", c_tel);
                        cmd.Parameters.AddWithValue("@customer_mail", c_mail);
                        cmd.Parameters.AddWithValue("@driver_license_no", c_license);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kayıt başarıyla eklendi!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex);
            }

        }

        private void Form_User_Login_Load(object sender, EventArgs e)
        {
            ComboLoadData();
            combo_gender.SelectedIndex = -1;
            combo_city.SelectedIndex = -1;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int c_id = int.Parse(selectedRow.Cells[0].Value.ToString());
                string c_name = selectedRow.Cells[1].Value.ToString();
                string c_surname = selectedRow.Cells[2].Value.ToString();
                string c_age = selectedRow.Cells[3].Value.ToString();
                string c_gender = selectedRow.Cells[4].Value.ToString();
                string c_city = selectedRow.Cells[5].Value.ToString();
                string c_tel = selectedRow.Cells[6].Value.ToString();
                string c_mail = selectedRow.Cells[7].Value.ToString();
                string c_license = selectedRow.Cells[8].Value.ToString();

                if (c_tel.StartsWith("0"))
                {
                    c_tel = c_tel.Remove(0, 1);
                    c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", "");
                }

                try
                {
                    txt_name.Text = c_name;
                    txt_surname.Text = c_surname;
                    txt_age.Text = c_age;
                    combo_gender.SelectedIndex = combo_gender.FindStringExact(c_gender);
                    combo_city.SelectedIndex = combo_city.FindStringExact(c_city);
                    masked_tel.Text = c_tel;
                    txt_mail.Text = c_mail;
                    txt_drive_license_no.Text = c_license; // Senin tablona özel eklenen satır
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Aktarma işlemi esnasında hata oluştu: " + ex.Message);
                }

            }
            else
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
            }

        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_new_select_Table_Customer", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                    string c_name = txt_name.Text;
                    string c_surname = txt_surname.Text;
                    int c_age = int.Parse(txt_age.Text);

                    int selectedIndex_gender = combo_gender.SelectedIndex + 1;
                    int selectedIndex_city = combo_city.SelectedIndex + 1;

                    string c_tel = masked_tel.Text.ToString();
                    string c_mail = txt_mail.Text;
                    string c_license = txt_drive_license_no.Text;

                    c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", "");
                    if (!c_tel.StartsWith("0"))
                    {
                        c_tel = "0" + c_tel;
                    }

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Customer", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@customer_id", selected_ID);
                            cmd.Parameters.AddWithValue("@customer_name", c_name);
                            cmd.Parameters.AddWithValue("@customer_surname", c_surname);
                            cmd.Parameters.AddWithValue("@customer_age", c_age);
                            cmd.Parameters.AddWithValue("@gender_id", selectedIndex_gender);
                            cmd.Parameters.AddWithValue("@city_id", selectedIndex_city);
                            cmd.Parameters.AddWithValue("@customer_tel", c_tel);
                            cmd.Parameters.AddWithValue("@customer_mail", c_mail);
                            cmd.Parameters.AddWithValue("@driver_license_no", c_license);

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Kayıt başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            txt_age.Clear();
                            txt_mail.Clear();
                            txt_name.Clear();
                            txt_surname.Clear();
                            masked_tel.Clear();
                            txt_drive_license_no.Clear();
                            combo_city.SelectedIndex = -1;
                            combo_gender.SelectedIndex = -1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir satır seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                DialogResult onay = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Customer", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@customer_id", selectedRowID);

                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Kayıt Silme işlemi başarıyla gerçekleşti!");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçiniz");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_Araclar frmArac = new Form_Araclar();
            this.Hide();          // Sarı ekranı geçici olarak gizler
            frmArac.ShowDialog(); // Araçlar formunu açar
            this.Show();          // Araçlar formunu kapattığında tekrar bu sarı ekrana döner
        }

        private void customer_name_Click(object sender, EventArgs e)
        {

        }

        private void txt_name_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

