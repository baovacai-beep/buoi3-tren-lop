using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates; // Thêm thư viện này

namespace buoi3_tren_lop
{
    public partial class Form1 : Form
    {
        SqlConnection cnn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();

        // Khởi tạo chuỗi kết nối
        string connectionString = @"Data Source=B103PC36;Initial Catalog=QLBH;Integrated Security=True";
        SqlConnection conn = null;

        public Form1()
        {
            InitializeComponent();
         
            
        }

        public void Form1_Load(object sender, EventArgs e)
        {
            cnn.ConnectionString = "Data Source=B103PC36;Initial Catalog=QLBH;Integrated Security=True";
            cmd.Connection = cnn;

        }

        // Sự kiện khi nhấn nút Load

        // Đừng quên gán sự kiện click cho label hoặc button nếu chưa có
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        private void btnload_Click_1(object sender, EventArgs e)
        {
            lbxuat.Text = "";
            cmd.CommandText = "SELECT COUNT(*) FROM HoaDon";
            cmd.CommandType = CommandType.Text;
            cnn.Open();
            //Đếm số hóa đơn 
            int count = (int)cmd.ExecuteScalar();
            lbxuat.Text = count.ToString();
            cnn.Close();



        }

        private void btnloadloai_Click(object sender, EventArgs e)
        {

            //cmd.CommandText = "INSERT INTO LoaiSanPham(MaLoai, TenLoai)" + 
            //"VALUES(N'" + txtml.Text + "',N'" + txttengoi.Text + "')";

            //Add parameter
            //cmd.CommandText = "SELECT* FROM SanPham WHERE TenSP = @ten";

            cmd.CommandText = "INSERT INTO LoaiSanPham(MaLoai, TenLoai) VALUES(@ma, @ten)";

            //cmd.Parameters.Add("@ma", SqlDbType.NVarChar);
            //cmd.Parameters.Add("@ten", SqlDbType.NVarChar);
            cmd.Parameters.AddWithValue("@ma", txtml.Text);
            cmd.Parameters.AddWithValue("@ten", txttengoi.Text);



            cmd.CommandType = CommandType.Text;
            try
            {
                cnn.Open();
                //Thực thi câu truy vấn Insert
                cmd.ExecuteNonQuery();
                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        private void Btnload2_Click(object sender, EventArgs e)
        {
            cmd.CommandText = "Select MaSP, TenSP From SanPham";
            cmd.CommandType = CommandType.Text;
            cnn.Open();
            // Thực thi câu truy vấn Select
            SqlDataReader reader = cmd.ExecuteReader();
            //Duyệt trên kết quả reader
            while (reader.Read())
            {
                listView1.Items.Add( reader.GetString(0) + " - " + reader.GetString(1));
            }
            cnn.Close();
        }
    
    }
}
