namespace level_3_digi
{
    partial class frmPlayerList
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
            dtvPlayerList = new DataGridView();
            lblPlayerList = new Label();
            btnAddPlayer = new Button();
            btnEditPlayer = new Button();
            btnDelete = new Button();
            btnHome = new Button();
            btnStats = new Button();
            ((System.ComponentModel.ISupportInitialize)dtvPlayerList).BeginInit();
            SuspendLayout();
            // 
            // dtvPlayerList
            // 
            dtvPlayerList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtvPlayerList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtvPlayerList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtvPlayerList.Location = new Point(12, 141);
            dtvPlayerList.MultiSelect = false;
            dtvPlayerList.Name = "dtvPlayerList";
            dtvPlayerList.RowHeadersVisible = false;
            dtvPlayerList.RowHeadersWidth = 51;
            dtvPlayerList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtvPlayerList.Size = new Size(1003, 365);
            dtvPlayerList.TabIndex = 0;
            dtvPlayerList.CellContentClick += dtvPlayerList_CellContentClick;
            // 
            // lblPlayerList
            // 
            lblPlayerList.AutoSize = true;
            lblPlayerList.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlayerList.Location = new Point(329, 9);
            lblPlayerList.Name = "lblPlayerList";
            lblPlayerList.Size = new Size(135, 33);
            lblPlayerList.TabIndex = 1;
            lblPlayerList.Text = "Player List";
            // 
            // btnAddPlayer
            // 
            btnAddPlayer.Location = new Point(12, 77);
            btnAddPlayer.Name = "btnAddPlayer";
            btnAddPlayer.Size = new Size(128, 44);
            btnAddPlayer.TabIndex = 2;
            btnAddPlayer.Text = "Add Player";
            btnAddPlayer.UseVisualStyleBackColor = true;
            btnAddPlayer.Click += btnAddPlayer_Click;
            // 
            // btnEditPlayer
            // 
            btnEditPlayer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEditPlayer.Location = new Point(559, 77);
            btnEditPlayer.Name = "btnEditPlayer";
            btnEditPlayer.Size = new Size(187, 44);
            btnEditPlayer.TabIndex = 3;
            btnEditPlayer.Text = "Edit Player Information";
            btnEditPlayer.UseVisualStyleBackColor = true;
            btnEditPlayer.Click += btnEditPlayer_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(752, 77);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(128, 44);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnHome
            // 
            btnHome.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHome.Location = new Point(885, 77);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(131, 44);
            btnHome.TabIndex = 5;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // btnStats
            // 
            btnStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStats.Location = new Point(410, 77);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(143, 44);
            btnStats.TabIndex = 6;
            btnStats.Text = "Stats";
            btnStats.UseVisualStyleBackColor = true;
            btnStats.Click += btnStats_Click;
            // 
            // frmPlayerList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1026, 518);
            Controls.Add(btnStats);
            Controls.Add(btnHome);
            Controls.Add(btnDelete);
            Controls.Add(btnEditPlayer);
            Controls.Add(btnAddPlayer);
            Controls.Add(lblPlayerList);
            Controls.Add(dtvPlayerList);
            Name = "frmPlayerList";
            Text = "frmPlayerList";
            Load += frmPlayerList_Load;
            ((System.ComponentModel.ISupportInitialize)dtvPlayerList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dtvPlayerList;
        private Label lblPlayerList;
        private Button btnAddPlayer;
        private Button btnEditPlayer;
        private Button btnDelete;
        private Button btnHome;
        private Button btnStats;
    }
}