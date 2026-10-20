namespace level_3_digi
{
    partial class frmSummary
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
            dtvSummary = new DataGridView();
            lblSummary = new Label();
            btnHome = new Button();
            ((System.ComponentModel.ISupportInitialize)dtvSummary).BeginInit();
            SuspendLayout();
            // 
            // dtvSummary
            // 
            dtvSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtvSummary.Location = new Point(12, 114);
            dtvSummary.Name = "dtvSummary";
            dtvSummary.RowHeadersWidth = 51;
            dtvSummary.Size = new Size(1041, 361);
            dtvSummary.TabIndex = 0;
            dtvSummary.CellContentClick += dtvSummary_CellContentClick;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSummary.Location = new Point(478, 9);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(103, 26);
            lblSummary.TabIndex = 1;
            lblSummary.Text = "Summary";
            // 
            // btnHome
            // 
            btnHome.Location = new Point(907, 59);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(146, 49);
            btnHome.TabIndex = 2;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click_1;
            // 
            // frmSummary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1065, 487);
            Controls.Add(btnHome);
            Controls.Add(lblSummary);
            Controls.Add(dtvSummary);
            Name = "frmSummary";
            Text = "frmSummary";
            ((System.ComponentModel.ISupportInitialize)dtvSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dtvSummary;
        private Label lblSummary;
        private Button btnHome;
    }
}