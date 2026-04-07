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
    public partial class Form2 : Form
    {
        SqlConnection cnn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        DataTable table;
        public Form2()
        {
            InitializeComponent();
        }

        public void Form2_Load(object sender, EventArgs e)
        {
            cnn.ConnectionString = "Data Source=B103PC36;Initial Catalog=QLBH;Integrated Security=True";
            cmd.Connection = cnn;

            table = new DataTable("SanPham");
            table.Columns.Add(new DataColumn("MaSp", typeof(string)));
            table.Columns.Add(new DataColumn("TenSp", typeof(string)));
            table.PrimaryKey = new DataColumn[] { table.Columns["MaSP"] };

            DgvSp.DataSource = table;

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            string a = txtmasp.Text, b = txttensp.Text;
            DataRow row = table.NewRow();
            row["MaSP"] = a;
            row["TenSP"] =b;
            table.Rows.Add(row);
            DgvSp.AutoGenerateColumns = false;
            DgvSp.DataSource= table;

        }
    }
}
