using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; // REQUIRED: For Exporting to CSV
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace Student_ID_Scanning_System
{
    public partial class Reports : Form
    {
        // 1. Connection String (Update 'root' and 'password' if yours are different)
        string connectionString = "server=localhost;database=student_records;user=root;password=;";

        public Reports()
        {
            InitializeComponent();
        }

        // -----------------------------------------------------------------
        // CUSTOM METHOD: Load Data from Database
        // -----------------------------------------------------------------
        // Updated method to accept both Search Term and Scan Type Filter
        private void LoadReportsData(string searchTerm = "", string scanTypeFilter = "All")
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Base Query
                    string query = @"SELECT 
                                r.report_id AS 'ID',
                                s.qr_id AS 'Student ID',
                                s.full_name AS 'Name',
                                s.section AS 'Section',
                                r.scan_type AS 'Scan Type',
                                r.report_date AS 'Date',
                                r.report_time AS 'Time',
                                r.std_status AS 'Status'
                             FROM reports r
                             JOIN students s ON r.qr_id = s.qr_id
                             WHERE 1=1"; // 'WHERE 1=1' is a trick to make appending 'AND' conditions easier

                    // 1. Apply Search Filter
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        query += " AND (s.full_name LIKE @search OR s.qr_id LIKE @search)";
                    }

                    // 2. Apply Scan Type Filter (Only if it's not "All")
                    if (scanTypeFilter != "All" && !string.IsNullOrWhiteSpace(scanTypeFilter))
                    {
                        query += " AND r.scan_type = @scanType";
                    }

                    // Add Order By
                    query += " ORDER BY r.report_date DESC, r.report_time DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    // Add Parameters
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    }

                    if (scanTypeFilter != "All" && !string.IsNullOrWhiteSpace(scanTypeFilter))
                    {
                        cmd.Parameters.AddWithValue("@scanType", scanTypeFilter);
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvReports.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        // -----------------------------------------------------------------
        // FORM EVENTS
        // -----------------------------------------------------------------

        private void Reports_Load(object sender, EventArgs e)
        {
            // Populate the Filter ComboBox
            cbFilterScanType.Items.Clear();
            cbFilterScanType.Items.Add("All");      // Option to reset filter
            cbFilterScanType.Items.Add("Barcode");
            cbFilterScanType.Items.Add("QR Code");
            cbFilterScanType.Items.Add("RFID");

            // Set default selection to "All"
            cbFilterScanType.SelectedIndex = 0;

            // Load Data
            LoadReportsData();

            // Set current Date/Time on labels immediately
            lblDate.Text = DateTime.Now.ToLongDateString();
            lblTime.Text = DateTime.Now.ToLongTimeString();

            // Optional: Timer to update time every second
            Timer t = new Timer();
            t.Interval = 1000;
            t.Tick += (s, args) => {
                lblTime.Text = DateTime.Now.ToLongTimeString();
                lblDate.Text = DateTime.Now.ToLongDateString();
            };
            t.Start();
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

        private void btnStudentRecord_Click(object sender, EventArgs e)
        {
            Student_Record studentRecord = new Student_Record();
            studentRecord.Show();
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
                // Logic to close instances safely
                // Note: Ensure your 'Instance' static properties are defined in those forms
                /* if (MainDashboard.Instance != null) MainDashboard.Instance.Close(); 
                   if (Scan_Screen.Instance != null) Scan_Screen.Instance.Close();
                */

                this.Hide();
                Login login = new Login();
                login.Show();
            }
        }

        // -----------------------------------------------------------------
        // FILTER SCAN TYPE FUNCTIONALITY
        // -----------------------------------------------------------------
        private void cbFilterScanType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. Get the selected item from the ComboBox
            string selectedType = cbFilterScanType.SelectedItem != null ? cbFilterScanType.SelectedItem.ToString() : "All";

            // 2. Get the current text from the Search Box (so we don't lose the search term)
            string currentSearch = tbSearchStudent.Text.Trim();

            // 3. Reload the data with both filters applied
            LoadReportsData(currentSearch, selectedType);
        }

        // -----------------------------------------------------------------
        // SEARCH FUNCTIONALITY
        // -----------------------------------------------------------------

        // Triggers when user types in search box
        private void tbSearchStudent_TextChanged(object sender, EventArgs e)
        {
            // Get current filter from dropdown
            string currentFilter = cbFilterScanType.SelectedItem != null ? cbFilterScanType.SelectedItem.ToString() : "All";

            // Reload data
            LoadReportsData(tbSearchStudent.Text.Trim(), currentFilter);
        }

        // Triggers when user clicks search button (Optional if TextChanged is used)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadReportsData(tbSearchStudent.Text.Trim());
        }

        // -----------------------------------------------------------------
        // EXPORT TO CSV FUNCTIONALITY
        // -----------------------------------------------------------------
        private void btnExportToCsv_Click(object sender, EventArgs e)
        {
            if (dgvReports.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "Student_Reports_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                bool fileError = false;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(sfd.FileName))
                    {
                        try
                        {
                            File.Delete(sfd.FileName);
                        }
                        catch (IOException ex)
                        {
                            fileError = true;
                            MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                        }
                    }

                    if (!fileError)
                    {
                        try
                        {
                            int columnCount = dgvReports.Columns.Count;
                            string columnNames = "";
                            string[] outputCsv = new string[dgvReports.Rows.Count + 1];

                            // Get Headers
                            for (int i = 0; i < columnCount; i++)
                            {
                                columnNames += dgvReports.Columns[i].HeaderText.ToString() + ",";
                            }
                            outputCsv[0] += columnNames;

                            // Get Rows
                            for (int i = 1; (i - 1) < dgvReports.Rows.Count; i++)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    var cellValue = dgvReports.Rows[i - 1].Cells[j].Value;
                                    outputCsv[i] += (cellValue != null ? cellValue.ToString() : "") + ",";
                                }
                            }

                            File.WriteAllLines(sfd.FileName, outputCsv, Encoding.UTF8);
                            MessageBox.Show("Data Exported Successfully!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error :" + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No Record To Export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // -----------------------------------------------------------------
        // UNUSED / PLACEHOLDER EVENTS
        // -----------------------------------------------------------------
        private void lblLogout_Click(object sender, EventArgs e) { }
        private void lblStudentRecord_Click(object sender, EventArgs e) { }
        private void lblDateAndTime_Click(object sender, EventArgs e) { }
        private void lblDate_Click(object sender, EventArgs e) { }
        private void lblTime_Click(object sender, EventArgs e) { }
        private void pbSearchIcon_Click(object sender, EventArgs e) { }
        private void dgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}

