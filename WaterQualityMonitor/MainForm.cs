using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaterQualityMonitor
{
    public partial class MainForm : Form
    {
        // ADD THIS LINE HERE to fix the CS0103 errors
        private bool isCityView = false;

        public MainForm()
        {
            InitializeComponent();
        }

        // CORRECTED: Added proper parameters to match the Designer's expectation
        private void MainForm_Load(object sender, EventArgs e)
        {
            SetupUI();
        }

        private void SetupUI()
        {
            // --- Initial Visibility Settings ---
            lblLoading.Visible = false;
            lblLoadingButton.Visible = false; // Using the button version from your designer
            pnlDetails.Visible = false;
            btnStationMarker.Visible = false;

            // --- Map Setup ---
            // Designer defaults to Newport; we'll start with National view
            picMap.Image = Properties.Resources.USA_Map;

            // --- Fix Image Layouts ---
            // Ensures markers and navigation icons fit their button sizes
            btnStationMarker.BackgroundImageLayout = ImageLayout.Stretch;
            imgPanIn.BackgroundImageLayout = ImageLayout.Stretch;
            imgPanOut.BackgroundImageLayout = ImageLayout.Stretch;
            imgInfo.BackgroundImageLayout = ImageLayout.Stretch;

            // --- Initial Search State ---
            btnSearch.Enabled = false;
        }

        // --- Core Logic: Loading Simulation (1200ms) ---
        private async Task TriggerLoadingAsync()
        {
            // Show the loading symbol defined in your designer
            lblLoadingButton.Visible = true;
            lblLoadingButton.BringToFront();
            lblLoadingButton.Refresh();

            // Quality Attribute: Responsiveness (Wait 1.2 seconds)
            await Task.Delay(1200);

            lblLoadingButton.Visible = false;
        }

        // --- Search Functionality ---
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.ToLower().Contains("newport"))
            {
                await TriggerLoadingAsync();

                isCityView = true;
                picMap.Image = Properties.Resources.Newport_Map;
                btnStationMarker.Visible = true;
                lblInstructions.Text = "Click the station marker for details.";
                lblInstructions.ForeColor = Color.Black;
            }
            else
            {
                // IH#7: Error Prevention
                MessageBox.Show("Please search for 'Newport' to see local data.", "City Not Found");
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Stop Windows "ding" sound
                if (btnSearch.Enabled) btnSearch_Click(this, new EventArgs());
            }
        }

        // --- Station Marker and Report Panel ---
        private void btnStationMarker_Click(object sender, EventArgs e)
        {
            pnlDetails.Visible = true;
            pnlDetails.BringToFront();

            // Populating the labels defined in your designer
            lblStationAlpha.Text = "Station Alpha";
            lblPHStatsStationAlpha.Text = "PH: 7.2";
            lblTempStatsStationAlpha.Text = "Temperature: 54.5°F";
        }

        private void btnFullReport_Click(object sender, EventArgs e)
        {
            // IH#3: Information Control - Expanding the report
            if (pnlDetails.Height < 250)
            {
                pnlDetails.Height += 120;
                lblLastUpdated.Text = "FULL ECOLOGICAL REPORT\n" +
                                      "Turbidity: 1.2 NTU\n" +
                                      "DO: 8.5 mg/L\n" +
                                      "Salinity: 32 ppt\n" +
                                      "Bacteria: SAFE";
                btnFullReport.Text = "Collapse Report";
            }
            else
            {
                pnlDetails.Height -= 120;
                lblLastUpdated.Text = "last updated 26 seconds ago";
                btnFullReport.Text = "Click here for Full Report";
            }
        }

        // --- Navigation Buttons ---
        private async void imgPanIn_Click(object sender, EventArgs e)
        {
            await TriggerLoadingAsync();
            isCityView = true;
            picMap.Image = Properties.Resources.Newport_Map;
            btnStationMarker.Visible = true;
        }
        private async void imgPanOut_Click(object sender, EventArgs e)
        {
            await TriggerLoadingAsync();
            isCityView = false;
            picMap.Image = Properties.Resources.USA_Map;
            btnStationMarker.Visible = false;
            pnlDetails.Visible = false;
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            // Added confirmation prompt to ensure user wants to return to National View
            DialogResult result = MessageBox.Show(
                "Are you sure you want to reset and return to the National View?",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Only execute the reset if the user clicks 'Yes'
            if (result == DialogResult.Yes)
            {
                isCityView = false;
                picMap.Image = Properties.Resources.USA_Map;
                pnlDetails.Visible = false;
                btnStationMarker.Visible = false;

                txtSearch.Text = "Enter City, State...";
                txtSearch.ForeColor = SystemColors.WindowFrame;

                lblInstructions.Text = "Select a Station to view data.";
                lblInstructions.ForeColor = Color.Red;
            }
        }

        private void imgInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Water Quality Monitor Legend:\n- Blue Pins: Monitoring Stations\n (Click a blue pin for station specific stats!)\n- Pan In/Out to change zoom.", "Information");
        }

        // --- Placeholder Logic ---
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Enable search only if the placeholder is gone and text exists
            btnSearch.Enabled = !string.IsNullOrWhiteSpace(txtSearch.Text) &&
                                 txtSearch.Text != "Enter City, State...";
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Enter City, State...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black; // Switch from grey to active text color
            }
        }
        private void txtSearch_Leave(object sender, EventArgs e)
        {
            // If the user clicks away and the box is empty, put the placeholder back
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Enter City, State...";
                txtSearch.ForeColor = SystemColors.WindowFrame;
            }
        }
    }
}