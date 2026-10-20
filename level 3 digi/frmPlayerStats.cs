using level_3_digi.Models;
using level_3_digi.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace level_3_digi
{
    public partial class frmPlayerStats : Form
    {
        private int playerId;

        public frmPlayerStats()
        {
            InitializeComponent();
            this.DialogResult = DialogResult.Cancel;
        }


        public void LoadStats(Player player)
        {
            playerId = player.PlayerId;
            this.Text = "Stats - " + player.FirstName + " " + player.LastName;
            lblPlayerName.Text = player.FirstName + " " + player.LastName;

            var stats = new StatsRepositories().GetStats(playerId);
            nudMatchesPlayed.Value = stats.MatchesPlayed;
            nudGoals.Value = stats.Goals;
            nudAssists.Value = stats.Assists;
            nudYellowCards.Value = stats.YellowCards;
            nudRedCards.Value = stats.RedCards;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var stats = new PlayerStats
            {
                PlayerId = playerId,
                MatchesPlayed = (int)nudMatchesPlayed.Value,
                Goals = (int)nudGoals.Value,
                Assists = (int)nudAssists.Value,
                YellowCards = (int)nudYellowCards.Value,
                RedCards = (int)nudRedCards.Value
            };

            new StatsRepositories().SaveStats(stats);
            this.DialogResult = DialogResult.OK;   // saves, then closes the dialog
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }


        private void lblYellowCard_Click(object sender, EventArgs e)
        {

        }

        private void lblRedCard_Click(object sender, EventArgs e)
        {

        }

        private void lblPlayerName_Click(object sender, EventArgs e)
        {

        }

        private void frmPlayerStats_Load(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHome form = new frmHome();
            form.Show();
        }
    }
}
