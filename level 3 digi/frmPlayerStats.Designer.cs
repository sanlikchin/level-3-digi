namespace level_3_digi
{
    partial class frmPlayerStats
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
            lblGoalScored = new Label();
            lblGoalAssist = new Label();
            lblYellowCard = new Label();
            label4 = new Label();
            lblRedCard = new Label();
            lblMatchesPlayed = new Label();
            nudGoals = new NumericUpDown();
            nudAssists = new NumericUpDown();
            nudYellowCards = new NumericUpDown();
            nudRedCards = new NumericUpDown();
            nudMatchesPlayed = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            btnHome = new Button();
            lblPlayerId = new Label();
            lblPlayerName = new Label();
            ((System.ComponentModel.ISupportInitialize)nudGoals).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAssists).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYellowCards).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRedCards).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMatchesPlayed).BeginInit();
            SuspendLayout();
            // 
            // lblGoalScored
            // 
            lblGoalScored.AutoSize = true;
            lblGoalScored.Location = new Point(91, 135);
            lblGoalScored.Name = "lblGoalScored";
            lblGoalScored.Size = new Size(99, 20);
            lblGoalScored.TabIndex = 0;
            lblGoalScored.Text = "Goals Scored:";
            // 
            // lblGoalAssist
            // 
            lblGoalAssist.AutoSize = true;
            lblGoalAssist.Location = new Point(102, 178);
            lblGoalAssist.Name = "lblGoalAssist";
            lblGoalAssist.Size = new Size(90, 20);
            lblGoalAssist.TabIndex = 1;
            lblGoalAssist.Text = "Goals Assist:";
            // 
            // lblYellowCard
            // 
            lblYellowCard.AutoSize = true;
            lblYellowCard.Location = new Point(38, 221);
            lblYellowCard.Name = "lblYellowCard";
            lblYellowCard.Size = new Size(154, 20);
            lblYellowCard.TabIndex = 2;
            lblYellowCard.Text = "Yellow Card Recieved:";
            lblYellowCard.Click += lblYellowCard_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(322, 9);
            label4.Name = "label4";
            label4.Size = new Size(120, 26);
            label4.TabIndex = 3;
            label4.Text = "Add Scores";
            // 
            // lblRedCard
            // 
            lblRedCard.AutoSize = true;
            lblRedCard.Location = new Point(55, 263);
            lblRedCard.Name = "lblRedCard";
            lblRedCard.Size = new Size(137, 20);
            lblRedCard.TabIndex = 4;
            lblRedCard.Text = "Red Card Recieved:";
            lblRedCard.Click += lblRedCard_Click;
            // 
            // lblMatchesPlayed
            // 
            lblMatchesPlayed.AutoSize = true;
            lblMatchesPlayed.Location = new Point(75, 307);
            lblMatchesPlayed.Name = "lblMatchesPlayed";
            lblMatchesPlayed.Size = new Size(115, 20);
            lblMatchesPlayed.TabIndex = 5;
            lblMatchesPlayed.Text = "Matches Played:";
            // 
            // nudGoals
            // 
            nudGoals.Location = new Point(198, 128);
            nudGoals.Name = "nudGoals";
            nudGoals.Size = new Size(150, 27);
            nudGoals.TabIndex = 6;
            // 
            // nudAssists
            // 
            nudAssists.Location = new Point(198, 214);
            nudAssists.Name = "nudAssists";
            nudAssists.Size = new Size(150, 27);
            nudAssists.TabIndex = 7;
            // 
            // nudYellowCards
            // 
            nudYellowCards.Location = new Point(198, 171);
            nudYellowCards.Name = "nudYellowCards";
            nudYellowCards.Size = new Size(150, 27);
            nudYellowCards.TabIndex = 8;
            // 
            // nudRedCards
            // 
            nudRedCards.Location = new Point(198, 256);
            nudRedCards.Name = "nudRedCards";
            nudRedCards.Size = new Size(150, 27);
            nudRedCards.TabIndex = 9;
            // 
            // nudMatchesPlayed
            // 
            nudMatchesPlayed.Location = new Point(198, 300);
            nudMatchesPlayed.Name = "nudMatchesPlayed";
            nudMatchesPlayed.Size = new Size(150, 27);
            nudMatchesPlayed.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(495, 128);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(133, 44);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(495, 209);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(133, 44);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(495, 283);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(133, 44);
            btnHome.TabIndex = 14;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // lblPlayerId
            // 
            lblPlayerId.AutoSize = true;
            lblPlayerId.Location = new Point(119, 95);
            lblPlayerId.Name = "lblPlayerId";
            lblPlayerId.Size = new Size(71, 20);
            lblPlayerId.TabIndex = 15;
            lblPlayerId.Text = "Player ID:";
            // 
            // lblPlayerName
            // 
            lblPlayerName.AutoSize = true;
            lblPlayerName.Location = new Point(97, 52);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new Size(96, 20);
            lblPlayerName.TabIndex = 16;
            lblPlayerName.Text = "Player Name:";
            lblPlayerName.Click += lblPlayerName_Click;
            // 
            // frmPlayerStats
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPlayerName);
            Controls.Add(lblPlayerId);
            Controls.Add(btnHome);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(nudMatchesPlayed);
            Controls.Add(nudRedCards);
            Controls.Add(nudYellowCards);
            Controls.Add(nudAssists);
            Controls.Add(nudGoals);
            Controls.Add(lblMatchesPlayed);
            Controls.Add(lblRedCard);
            Controls.Add(label4);
            Controls.Add(lblYellowCard);
            Controls.Add(lblGoalAssist);
            Controls.Add(lblGoalScored);
            Name = "frmPlayerStats";
            Text = "frmPlayerStats";
            Load += frmPlayerStats_Load;
            ((System.ComponentModel.ISupportInitialize)nudGoals).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAssists).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYellowCards).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRedCards).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMatchesPlayed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGoalScored;
        private Label lblGoalAssist;
        private Label lblYellowCard;
        private Label label4;
        private Label lblRedCard;
        private Label lblMatchesPlayed;
        private NumericUpDown nudGoals;
        private NumericUpDown nudAssists;
        private NumericUpDown nudYellowCards;
        private NumericUpDown nudRedCards;
        private NumericUpDown nudMatchesPlayed;
        private Button btnSave;
        private Button btnCancel;
        private Button btnHome;
        private Label lblPlayerId;
        private Label lblPlayerName;
    }
}