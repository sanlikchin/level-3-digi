namespace level_3_digi
{
    partial class frmAddHouseTeam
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
            lsvPlayer = new ListView();
            btnAddTeam = new Button();
            btnProceed = new Button();
            btnHome = new Button();
            tbxSearch = new TextBox();
            lblAddHouseTeam = new Label();
            lblSearch = new Label();
            SuspendLayout();
            // 
            // lsvPlayer
            // 
            lsvPlayer.Location = new Point(233, 142);
            lsvPlayer.Name = "lsvPlayer";
            lsvPlayer.Size = new Size(355, 121);
            lsvPlayer.TabIndex = 0;
            lsvPlayer.UseCompatibleStateImageBehavior = false;
            lsvPlayer.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // btnAddTeam
            // 
            btnAddTeam.Location = new Point(12, 337);
            btnAddTeam.Name = "btnAddTeam";
            btnAddTeam.Size = new Size(198, 67);
            btnAddTeam.TabIndex = 1;
            btnAddTeam.Text = "Add Team";
            btnAddTeam.UseVisualStyleBackColor = true;
            // 
            // btnProceed
            // 
            btnProceed.Location = new Point(300, 337);
            btnProceed.Name = "btnProceed";
            btnProceed.Size = new Size(198, 67);
            btnProceed.TabIndex = 2;
            btnProceed.Text = "Proceed";
            btnProceed.UseVisualStyleBackColor = true;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(590, 337);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(198, 67);
            btnHome.TabIndex = 3;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // tbxSearch
            // 
            tbxSearch.Location = new Point(233, 98);
            tbxSearch.Name = "tbxSearch";
            tbxSearch.Size = new Size(355, 27);
            tbxSearch.TabIndex = 4;
            tbxSearch.TextChanged += textBox1_TextChanged;
            // 
            // lblAddHouseTeam
            // 
            lblAddHouseTeam.AutoSize = true;
            lblAddHouseTeam.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddHouseTeam.Location = new Point(233, 9);
            lblAddHouseTeam.Name = "lblAddHouseTeam";
            lblAddHouseTeam.Size = new Size(309, 33);
            lblAddHouseTeam.TabIndex = 5;
            lblAddHouseTeam.Text = "Add Player to House Team";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(157, 100);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(70, 22);
            lblSearch.TabIndex = 6;
            lblSearch.Text = "Search:";
            lblSearch.Click += label1_Click;
            // 
            // frmAddHouseTeam
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSearch);
            Controls.Add(lblAddHouseTeam);
            Controls.Add(tbxSearch);
            Controls.Add(btnHome);
            Controls.Add(btnProceed);
            Controls.Add(btnAddTeam);
            Controls.Add(lsvPlayer);
            Name = "frmAddHouseTeam";
            Text = "frmAddHouseTeam";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lsvPlayer;
        private Button btnAddTeam;
        private Button btnProceed;
        private Button btnHome;
        private TextBox tbxSearch;
        private Label lblAddHouseTeam;
        private Label lblSearch;
    }
}