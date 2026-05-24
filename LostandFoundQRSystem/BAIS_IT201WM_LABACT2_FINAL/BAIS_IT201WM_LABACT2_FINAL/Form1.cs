using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;
using System.IO;
using System.Data.SqlClient;

namespace BAIS_IT201WM_LABACT2_FINAL
{


    public partial class Form1 : Form
    {
        private string connectionString;

        public Form1()
        {
            InitializeComponent();

            LoadConnectionStringFromFile();
            ShowConnectedDatabase();

            cbxstatus.Items.Add("Lost");
            cbxstatus.Items.Add("Found");
            cbxstatus.Items.Add("Claimed");
            cbxstatus.SelectedIndex = 0;

            try
            {
                EnsureDatabaseAndTables();
                txtcode.Text = GenerateItemCode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database initialization failed:\n" + ex.Message,
                    "DB Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ShowConnectedDatabase()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectionString);

            lbldatabase.Text = builder.DataSource;
        }
        private void LoadConnectionStringFromFile()
        {
            string cfgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");
            string defaultConn = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LostandFound;Integrated Security=True;";

            try
            {
                if (!File.Exists(cfgPath))
                {
                    File.WriteAllText(cfgPath, defaultConn);
                    connectionString = defaultConn;
                    return;
                }

                string text = File.ReadAllText(cfgPath).Trim();
                connectionString = string.IsNullOrWhiteSpace(text) ? defaultConn : text;
            }
            catch
            {
                connectionString = defaultConn;
            }
        }
        private void EnsureDatabaseAndTables()
        {
            var masterConn = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;";

            using (var con = new SqlConnection(masterConn))
            {
                con.Open();
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "IF DB_ID('LostandFound') IS NULL CREATE DATABASE [LostandFound];";
                    cmd.ExecuteNonQuery();
                }
            }

            using (var con = new SqlConnection(connectionString))
            {
                con.Open();
                string createTableSql = @"IF OBJECT_ID('dbo.LostItems','U') IS NULL
BEGIN
    CREATE TABLE dbo.LostItems(
        ItemID INT IDENTITY(1,1) PRIMARY KEY,
        ItemCode NVARCHAR(50) NOT NULL,
        ItemName NVARCHAR(255),
        Description NVARCHAR(MAX),
        LocationFound NVARCHAR(255),
        DateReported DATETIME,
        Status NVARCHAR(50),
        QRCodeData NVARCHAR(MAX)
    );
END";

                using (var cmd = new SqlCommand(createTableSql, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void UpdateDashboard()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmdLost = new SqlCommand("SELECT COUNT(*) FROM LostItems WHERE Status='Lost'", con);
                SqlCommand cmdFound = new SqlCommand("SELECT COUNT(*) FROM LostItems WHERE Status='Found'", con);
                SqlCommand cmdClaimed = new SqlCommand("SELECT COUNT(*) FROM LostItems WHERE Status='Claimed'", con);

                txtlostitems.Text = cmdLost.ExecuteScalar().ToString();
                txtfounditems.Text = cmdFound.ExecuteScalar().ToString();
                txtclaimeditems.Text = cmdClaimed.ExecuteScalar().ToString();
            }
        }

        private void txtdescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtfounditems_Click(object sender, EventArgs e)
        {

        }

        private void txtlostitems_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnlivesearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
              
                string qrData = $"Code:{txtcode.Text}|Item:{txtboxitemname.Text}|Desc:{txtdescription.Text}|Status:{cbxstatus.Text}";

                string query = "INSERT INTO LostItems (ItemCode, ItemName, Description, LocationFound, DateReported, Status, QRCodeData) " +
                               "VALUES (@code,@name,@desc,@loc,@date,@status,@qr)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@code", txtcode.Text);
                cmd.Parameters.AddWithValue("@name", txtboxitemname.Text);
                cmd.Parameters.AddWithValue("@desc", txtdescription.Text);
                cmd.Parameters.AddWithValue("@loc", txtfound.Text);
                cmd.Parameters.AddWithValue("@date", dtpreported.Value);
                cmd.Parameters.AddWithValue("@status", cbxstatus.Text);
                cmd.Parameters.AddWithValue("@qr", qrData); 
                con.Open();
                cmd.ExecuteNonQuery();
                btnload.PerformClick();
                MessageBox.Show("Item added successfully with QR data stored!");
                UpdateDashboard();
            }
        }


