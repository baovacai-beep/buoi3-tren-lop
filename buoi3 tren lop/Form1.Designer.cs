using System.Reflection.Emit;

namespace buoi3_tren_lop
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnload = new System.Windows.Forms.Button();
            this.lbxuat = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnloadloai = new System.Windows.Forms.Button();
            this.txtml = new System.Windows.Forms.TextBox();
            this.txttengoi = new System.Windows.Forms.TextBox();
            this.Btnload2 = new System.Windows.Forms.Button();
            this.dataSet1 = new System.Data.DataSet();
            this.listView1 = new System.Windows.Forms.ListView();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(66, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "...";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnload
            // 
            this.btnload.Location = new System.Drawing.Point(12, 42);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(70, 28);
            this.btnload.TabIndex = 2;
            this.btnload.Text = "Load count";
            this.btnload.UseVisualStyleBackColor = true;
            this.btnload.Click += new System.EventHandler(this.btnload_Click_1);
            // 
            // lbxuat
            // 
            this.lbxuat.BackColor = System.Drawing.Color.PeachPuff;
            this.lbxuat.Location = new System.Drawing.Point(100, 80);
            this.lbxuat.Name = "lbxuat";
            this.lbxuat.Size = new System.Drawing.Size(66, 23);
            this.lbxuat.TabIndex = 3;
            this.lbxuat.Click += new System.EventHandler(this.label2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(33, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Kết quả:";
            // 
            // btnloadloai
            // 
            this.btnloadloai.Location = new System.Drawing.Point(88, 42);
            this.btnloadloai.Name = "btnloadloai";
            this.btnloadloai.Size = new System.Drawing.Size(63, 28);
            this.btnloadloai.TabIndex = 7;
            this.btnloadloai.Text = "Load loại";
            this.btnloadloai.UseVisualStyleBackColor = true;
            this.btnloadloai.Click += new System.EventHandler(this.btnloadloai_Click);
            // 
            // txtml
            // 
            this.txtml.Location = new System.Drawing.Point(12, 130);
            this.txtml.Name = "txtml";
            this.txtml.Size = new System.Drawing.Size(108, 20);
            this.txtml.TabIndex = 8;
            // 
            // txttengoi
            // 
            this.txttengoi.Location = new System.Drawing.Point(137, 130);
            this.txttengoi.Name = "txttengoi";
            this.txttengoi.Size = new System.Drawing.Size(111, 20);
            this.txttengoi.TabIndex = 9;
            // 
            // Btnload2
            // 
            this.Btnload2.Location = new System.Drawing.Point(251, 200);
            this.Btnload2.Name = "Btnload2";
            this.Btnload2.Size = new System.Drawing.Size(41, 44);
            this.Btnload2.TabIndex = 10;
            this.Btnload2.Text = "Load";
            this.Btnload2.UseVisualStyleBackColor = true;
            this.Btnload2.Click += new System.EventHandler(this.Btnload2_Click);
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
            // 
            // listView1
            // 
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(17, 171);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(228, 118);
            this.listView1.TabIndex = 11;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(294, 301);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.Btnload2);
            this.Controls.Add(this.txttengoi);
            this.Controls.Add(this.txtml);
            this.Controls.Add(this.btnloadloai);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbxuat);
            this.Controls.Add(this.btnload);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.Label lbxuat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnloadloai;
        private System.Windows.Forms.TextBox txtml;
        private System.Windows.Forms.TextBox txttengoi;
        private System.Windows.Forms.Button Btnload2;
        private System.Data.DataSet dataSet1;
        private System.Windows.Forms.ListView listView1;
    }
}

