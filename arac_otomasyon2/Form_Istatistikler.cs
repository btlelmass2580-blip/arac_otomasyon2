using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace arac_otomasyon2 // Kendi proje namespace adın neyse o kalsın
{
    public partial class Form_Istatistikler : Form
    {
        private string connectionString;

        public Form_Istatistikler()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["ELMAS2ARAÇConnectionString"].ConnectionString;
        }

        

        private void btn_en_pahali_arac_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_EnPahaliArac", connection))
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
                MessageBox.Show("Sorgu hatası: " + ex.Message);
            }

        }

        private void btn_en_cok_kiralayan_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_EnCokKiralayanMusteri", connection))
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
                MessageBox.Show("Sorgu hatası: " + ex.Message);
            }

        }
    }
}
