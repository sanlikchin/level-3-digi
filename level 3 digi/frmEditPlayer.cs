using level_3_digi.Models;
using level_3_digi.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace level_3_digi
{
    public partial class frmEditPlayer : Form
    {
        
        public frmEditPlayer()
        {
            InitializeComponent();

            this.DialogResult = DialogResult.Cancel;

        }

        private int playerId = 0;

        public void Editplayer(Player player)
        {
            this.Text = "Edit Player";
            this.lblTitle.Text = "Edit Player";

            this.lblPlayerId.Text = "" + player.PlayerId;
            this.tbxFirstName.Text = player.FirstName;
            this.tbxLastName.Text = player.LastName;
            this.tbxPositions.Text = player.Positions;
            this.cmbHouse.SelectedIndex = player.HouseId -1;
            this.nudYearGroup.Value = player.YearGroup;
            this.cmbTeam.SelectedIndex = player.TeamId -1;

            this.playerId = player.PlayerId;
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblpositions_Click(object sender, EventArgs e)
        {

        }

        private void lbllastname_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHome form = new frmHome();
            form.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {




            this.DialogResult = DialogResult.Cancel;
        }

        private void frmAddPlayer_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Player player = new Player();
            player.PlayerId = this.playerId;
            player.FirstName = this.tbxFirstName.Text;
            player.LastName = this.tbxLastName.Text;
            player.Positions = this.tbxPositions.Text;
            player.YearGroup = (int)this.nudYearGroup.Value;
            player.HouseId = this.cmbHouse.SelectedIndex + 1;
            player.TeamId = this.cmbTeam.SelectedIndex + 1;


            var repo = new PlayerRepositories();

            if (player.PlayerId == 0)
            {
                repo.CreatePlayer(player);
            }
            else
            {
                repo.CreatePlayer(player);
            }


            this.DialogResult = DialogResult.OK;

          

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblHouse_Click(object sender, EventArgs e)
        {

        }

        private void tbxLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPlayerId_Click(object sender, EventArgs e)
        {

        }

        private void cmbHouse_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbTeam_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nudYearGroup_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
