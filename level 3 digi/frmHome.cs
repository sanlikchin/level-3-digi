using level_3_digi.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static level_3_digi.Models.Player;


namespace level_3_digi
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCreatePlayer_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmPlayerList form = new frmPlayerList();
            form.Show();
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            var repo = new PlayerRepositories();
            List<TeamPlayerCount> counts = repo.GetPlayerCountsByTeam();

            chtTeamPlayers.Series.Clear();
            chtTeamPlayers.Series.Add("Number Of Players");
            chtTeamPlayers.Series["Number Of Players"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chtTeamPlayers.Series["Number Of Players"].IsXValueIndexed = true;   // added

            foreach (var item in counts)
            {
                chtTeamPlayers.Series["Number Of Players"].Points.AddXY(item.Team, item.PlayerCount);
            }

            chtTeamPlayers.ChartAreas[0].AxisX.Interval = 1;
            chtTeamPlayers.ChartAreas[0].RecalculateAxesScale();
            chtTeamPlayers.Invalidate();

            chtTeamPlayers.Titles.Clear();
            chtTeamPlayers.Titles.Add("Number Of Players In Each Team");
        }

        private void chtTeamPlayers_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Points added: " + chtTeamPlayers.Series["Number Of Players"].Points.Count);
            //return in a list which could be the series

        }

        private void btnSummary_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSummary form = new frmSummary();
            form.Show();
        }
    }
}

