
namespace WaterQualityMonitor
{
    partial class MainForm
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
            btnSearch = new Button();
            btnReset = new Button();
            txtSearch = new TextBox();
            lblInstructions = new Label();
            picMap = new PictureBox();
            imgPanOut = new Button();
            imgPanIn = new Button();
            imgInfo = new Button();
            btnStationMarker = new Button();
            lblLoading = new Label();
            lblLoadingButton = new Button();
            pnlDetails = new Panel();
            lblTempStatsStationAlpha = new Label();
            lblLastUpdated = new Label();
            btnFullReport = new Button();
            lblPHStatsStationAlpha = new Label();
            lblStationAlpha = new Label();
            ((System.ComponentModel.ISupportInitialize)picMap).BeginInit();
            pnlDetails.SuspendLayout();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.BackgroundImage = Properties.Resources.Search_Icon;
            btnSearch.BackgroundImageLayout = ImageLayout.Stretch;
            btnSearch.Location = new Point(681, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(22, 23);
            btnSearch.TabIndex = 0;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReset
            // 
            btnReset.BackgroundImage = Properties.Resources.Reset_Icon;
            btnReset.BackgroundImageLayout = ImageLayout.None;
            btnReset.Location = new Point(709, 12);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(79, 23);
            btnReset.TabIndex = 1;
            btnReset.Text = "Reset";
            btnReset.TextAlign = ContentAlignment.MiddleRight;
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // txtSearch
            // 
            txtSearch.ForeColor = SystemColors.WindowFrame;
            txtSearch.Location = new Point(43, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(660, 23);
            txtSearch.TabIndex = 2;
            txtSearch.Text = "Enter City, State...";
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.Leave += txtSearch_Leave;
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.BackColor = SystemColors.GradientActiveCaption;
            lblInstructions.ForeColor = Color.Red;
            lblInstructions.Location = new Point(293, 53);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(157, 15);
            lblInstructions.TabIndex = 3;
            lblInstructions.Text = "Select a Station to view data.";
            // 
            // picMap
            // 
            picMap.BackgroundImage = Properties.Resources.Newport_Map;
            picMap.Image = Properties.Resources.Newport_Map;
            picMap.Location = new Point(12, 41);
            picMap.Name = "picMap";
            picMap.Size = new Size(833, 435);
            picMap.SizeMode = PictureBoxSizeMode.StretchImage;
            picMap.TabIndex = 4;
            picMap.TabStop = false;
            // 
            // imgPanOut
            // 
            imgPanOut.BackgroundImage = Properties.Resources.Pan_Out;
            imgPanOut.BackgroundImageLayout = ImageLayout.Stretch;
            imgPanOut.Location = new Point(34, 225);
            imgPanOut.Name = "imgPanOut";
            imgPanOut.Size = new Size(51, 48);
            imgPanOut.TabIndex = 5;
            imgPanOut.UseVisualStyleBackColor = true;
            imgPanOut.Click += imgPanOut_Click;
            // 
            // imgPanIn
            // 
            imgPanIn.BackgroundImage = Properties.Resources.Pan_In;
            imgPanIn.BackgroundImageLayout = ImageLayout.Stretch;
            imgPanIn.Location = new Point(34, 165);
            imgPanIn.Name = "imgPanIn";
            imgPanIn.Size = new Size(51, 54);
            imgPanIn.TabIndex = 6;
            imgPanIn.UseVisualStyleBackColor = true;
            imgPanIn.Click += imgPanIn_Click;
            // 
            // imgInfo
            // 
            imgInfo.BackgroundImage = Properties.Resources.Info_Button;
            imgInfo.BackgroundImageLayout = ImageLayout.Stretch;
            imgInfo.Location = new Point(12, 12);
            imgInfo.Name = "imgInfo";
            imgInfo.Size = new Size(25, 25);
            imgInfo.TabIndex = 7;
            imgInfo.UseVisualStyleBackColor = true;
            imgInfo.Click += imgInfo_Click;
            // 
            // btnStationMarker
            // 
            btnStationMarker.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnStationMarker.BackgroundImage = Properties.Resources.Station_Marker;
            btnStationMarker.BackgroundImageLayout = ImageLayout.Stretch;
            btnStationMarker.Location = new Point(438, 179);
            btnStationMarker.Name = "btnStationMarker";
            btnStationMarker.Size = new Size(23, 27);
            btnStationMarker.TabIndex = 8;
            btnStationMarker.UseVisualStyleBackColor = true;
            btnStationMarker.Click += btnStationMarker_Click;
            // 
            // lblLoading
            // 
            lblLoading.AutoSize = true;
            lblLoading.Image = Properties.Resources.Loading_Wheel;
            lblLoading.ImageAlign = ContentAlignment.MiddleLeft;
            lblLoading.Location = new Point(622, 397);
            lblLoading.Name = "lblLoading";
            lblLoading.Size = new Size(0, 15);
            lblLoading.TabIndex = 9;
            lblLoading.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLoadingButton
            // 
            lblLoadingButton.AutoSize = true;
            lblLoadingButton.BackgroundImage = Properties.Resources.Loading_Wheel;
            lblLoadingButton.BackgroundImageLayout = ImageLayout.Stretch;
            lblLoadingButton.Location = new Point(752, 370);
            lblLoadingButton.Name = "lblLoadingButton";
            lblLoadingButton.Size = new Size(60, 72);
            lblLoadingButton.TabIndex = 10;
            lblLoadingButton.UseVisualStyleBackColor = true;
            // 
            // pnlDetails
            // 
            pnlDetails.Controls.Add(lblTempStatsStationAlpha);
            pnlDetails.Controls.Add(lblLastUpdated);
            pnlDetails.Controls.Add(btnFullReport);
            pnlDetails.Controls.Add(lblPHStatsStationAlpha);
            pnlDetails.Controls.Add(lblStationAlpha);
            pnlDetails.Location = new Point(467, 195);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(181, 199);
            pnlDetails.TabIndex = 11;
            pnlDetails.Visible = false;
            pnlDetails.AutoSizeChanged += btnFullReport_Click;
            // 
            // lblTempStatsStationAlpha
            // 
            lblTempStatsStationAlpha.AutoSize = true;
            lblTempStatsStationAlpha.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTempStatsStationAlpha.Location = new Point(10, 65);
            lblTempStatsStationAlpha.Name = "lblTempStatsStationAlpha";
            lblTempStatsStationAlpha.Size = new Size(157, 25);
            lblTempStatsStationAlpha.TabIndex = 4;
            lblTempStatsStationAlpha.Text = "Temperature: ****";
            // 
            // lblLastUpdated
            // 
            lblLastUpdated.AutoSize = true;
            lblLastUpdated.ForeColor = SystemColors.ControlDarkDark;
            lblLastUpdated.Location = new Point(12, 157);
            lblLastUpdated.MaximumSize = new Size(180, 0);
            lblLastUpdated.Name = "lblLastUpdated";
            lblLastUpdated.Size = new Size(156, 15);
            lblLastUpdated.TabIndex = 3;
            lblLastUpdated.Text = "last updated 26 seconds ago";
            // 
            // btnFullReport
            // 
            btnFullReport.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFullReport.ForeColor = SystemColors.HotTrack;
            btnFullReport.Location = new Point(10, 104);
            btnFullReport.Name = "btnFullReport";
            btnFullReport.Size = new Size(157, 50);
            btnFullReport.TabIndex = 2;
            btnFullReport.Text = "Click here for Full Report";
            btnFullReport.UseVisualStyleBackColor = true;
            btnFullReport.Click += btnFullReport_Click;
            // 
            // lblPHStatsStationAlpha
            // 
            lblPHStatsStationAlpha.AutoSize = true;
            lblPHStatsStationAlpha.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblPHStatsStationAlpha.Location = new Point(12, 39);
            lblPHStatsStationAlpha.Name = "lblPHStatsStationAlpha";
            lblPHStatsStationAlpha.Size = new Size(77, 25);
            lblPHStatsStationAlpha.TabIndex = 1;
            lblPHStatsStationAlpha.Text = "PH: ****";
            // 
            // lblStationAlpha
            // 
            lblStationAlpha.AllowDrop = true;
            lblStationAlpha.AutoSize = true;
            lblStationAlpha.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStationAlpha.Location = new Point(20, 8);
            lblStationAlpha.Name = "lblStationAlpha";
            lblStationAlpha.Size = new Size(147, 30);
            lblStationAlpha.TabIndex = 0;
            lblStationAlpha.Text = "Station Alpha";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 471);
            Controls.Add(lblLoadingButton);
            Controls.Add(btnStationMarker);
            Controls.Add(pnlDetails);
            Controls.Add(lblLoading);
            Controls.Add(imgInfo);
            Controls.Add(imgPanIn);
            Controls.Add(imgPanOut);
            Controls.Add(lblInstructions);
            Controls.Add(btnReset);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(picMap);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)picMap).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Button btnSearch;
        private Button btnReset;
        private TextBox txtSearch;
        private Label lblInstructions;
        private PictureBox picMap;
        private Button imgPanOut;
        private Button imgPanIn;
        private Button imgInfo;
        private Button btnStationMarker;
        private Label lblLoading;
        private Button lblLoadingButton;
        private Panel pnlDetails;
        private Label lblStationAlpha;
        private Label lblPHStatsStationAlpha;
        private Button btnFullReport;
        private Label lblLastUpdated;
        private Label lblTempStatsStationAlpha;
    }
}