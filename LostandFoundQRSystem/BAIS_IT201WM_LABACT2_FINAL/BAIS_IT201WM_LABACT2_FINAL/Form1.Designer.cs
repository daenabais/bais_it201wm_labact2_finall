namespace BAIS_IT201WM_LABACT2_FINAL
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
            this.txtboxitemname = new System.Windows.Forms.TextBox();
            this.txtdescription = new System.Windows.Forms.TextBox();
            this.txtfound = new System.Windows.Forms.TextBox();
            this.dtpreported = new System.Windows.Forms.DateTimePicker();
            this.cbxstatus = new System.Windows.Forms.ComboBox();
            this.Item = new System.Windows.Forms.GroupBox();
            this.btnload = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnadd = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtcode = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnsaveqr = new System.Windows.Forms.Button();
            this.btngenerateqr = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnsearchbyqr = new System.Windows.Forms.Button();
            this.txtitemsearch = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnlivesearch = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtlostitems = new System.Windows.Forms.Label();
            this.txtfounditems = new System.Windows.Forms.Label();
            this.txtclaimeditems = new System.Windows.Forms.Label();
            this.lbldatabase = new System.Windows.Forms.Label();
            this.Item.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtboxitemname
            // 
            this.txtboxitemname.Location = new System.Drawing.Point(153, 65);
            this.txtboxitemname.Name = "txtboxitemname";
            this.txtboxitemname.Size = new System.Drawing.Size(363, 22);
            this.txtboxitemname.TabIndex = 0;
            // 
            // txtdescription
            // 
            this.txtdescription.Location = new System.Drawing.Point(153, 93);
            this.txtdescription.Multiline = true;
            this.txtdescription.Name = "txtdescription";
            this.txtdescription.Size = new System.Drawing.Size(363, 51);
            this.txtdescription.TabIndex = 1;
            // 
            // txtfound
            // 
            this.txtfound.Location = new System.Drawing.Point(153, 150);
            this.txtfound.Name = "txtfound";
            this.txtfound.Size = new System.Drawing.Size(363, 22);
            this.txtfound.TabIndex = 2;
            // 
            // dtpreported
            // 
            this.dtpreported.Location = new System.Drawing.Point(153, 178);
            this.dtpreported.Name = "dtpreported";
            this.dtpreported.Size = new System.Drawing.Size(363, 22);
            this.dtpreported.TabIndex = 4;
            // 
            // cbxstatus
            // 
            this.cbxstatus.FormattingEnabled = true;
            this.cbxstatus.Location = new System.Drawing.Point(153, 206);
            this.cbxstatus.Name = "cbxstatus";
            this.cbxstatus.Size = new System.Drawing.Size(363, 24);
            this.cbxstatus.TabIndex = 5;
            // 
            // Item
            // 
            this.Item.Controls.Add(this.btnload);
            this.Item.Controls.Add(this.btnupdate);
            this.Item.Controls.Add(this.btndelete);
            this.Item.Controls.Add(this.btnadd);
            this.Item.Controls.Add(this.label6);
            this.Item.Controls.Add(this.label5);
            this.Item.Controls.Add(this.label4);
            this.Item.Controls.Add(this.label3);
            this.Item.Controls.Add(this.label2);
            this.Item.Controls.Add(this.label1);
            this.Item.Controls.Add(this.cbxstatus);
            this.Item.Controls.Add(this.txtcode);
            this.Item.Controls.Add(this.dtpreported);
            this.Item.Controls.Add(this.txtboxitemname);
            this.Item.Controls.Add(this.txtdescription);
            this.Item.Controls.Add(this.txtfound);
            this.Item.Location = new System.Drawing.Point(30, 87);
            this.Item.Name = "Item";
            this.Item.Size = new System.Drawing.Size(557, 276);
            this.Item.TabIndex = 6;
            this.Item.TabStop = false;
            this.Item.Text = "Item Details and CRUD:";
            // 
            // btnload
            // 
            this.btnload.Location = new System.Drawing.Point(441, 238);
            this.btnload.Name = "btnload";
            this.btnload.Size = new System.Drawing.Size(75, 23);
            this.btnload.TabIndex = 15;
            this.btnload.Text = "LOAD";
            this.btnload.UseVisualStyleBackColor = true;
            this.btnload.Click += new System.EventHandler(this.btnload_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(182, 238);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(75, 23);
            this.btnupdate.TabIndex = 14;
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(292, 238);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(102, 23);
            this.btndelete.TabIndex = 13;
            this.btndelete.Text = "DELETE";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(68, 238);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(75, 23);
            this.btnadd.TabIndex = 12;
            this.btnadd.Text = "ADD";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(96, 206);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Status:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(45, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Date Reported:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(45, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Location Found:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Item Description:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Item Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Item Code:";
            // 
            // txtcode
            // 
            this.txtcode.Location = new System.Drawing.Point(153, 37);
            this.txtcode.Name = "txtcode";
            this.txtcode.ReadOnly = true;
            this.txtcode.Size = new System.Drawing.Size(241, 22);
            this.txtcode.TabIndex = 7;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(30, 405);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1123, 161);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnsaveqr);
            this.groupBox2.Controls.Add(this.btngenerateqr);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.pictureBox1);
            this.groupBox2.Location = new System.Drawing.Point(593, 87);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(560, 276);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "QR management:";
            // 
            // btnsaveqr
            // 
            this.btnsaveqr.Location = new System.Drawing.Point(305, 93);
            this.btnsaveqr.Name = "btnsaveqr";
            this.btnsaveqr.Size = new System.Drawing.Size(191, 44);
            this.btnsaveqr.TabIndex = 18;
            this.btnsaveqr.Text = "Save QR image";
            this.btnsaveqr.UseVisualStyleBackColor = true;
            this.btnsaveqr.Click += new System.EventHandler(this.btnsaveqr_Click);
            // 
            // btngenerateqr
            // 
            this.btngenerateqr.Location = new System.Drawing.Point(305, 43);
            this.btngenerateqr.Name = "btngenerateqr";
            this.btngenerateqr.Size = new System.Drawing.Size(191, 44);
            this.btngenerateqr.TabIndex = 17;
            this.btngenerateqr.Text = "Generate QR code";
            this.btngenerateqr.UseVisualStyleBackColor = true;
            this.btngenerateqr.Click += new System.EventHandler(this.btngenerateqr_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnsearchbyqr);
            this.groupBox1.Controls.Add(this.txtitemsearch);
            this.groupBox1.Location = new System.Drawing.Point(276, 143);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(263, 118);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SEARCH ITEM:";
            // 
            // btnsearchbyqr
            // 
            this.btnsearchbyqr.Location = new System.Drawing.Point(70, 74);
            this.btnsearchbyqr.Name = "btnsearchbyqr";
            this.btnsearchbyqr.Size = new System.Drawing.Size(139, 23);
            this.btnsearchbyqr.TabIndex = 16;
            this.btnsearchbyqr.Text = "Search by QR";
            this.btnsearchbyqr.UseVisualStyleBackColor = true;
            // 
            // txtitemsearch
            // 
            this.txtitemsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtitemsearch.Location = new System.Drawing.Point(49, 37);
            this.txtitemsearch.Name = "txtitemsearch";
            this.txtitemsearch.Size = new System.Drawing.Size(191, 22);
            this.txtitemsearch.TabIndex = 0;
            this.txtitemsearch.Text = "(search via item code)";
            this.txtitemsearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtitemsearch.TextChanged += new System.EventHandler(this.txtitemsearch_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Location = new System.Drawing.Point(28, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(222, 203);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnlivesearch
            // 
            this.btnlivesearch.Location = new System.Drawing.Point(963, 377);
            this.btnlivesearch.Name = "btnlivesearch";
            this.btnlivesearch.Size = new System.Drawing.Size(100, 22);
            this.btnlivesearch.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(866, 377);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Live Search:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(151, 19);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(136, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "TOTAL LOST ITEMS:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(379, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(149, 16);
            this.label9.TabIndex = 18;
            this.label9.Text = "TOTAL FOUND ITEMS:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(590, 19);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(159, 16);
            this.label10.TabIndex = 19;
            this.label10.Text = "TOTAL CLAIMED ITEMS:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(837, 19);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(168, 16);
            this.label11.TabIndex = 20;
            this.label11.Text = "DATABASE CONNECTED";
            // 
            // txtlostitems
            // 
            this.txtlostitems.AutoSize = true;
            this.txtlostitems.Location = new System.Drawing.Point(151, 52);
            this.txtlostitems.Name = "txtlostitems";
            this.txtlostitems.Size = new System.Drawing.Size(0, 16);
            this.txtlostitems.TabIndex = 21;
            // 
            // txtfounditems
            // 
            this.txtfounditems.AutoSize = true;
            this.txtfounditems.Location = new System.Drawing.Point(379, 52);
            this.txtfounditems.Name = "txtfounditems";
            this.txtfounditems.Size = new System.Drawing.Size(0, 16);
            this.txtfounditems.TabIndex = 22;
            // 
            // txtclaimeditems
            // 
            this.txtclaimeditems.AutoSize = true;
            this.txtclaimeditems.Location = new System.Drawing.Point(602, 52);
            this.txtclaimeditems.Name = "txtclaimeditems";
            this.txtclaimeditems.Size = new System.Drawing.Size(0, 16);
            this.txtclaimeditems.TabIndex = 23;
            // 
            // lbldatabase
            // 
            this.lbldatabase.AutoSize = true;
            this.lbldatabase.Location = new System.Drawing.Point(895, 52);
            this.lbldatabase.Name = "lbldatabase";
            this.lbldatabase.Size = new System.Drawing.Size(0, 16);
            this.lbldatabase.TabIndex = 24;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 578);
            this.Controls.Add(this.lbldatabase);
            this.Controls.Add(this.txtclaimeditems);
            this.Controls.Add(this.txtfounditems);
            this.Controls.Add(this.txtlostitems);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnlivesearch);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.Item);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Item.ResumeLayout(false);
            this.Item.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtboxitemname;
        private System.Windows.Forms.TextBox txtdescription;
        private System.Windows.Forms.TextBox txtfound;
        private System.Windows.Forms.DateTimePicker dtpreported;
        private System.Windows.Forms.ComboBox cbxstatus;
        private System.Windows.Forms.GroupBox Item;
        private System.Windows.Forms.TextBox txtcode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnload;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnsearchbyqr;
        private System.Windows.Forms.TextBox txtitemsearch;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnsaveqr;
        private System.Windows.Forms.Button btngenerateqr;
        private System.Windows.Forms.TextBox btnlivesearch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label txtlostitems;
        private System.Windows.Forms.Label txtfounditems;
        private System.Windows.Forms.Label txtclaimeditems;
        private System.Windows.Forms.Label lbldatabase;
    }
}

