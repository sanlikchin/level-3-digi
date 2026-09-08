namespace level_3_digi
{
    partial class frmEditPlayer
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
            tbxFirstName = new TextBox();
            lblTitle = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblPositions = new Label();
            label3 = new Label();
            tbxLastName = new TextBox();
            tbxPositions = new TextBox();
            btnHome = new Button();
            btnSave = new Button();
            lblHouse = new Label();
            btnCancel = new Button();
            lblYearGroup = new Label();
            nudYearGroup = new NumericUpDown();
            lblPlayerId = new Label();
            cmbHouse = new ComboBox();
            lblTeam = new Label();
            cmbTeam = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudYearGroup).BeginInit();
            SuspendLayout();
            // 
            // tbxFirstName
            // 
            tbxFirstName.Location = new Point(327, 145);
            tbxFirstName.Name = "tbxFirstName";
            tbxFirstName.Size = new Size(345, 27);
            tbxFirstName.TabIndex = 0;
            tbxFirstName.TextChanged += textBox1_TextChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(409, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 33);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Add Player ";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(205, 144);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(120, 26);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.BackColor = SystemColors.Control;
            lblLastName.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(205, 177);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(116, 26);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Last Name:";
            lblLastName.Click += lbllastname_Click;
            // 
            // lblPositions
            // 
            lblPositions.AutoSize = true;
            lblPositions.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPositions.Location = new Point(218, 210);
            lblPositions.Name = "lblPositions";
            lblPositions.Size = new Size(103, 26);
            lblPositions.TabIndex = 4;
            lblPositions.Text = "Positions:";
            lblPositions.Click += lblpositions_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 234);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 5;
            // 
            // tbxLastName
            // 
            tbxLastName.Location = new Point(327, 178);
            tbxLastName.Name = "tbxLastName";
            tbxLastName.Size = new Size(345, 27);
            tbxLastName.TabIndex = 6;
            tbxLastName.TextChanged += tbxLastName_TextChanged;
            // 
            // tbxPositions
            // 
            tbxPositions.Location = new Point(327, 211);
            tbxPositions.Name = "tbxPositions";
            tbxPositions.Size = new Size(345, 27);
            tbxPositions.TabIndex = 7;
            tbxPositions.TextChanged += textBox3_TextChanged;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(813, 395);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(145, 43);
            btnHome.TabIndex = 8;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(327, 376);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(145, 43);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblHouse
            // 
            lblHouse.AutoSize = true;
            lblHouse.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHouse.Location = new Point(243, 278);
            lblHouse.Name = "lblHouse";
            lblHouse.Size = new Size(76, 26);
            lblHouse.TabIndex = 10;
            lblHouse.Text = "House:";
            lblHouse.Click += lblHouse_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(478, 376);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(145, 43);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblYearGroup
            // 
            lblYearGroup.AutoSize = true;
            lblYearGroup.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblYearGroup.Location = new Point(199, 245);
            lblYearGroup.Name = "lblYearGroup";
            lblYearGroup.Size = new Size(120, 26);
            lblYearGroup.TabIndex = 14;
            lblYearGroup.Text = "YearGroup:";
            lblYearGroup.Click += label1_Click;
            // 
            // nudYearGroup
            // 
            nudYearGroup.Location = new Point(327, 244);
            nudYearGroup.Name = "nudYearGroup";
            nudYearGroup.Size = new Size(345, 27);
            nudYearGroup.TabIndex = 15;
            nudYearGroup.ValueChanged += nudYearGroup_ValueChanged;
            // 
            // lblPlayerId
            // 
            lblPlayerId.AutoSize = true;
            lblPlayerId.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlayerId.Location = new Point(220, 111);
            lblPlayerId.Name = "lblPlayerId";
            lblPlayerId.Size = new Size(101, 26);
            lblPlayerId.TabIndex = 16;
            lblPlayerId.Text = "Player ID";
            lblPlayerId.Click += lblPlayerId_Click;
            // 
            // cmbHouse
            // 
            cmbHouse.FormattingEnabled = true;
            cmbHouse.Items.AddRange(new object[] { "Colin", "Forest", "Redwood ", "Reignier " });
            cmbHouse.Location = new Point(327, 276);
            cmbHouse.Name = "cmbHouse";
            cmbHouse.Size = new Size(345, 28);
            cmbHouse.TabIndex = 17;
            cmbHouse.SelectedIndexChanged += cmbHouse_SelectedIndexChanged;
            // 
            // lblTeam
            // 
            lblTeam.AutoSize = true;
            lblTeam.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTeam.Location = new Point(251, 310);
            lblTeam.Name = "lblTeam";
            lblTeam.Size = new Size(68, 26);
            lblTeam.TabIndex = 18;
            lblTeam.Text = "Team:";
            // 
            // cmbTeam
            // 
            cmbTeam.FormattingEnabled = true;
            cmbTeam.Items.AddRange(new object[] { "Junior Social ", "Junior Competetive ", "Senior Social ", "Senior Competetive" });
            cmbTeam.Location = new Point(327, 310);
            cmbTeam.Name = "cmbTeam";
            cmbTeam.Size = new Size(345, 28);
            cmbTeam.TabIndex = 19;
            cmbTeam.SelectedIndexChanged += cmbTeam_SelectedIndexChanged;
            // 
            // frmEditPlayer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 450);
            Controls.Add(cmbTeam);
            Controls.Add(lblTeam);
            Controls.Add(cmbHouse);
            Controls.Add(lblPlayerId);
            Controls.Add(nudYearGroup);
            Controls.Add(lblYearGroup);
            Controls.Add(btnCancel);
            Controls.Add(lblHouse);
            Controls.Add(btnSave);
            Controls.Add(btnHome);
            Controls.Add(tbxPositions);
            Controls.Add(tbxLastName);
            Controls.Add(label3);
            Controls.Add(lblPositions);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(lblTitle);
            Controls.Add(tbxFirstName);
            Name = "frmEditPlayer";
            Text = "frmEditPlayer";
            Load += frmAddPlayer_Load;
            ((System.ComponentModel.ISupportInitialize)nudYearGroup).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbxFirstName;
        private Label lblTitle;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblPositions;
        private Label label3;
        private TextBox tbxLastName;
        private TextBox tbxPositions;
        private Button btnHome;
        private Button btnSave;
        private Label lblHouse;
        private Button btnCancel;
        private Label lblYearGroup;
        private NumericUpDown nudYearGroup;
        private Label lblPlayerId;
        private ComboBox cmbHouse;
        private Label lblTeam;
        private ComboBox cmbTeam;
    }
}