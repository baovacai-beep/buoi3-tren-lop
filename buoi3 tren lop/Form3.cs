using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi3_tren_lop
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
     
            string strCon = @"Data Source=B103PC36;Initial Catalog=QLBH;Integrated Security=True";

            try
            {
            
                SqlConnection cnn = new SqlConnection(strCon);

     
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SanPham", cnn);

                SqlCommandBuilder sqlcombd = new SqlCommandBuilder(da);

                DataSet ds = new DataSet();
                da.Fill(ds, "SanPham");

              
                if (ds.Tables["SanPham"].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables["SanPham"].Rows)
                    {
                        row["TenSP"] = "Mì ăn liền Aone";
                    }

                  
                    da.Update(ds, "SanPham");
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
