using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;



namespace arac_otomasyon2 // Kendi proje namespace adın neyse o kalsın
{
    public partial class Form_Araclar : Form
    {
        private string connectionString;

        public Form_Araclar()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["ELMAS2ARAÇConnectionString"].ConnectionString;
        }

        private void Form_Araclar_Load(object sender, EventArgs e)
        {
            ComboLoadData();
            combo_brand.SelectedIndex = -1;
            combo_fuel.SelectedIndex = -1;
        }

        private void ComboLoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da1 = new SqlDataAdapter("SELECT brand_name FROM Table_Brands", connection);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    combo_brand.DataSource = dt1;
                    combo_brand.DisplayMember = "brand_name";
                    combo_brand.ValueMember = "brand_name";

                    SqlDataAdapter da2 = new SqlDataAdapter("SELECT fuel_name FROM Table_FuelTypes", connection);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    combo_fuel.DataSource = dt2;
                    combo_fuel.DisplayMember = "fuel_name";
                    combo_fuel.ValueMember = "fuel_name";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox yükleme hatası: " + ex.Message);
            }
        }

        // 1. KAYDET
        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_insert_Car", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@plate", maskedTextBox1.Text);
                        cmd.Parameters.AddWithValue("@brand_id", combo_brand.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@model", txt_model.Text);
                        cmd.Parameters.AddWithValue("@model_year", int.Parse(txt_year.Text));
                        cmd.Parameters.AddWithValue("@fuel_id", combo_fuel.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@daily_price", decimal.Parse(txt_price.Text));

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Araç başarıyla eklendi!");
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
                    using (SqlCommand cmd = new SqlCommand("sp_select_Car", connection))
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
                maskedTextBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString(); 
                combo_brand.SelectedIndex = combo_brand.FindStringExact(row.Cells[2].Value.ToString());
                txt_model.Text = row.Cells[3].Value.ToString();
                txt_year.Text = row.Cells[4].Value.ToString();
                combo_fuel.SelectedIndex = combo_fuel.FindStringExact(row.Cells[5].Value.ToString());
                txt_price.Text = row.Cells[6].Value.ToString();
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir araç seçiniz.");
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
                        using (SqlCommand cmd = new SqlCommand("sp_update_Car", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@car_id", selected_ID);
                            cmd.Parameters.AddWithValue("@plate", maskedTextBox1.Text);
                            cmd.Parameters.AddWithValue("@brand_id", combo_brand.SelectedIndex + 1);
                            cmd.Parameters.AddWithValue("@model", txt_model.Text);
                            cmd.Parameters.AddWithValue("@model_year", int.Parse(txt_year.Text));
                            cmd.Parameters.AddWithValue("@fuel_id", combo_fuel.SelectedIndex + 1);
                            cmd.Parameters.AddWithValue("@daily_price", decimal.Parse(txt_price.Text));

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Araç bilgisi güncellendi!");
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
                MessageBox.Show("Lütfen güncellemek için tablodan bir araç seçiniz.");
            }
        }

        // 5. SİL
        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                DialogResult onay = MessageBox.Show("Bu aracı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_delete_Car", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@car_id", selectedRowID);
                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Araç başarıyla silindi!");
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
                MessageBox.Show("Lütfen silinecek bir araç seçiniz.");
            }
        }

        private void Temizle()
        {
            label1.Text = "";
            txt_model.Clear();
            txt_year.Clear();
            txt_price.Clear();
            combo_brand.SelectedIndex = -1;
            combo_fuel.SelectedIndex = -1;
        }

        private void btn_save_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_insert_Car", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@plate", maskedTextBox1.Text);
                        cmd.Parameters.AddWithValue("@brand_id", combo_brand.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@model", txt_model.Text);
                        cmd.Parameters.AddWithValue("@model_year", int.Parse(txt_year.Text));
                        cmd.Parameters.AddWithValue("@fuel_id", combo_fuel.SelectedIndex + 1);
                        cmd.Parameters.AddWithValue("@daily_price", decimal.Parse(txt_price.Text));

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Araç başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    using (SqlCommand cmd = new SqlCommand("sp_select_Car", connection))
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

        private void btn_update_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                try
                {
                    int selected_ID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_update_Car", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@car_id", selected_ID);
                            cmd.Parameters.AddWithValue("@plate", label1.Text);
                            cmd.Parameters.AddWithValue("@brand_id", combo_brand.SelectedIndex + 1);
                            cmd.Parameters.AddWithValue("@model", txt_model.Text);
                            cmd.Parameters.AddWithValue("@model_year", int.Parse(txt_year.Text));
                            cmd.Parameters.AddWithValue("@fuel_id", combo_fuel.SelectedIndex + 1);
                            cmd.Parameters.AddWithValue("@daily_price", decimal.Parse(txt_price.Text));

                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Araç bilgisi güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen güncellemek için tablodan bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedRowID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                DialogResult onay = MessageBox.Show("Bu aracı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (onay == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_delete_Car", connection))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@car_id", selectedRowID);
                                connection.Open();
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Araç başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen silinecek bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
       

        private void btn_starting_update_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                label1.Text = row.Cells[1].Value.ToString();
                combo_brand.SelectedIndex = combo_brand.FindStringExact(row.Cells[2].Value.ToString());
                txt_model.Text = row.Cells[3].Value.ToString();
                txt_year.Text = row.Cells[4].Value.ToString();
                combo_fuel.SelectedIndex = combo_fuel.FindStringExact(row.Cells[5].Value.ToString());
                txt_price.Text = row.Cells[6].Value.ToString();
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_Kiralama frmKiralama = new Form_Kiralama();
            this.Hide();               // Araçlar formunu geçici olarak gizler
            frmKiralama.ShowDialog();  // Kiralama formunu açar
            this.Show();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
