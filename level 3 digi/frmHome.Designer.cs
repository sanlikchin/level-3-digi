namespace level_3_digi
{
    partial class frmHome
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            btnPlayerList = new Button();
            btnExit = new Button();
            lblMenu = new Label();
            chtTeamPlayers = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnSummary = new Button();
            ((System.ComponentModel.ISupportInitialize)chtTeamPlayers).BeginInit();
            SuspendLayout();
            // 
            // btnPlayerList
            // 
            btnPlayerList.Location = new Point(12, 48);
            btnPlayerList.Name = "btnPlayerList";
            btnPlayerList.Size = new Size(166, 38);
            btnPlayerList.TabIndex = 0;
            btnPlayerList.Text = "Add Player/ Player List";
            btnPlayerList.UseVisualStyleBackColor = true;
            btnPlayerList.Click += btnCreatePlayer_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(12, 315);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 35);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += button6_Click;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMenu.Location = new Point(12, 9);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(234, 26);
            lblMenu.TabIndex = 8;
            lblMenu.Text = "Football Manager Menu";
            // 
            // chtTeamPlayers
            // 
            chartArea1.Name = "ChartArea1";
            chtTeamPlayers.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chtTeamPlayers.Legends.Add(legend1);
            chtTeamPlayers.Location = new Point(381, 9);
            chtTeamPlayers.Name = "chtTeamPlayers";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chtTeamPlayers.Series.Add(series1);
            chtTeamPlayers.Size = new Size(407, 341);
            chtTeamPlayers.TabIndex = 9;
            chtTeamPlayers.Text = "Players In Each Team Chart";
            chtTeamPlayers.Click += chtTeamPlayers_Click;
            // 
            // btnSummary
            // 
            btnSummary.Location = new Point(12, 117);
            btnSummary.Name = "btnSummary";
            btnSummary.Size = new Size(150, 39);
            btnSummary.TabIndex = 10;
            btnSummary.Text = "Summary";
            btnSummary.UseVisualStyleBackColor = true;
            btnSummary.Click += btnSummary_Click;
            // 
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 369);
            Controls.Add(btnSummary);
            Controls.Add(chtTeamPlayers);
            Controls.Add(lblMenu);
            Controls.Add(btnExit);
            Controls.Add(btnPlayerList);
            Name = "frmHome";
            Text = "frmHome";
            Load += frmHome_Load;
            ((System.ComponentModel.ISupportInitialize)chtTeamPlayers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPlayerList;
        private Button btnExit;
        private Label lblMenu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtTeamPlayers;
        private Button btnSummary;
    }
}