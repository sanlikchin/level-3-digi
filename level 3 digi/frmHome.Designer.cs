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
            btnCreateTeam = new Button();
            btnMatchMaker = new Button();
            btnMatchSchedule = new Button();
            btnGameTable = new Button();
            btnExit = new Button();
            lblMenu = new Label();
            chtTeamPlayers = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)chtTeamPlayers).BeginInit();
            SuspendLayout();
            // 
            // btnPlayerList
            // 
            btnPlayerList.Location = new Point(12, 38);
            btnPlayerList.Name = "btnPlayerList";
            btnPlayerList.Size = new Size(150, 38);
            btnPlayerList.TabIndex = 0;
            btnPlayerList.Text = "Player List";
            btnPlayerList.UseVisualStyleBackColor = true;
            btnPlayerList.Click += btnCreatePlayer_Click;
            // 
            // btnCreateTeam
            // 
            btnCreateTeam.Location = new Point(12, 97);
            btnCreateTeam.Name = "btnCreateTeam";
            btnCreateTeam.Size = new Size(150, 39);
            btnCreateTeam.TabIndex = 1;
            btnCreateTeam.Text = "Create Team";
            btnCreateTeam.UseVisualStyleBackColor = true;
            // 
            // btnMatchMaker
            // 
            btnMatchMaker.Location = new Point(12, 157);
            btnMatchMaker.Name = "btnMatchMaker";
            btnMatchMaker.Size = new Size(150, 39);
            btnMatchMaker.TabIndex = 2;
            btnMatchMaker.Text = "Match Maker";
            btnMatchMaker.UseVisualStyleBackColor = true;
            // 
            // btnMatchSchedule
            // 
            btnMatchSchedule.Location = new Point(12, 266);
            btnMatchSchedule.Name = "btnMatchSchedule";
            btnMatchSchedule.Size = new Size(150, 38);
            btnMatchSchedule.TabIndex = 3;
            btnMatchSchedule.Text = "Match Schedule";
            btnMatchSchedule.UseVisualStyleBackColor = true;
            btnMatchSchedule.Click += button4_Click;
            // 
            // btnGameTable
            // 
            btnGameTable.Location = new Point(12, 212);
            btnGameTable.Name = "btnGameTable";
            btnGameTable.Size = new Size(150, 36);
            btnGameTable.TabIndex = 4;
            btnGameTable.Text = "Game Table";
            btnGameTable.UseVisualStyleBackColor = true;
            btnGameTable.Click += button5_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(12, 403);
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
            lblMenu.Location = new Point(554, 9);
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
            chtTeamPlayers.Location = new Point(381, 97);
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
            // frmHome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chtTeamPlayers);
            Controls.Add(lblMenu);
            Controls.Add(btnExit);
            Controls.Add(btnGameTable);
            Controls.Add(btnMatchSchedule);
            Controls.Add(btnMatchMaker);
            Controls.Add(btnCreateTeam);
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
        private Button btnCreateTeam;
        private Button btnMatchMaker;
        private Button btnMatchSchedule;
        private Button btnGameTable;
        private Button btnExit;
        private Label lblMenu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chtTeamPlayers;
    }
}