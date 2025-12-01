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
using System.IO;
using System.Xml.Linq;
using MySqlConnector;

namespace Student_ID_Scanning_System
{
    public partial class Student_Record : Form
    {
        public static Student_Record Instance { get; private set; }
        public Student_Record()
        {
            InitializeComponent();
            Instance = this;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            MainDashboard mainDashboard = new MainDashboard();
            mainDashboard.Show();
            this.Hide();
        }

        private void btnScanID_Click(object sender, EventArgs e)
        {
            Scan_Screen scanScreen = new Scan_Screen();
            scanScreen.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reports reports = new Reports();
            reports.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            ConfirmLogout();
        }
        private void ConfirmLogout()
        {
            DialogResult result = MessageBox.Show(
                   "Are you sure you want to logout?",
                   "Logout Confirmation",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question
               );

            if (result == DialogResult.Yes)
            {
                // Close other forms manually
                if (MainDashboard.Instance != null)
                    MainDashboard.Instance.Close();

                if (Scan_Screen.Instance != null)
                    Scan_Screen.Instance.Close();

                // Hide current form
                this.Hide();

                // Show login form
                Login login = new Login();
                login.Show();

            }
        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            // Create file dialog
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Show image preview in PictureBox
                imagePicture.Image = Image.FromFile(ofd.FileName);
                imagePicture.SizeMode = PictureBoxSizeMode.StretchImage; 

                // Save filename (for DB insert later)
                string photoFileName = Path.GetFileName(ofd.FileName);

                // Copy image into your app folder (optional, keeps things organized)
                string destinationPath = Path.Combine(Application.StartupPath, "images", photoFileName);
                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "images"));
                File.Copy(ofd.FileName, destinationPath, true);

                // Store filename in textbox for DB
                txtPhotoPath.Text = photoFileName;
            }

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user=root;database=student_records;port=3306;password=;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = @"INSERT INTO students 
                        (qr_id, barcode_id, rfid, full_name, course, year_level, section, std_status, email, phone_number, address, photo_path) 
                        VALUES (@qr_id, @barcode_id, @rfid, @full_name, @course, @year_level, @section, @std_status, @email, @phone_number, @address, @photo_path)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Bind parameters from your input fields
                    cmd.Parameters.AddWithValue("@qr_id", Convert.ToInt32(txtStudentId.Text)); // qr_id is INT
                    cmd.Parameters.AddWithValue("@barcode_id", txtBarcodeId.Text);
                    cmd.Parameters.AddWithValue("@rfid", txtRFID.Text); // new RFID field
                    cmd.Parameters.AddWithValue("@full_name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@course", cmbCourse.Text); // must match ENUM values
                    cmd.Parameters.AddWithValue("@year_level", cmbYearLevel.Text); // must match ENUM values
                    cmd.Parameters.AddWithValue("@section", cmbSection.Text); // must match ENUM values
                    cmd.Parameters.AddWithValue("@std_status", cmbStatus.Text); // must match ENUM values
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@phone_number", txtPhoneNumber.Text);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@photo_path", txtPhotoPath.Text);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("✅ Student record added successfully!");

                        // Clear fields after submission
                        txtStudentId.Clear();
                        txtBarcodeId.Clear();
                        txtRFID.Clear();
                        txtFullName.Clear();
                        txtPhoneNumber.Clear();
                        txtEmail.Clear();
                        txtAddress.Clear();
                        txtPhotoPath.Clear();
                        cmbCourse.SelectedIndex = -1;
                        cmbYearLevel.SelectedIndex = -1;
                        cmbSection.SelectedIndex = -1;
                        cmbStatus.SelectedIndex = -1;
                        imagePicture.Image = null;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("❌ Error: " + ex.Message);
                    }
                }
            }
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
