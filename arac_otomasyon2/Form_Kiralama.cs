using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace arac_otomasyon2 // Kendi proje namespace adın neyse o kalsın
{
    public partial class Form_Kiralama : Form
    {
        private string connectionString;

        public Form_Kiralama()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["ELMAS2ARAÇConnectionString"].ConnectionString;
        }

        private void Form_Kiralama_Load(object sender, EventArgs e)
        {
            ComboLoadData();
            combo_customer.SelectedIndex = -1;
            combo_car.SelectedIndex = -1;
        }

        private void ComboLoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da1 = new SqlDataAdapter("SELECT customer_id, (customer_name + ' ' + customer_surname) AS full_name FROM Table_Customers", connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    combo_customer.DataSource = dt1;
                    combo_customer.DisplayMember = "full_name";
                    combo_customer.ValueMember = "customer_id";

                    SqlDataAdapter da2 = new SqlDataAdapter("SELECT car_id, (plate + ' - ' + model) AS car_info, daily_price FROM Table_Cars", connection);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    combo_car.DataSource = dt2;
                    combo_car.DisplayMember = "car_info";
                    combo_car.ValueMember = "car_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yükleme hatası: " + ex.Message);
            }
        }

        // GÜN VE TOPLAM ÜCRET HESAPLAMA
        private void btn_calculate_Click(object sender, EventArgs e)
        {
            if (combo_car.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen önce bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan fark = dtp_return_date.Value.Date - dtp_rent_date.Value.Date;
            int gun = fark.Days;

            if (gun <= 0)
            {
                MessageBox.Show("Teslim tarihi, alış tarihinden en az 1 gün sonra olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView seciliArac = (DataRowView)combo_car.SelectedItem;
            decimal gunlukUcret = Convert.ToDecimal(seciliArac["daily_price"]);
            decimal toplamTutar = gun * gunlukUcret;

            txt_total_days.Text = gun.ToString();
            txt_total_price.Text = toplamTutar.ToString("0.00");
        }

        // 1. KAYDET (KİRALA)
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (combo_customer.SelectedIndex == -1 || string.IsNullOrEmpty(txt_total_price.Text))
            {
                MessageBox.Show("Lütfen müşteri seçip 'TUTAR HESAPLA' butonuna basınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_insert_Rental", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(combo_customer.SelectedValue));
                        cmd.Parameters.AddWithValue("@car_id", Convert.ToInt32(combo_car.SelectedValue));
                        cmd.Parameters.AddWithValue("@rent_date", dtp_rent_date.Value.Date);
                        cmd.Parameters.AddWithValue("@return_date", dtp_return_date.Value.Date);
                        cmd.Parameters.AddWithValue("@total_days", int.Parse(txt_total_days.Text));
                        cmd.Parameters.AddWithValue("@total_price", decimal.Parse(txt_total_price.Text));

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kiralama kaydı başarıyla oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Temizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        // 2. LİSTELE
        private void btn_select_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_select_Rental", connection))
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
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        // 3. GÜNCELLEME BAŞLAT
        private void btn_starting_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                combo_customer.SelectedIndex = combo_customer.FindStringExact(row.Cells[1].Value.ToString());
                combo_car.SelectedIndex = combo_car.FindStringExact(row.Cells[2].Value.ToString());
                dtp_rent_date.Value = Convert.ToDateTime(row.Cells[3].Value);
                dtp_return_date.Value = Convert.ToDateTime(row.Cells[4].Value);
                txt_total_days.Text = row.Cells[5].Value.ToString();
                txt_total_price.Text = row.Cells[6].Value.ToString();
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. GÜNCELLE
        private void btn_update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_update_Rental", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@rental_id", selected_ID);
                            cmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(combo_customer.SelectedValue));
                            cmd.Parameters.AddWithValue("@car_id", Convert.ToInt32(combo_car.SelectedValue));
                            cmd.Parameters.AddWithValue("@rent_date", dtp_rent_date.Value.Date);
                            cmd.Parameters.AddWithValue("@return_date", dtp_return_date.Value.Date);
                            cmd.Parameters.AddWithValue("@total_days", int.Parse(txt_total_days.Text));
                            cmd.Parameters.AddWithValue("@total_price", decimal.Parse(txt_total_price.Text));

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Kiralama kaydı güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Temizle();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 5. SİL
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                DialogResult onay = MessageBox.Show("Bu kiralama kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_delete_Rental", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@rental_id", selectedRowID);
                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Kiralama kaydı silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Temizle();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme hatası: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Temizle()
        {
            txt_total_days.Clear();
            txt_total_price.Clear();
            combo_customer.SelectedIndex = -1;
            combo_car.SelectedIndex = -1;
        }

        private void btn_calculate_Click_1(object sender, EventArgs e)
        {
            if (combo_car.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen önce bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan fark = dtp_return_date.Value.Date - dtp_rent_date.Value.Date;
            int gun = fark.Days;

            if (gun <= 0)
            {
                MessageBox.Show("Teslim tarihi, alış tarihinden en az 1 gün sonra olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView seciliArac = (DataRowView)combo_car.SelectedItem;
            decimal gunlukUcret = Convert.ToDecimal(seciliArac["daily_price"]);
            decimal toplamTutar = gun * gunlukUcret;

            txt_total_days.Text = gun.ToString();
            txt_total_price.Text = toplamTutar.ToString("0.00");
        }

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            if (combo_customer.SelectedIndex == -1 || string.IsNullOrEmpty(txt_total_price.Text))
            {
                MessageBox.Show("Lütfen müşteri seçip 'TUTAR HESAPLA' butonuna basınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_insert_Rental", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(combo_customer.SelectedValue));
                        cmd.Parameters.AddWithValue("@car_id", Convert.ToInt32(combo_car.SelectedValue));
                        cmd.Parameters.AddWithValue("@rent_date", dtp_rent_date.Value.Date);
                        cmd.Parameters.AddWithValue("@return_date", dtp_return_date.Value.Date);
                        cmd.Parameters.AddWithValue("@total_days", int.Parse(txt_total_days.Text));
                        cmd.Parameters.AddWithValue("@total_price", decimal.Parse(txt_total_price.Text));

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kiralama kaydı başarıyla oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Temizle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }

        private void btn_select_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_select_Rental", connection))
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
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void btn_starting_update_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                combo_customer.SelectedIndex = combo_customer.FindStringExact(row.Cells[1].Value.ToString());
                combo_car.SelectedIndex = combo_car.FindStringExact(row.Cells[2].Value.ToString());
                dtp_rent_date.Value = Convert.ToDateTime(row.Cells[3].Value);
                dtp_return_date.Value = Convert.ToDateTime(row.Cells[4].Value);
                txt_total_days.Text = row.Cells[5].Value.ToString();
                txt_total_price.Text = row.Cells[6].Value.ToString();
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_update_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_update_Rental", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@rental_id", selected_ID);
                            cmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(combo_customer.SelectedValue));
                            cmd.Parameters.AddWithValue("@car_id", Convert.ToInt32(combo_car.SelectedValue));
                            cmd.Parameters.AddWithValue("@rent_date", dtp_rent_date.Value.Date);
                            cmd.Parameters.AddWithValue("@return_date", dtp_return_date.Value.Date);
                            cmd.Parameters.AddWithValue("@total_days", int.Parse(txt_total_days.Text));
                            cmd.Parameters.AddWithValue("@total_price", decimal.Parse(txt_total_price.Text));

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Kiralama kaydı güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Temizle();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_delete_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                DialogResult onay = MessageBox.Show("Bu kiralama kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_delete_Rental", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@rental_id", selectedRowID);
                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Kiralama kaydı silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Temizle();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme hatası: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_Istatistikler frmIstatistik = new Form_Istatistikler();
            this.Hide();
            frmIstatistik.ShowDialog();
            this.Show();
        }
    }
    

    }