        private void btnupdate_Click(object sender, EventArgs e)
        {
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "UPDATE LostItems SET ItemName=@name, Description=@desc, LocationFound=@loc, DateReported=@date, Status=@status WHERE ItemCode=@code";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@code", txtcode.Text);
                    cmd.Parameters.AddWithValue("@name", txtboxitemname.Text);
                    cmd.Parameters.AddWithValue("@desc", txtdescription.Text);
                    cmd.Parameters.AddWithValue("@loc", txtfound.Text);
                    cmd.Parameters.AddWithValue("@date", dtpreported.Value);
                    cmd.Parameters.AddWithValue("@status", cbxstatus.Text);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        // Refresh grid directly
                        string reloadQuery = "SELECT * FROM LostItems";
                        SqlDataAdapter reloadAdapter = new SqlDataAdapter(reloadQuery, con);
                        DataTable reloadTable = new DataTable();
                        reloadAdapter.Fill(reloadTable);
                        dataGridView1.DataSource = reloadTable;

                        MessageBox.Show("Item updated successfully!");
                        UpdateDashboard();
                    }
                    else
                    {
                        MessageBox.Show("Update failed. No matching ItemCode found.");
                    }
                    MessageBox.Show("Item updated successfully!");
                    UpdateDashboard();
                }
            }

        }
        private string GenerateItemCode()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ItemID),0)+1 FROM LostItems", con);
                int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                return "ITEM-" + nextId.ToString("D4");
            }
        }


        private void btndelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM LostItems WHERE ItemCode=@code";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@code", txtcode.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                btnload.PerformClick();
                MessageBox.Show("Item deleted successfully!");
                UpdateDashboard();
            }
        }

     
        private void cbxstatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpreported_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtboxitemname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtclaimeditems_Click(object sender, EventArgs e)
        {

        }

        private void txtfound_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsearchbyqr_Click(object sender, EventArgs e)
        {

        }

        private void txtitemsearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM LostItems WHERE ItemName LIKE @search OR ItemCode LIKE @search OR Status LIKE @search";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txtitemsearch.Text + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }


        private void btnsaveqr_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                SaveFileDialog sfd = new SaveFileDialog();
               
                sfd.Filter = "PNG Image|*.png|JPG Image|*.jpg";
                sfd.FileName = $"{txtcode.Text}_QR"; 

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(sfd.FileName).ToLower();

                    if (ext == ".jpg")
                        pictureBox1.Image.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                    else
                        pictureBox1.Image.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);

                    MessageBox.Show("QR Code saved successfully!");
                }
            }
            else
            {
                MessageBox.Show("Generate a QR code first.");
            }
        }



        private void btngenerateqr_Click(object sender, EventArgs e)
        {
            
            string qrData = $"Code:{txtcode.Text}|Item:{txtboxitemname.Text}|Desc:{txtdescription.Text}|Status:{cbxstatus.Text}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            Bitmap qrImage = qrCode.GetGraphic(4);

            pictureBox1.Image = qrImage;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnload_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM LostItems";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Correct mapping
                txtcode.Text = row.Cells["ItemCode"].Value.ToString();   // not row.Cells[0]
                txtboxitemname.Text = row.Cells["ItemName"].Value.ToString();
                txtdescription.Text = row.Cells["Description"].Value.ToString();
                txtfound.Text = row.Cells["LocationFound"].Value.ToString();

                if (row.Cells["DateReported"].Value != null &&
                    DateTime.TryParse(row.Cells["DateReported"].Value.ToString(), out DateTime parsedDate))
                {
                    dtpreported.Value = parsedDate;
                }

                cbxstatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
        

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
