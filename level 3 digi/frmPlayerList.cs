using level_3_digi.Models;
using level_3_digi.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace level_3_digi
{
    public partial class frmPlayerList : Form
    {


        public frmPlayerList()
        {
            InitializeComponent();
            readPlayers();
        }

        private void readPlayers()
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("PlayerID");
            dataTable.Columns.Add("FirstName");
            dataTable.Columns.Add("LastName");
            dataTable.Columns.Add("Positions");
            dataTable.Columns.Add("YearGroup");
            dataTable.Columns.Add("House");
            dataTable.Columns.Add("Team");

            dataTable.Columns.Add("Played");
            dataTable.Columns.Add("Goals");
            dataTable.Columns.Add("Assists");
            dataTable.Columns.Add("Yellow");
            dataTable.Columns.Add("Red");

            //string connectionString = "Data Source=.;Initial Catalog=sportbd;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

            //string sql = "SELECT p.FirstName, p.LastName, p.Positions, p.YearGroup, h.House, t.Team " +
            //    "FROM tblPlayer p " +
            //    "LEFT JOIN tblHouse h ON p.HouseId = h.HouseId " +
            //    "LEFT JOIN tblTeam t ON p.TeamId = t.TeamId " +
            //    "ORDER BY h.House, p.LastName, p.FirstName;";

            //try 
            //{ 
            //    using (SqlConnection conn = new SqlConnection(connectionString)) 
            //    using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn)) 
            //    { 
            //        DataTable dt = new DataTable(); adapter.Fill(dt); 
            //        dtvPlayerList.DataSource = dt; 
            //    } 
            //} 
            //catch (Exception ex) 
            //{ 
            //    MessageBox.Show("Error loading player list: " + ex.Message); 
            //}




            var repo = new PlayerRepositories();
            var players = repo.GetPlayers();

            foreach (var player in players)
            {
                var row = dataTable.NewRow();

                row["PlayerId"] = player.PlayerId;
                row["FirstName"] = player.FirstName;
                row["LastName"] = player.LastName;
                row["Positions"] = player.Positions;
                row["YearGroup"] = player.YearGroup;
                row["House"] = player.House;
                row["Team"] = player.Team;

                row["Played"] = player.MatchesPlayed;
                row["Goals"] = player.Goals;
                row["Assists"] = player.Assists;
                row["Yellow"] = player.YellowCards;
                row["Red"] = player.RedCards;

                dataTable.Rows.Add(row);
            }

            this.dtvPlayerList.DataSource = dataTable;
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            var val = this.dtvPlayerList.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int playerId = int.Parse(val);

            //confirm dialog
            DialogResult DialogResult = MessageBox.Show("Are you sure you want to delete this player?", "Delete Player", MessageBoxButtons.YesNo);

            if (DialogResult == DialogResult.No)
            {
                return;
            }

            var repo = new PlayerRepositories();
            repo.DeletePlayer(playerId);

            // update the list of players
            readPlayers();
        }



        private void dtvPlayerList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddPlayer_Click(object sender, EventArgs e)
        {
            frmEditPlayer form = new frmEditPlayer();
            if (form.ShowDialog() == DialogResult.OK)
            {
                //update list of players
                readPlayers();
            }

        }

        private void frmPlayerList_Load(object sender, EventArgs e)
        {

        }

        private void btnEditPlayer_Click(object sender, EventArgs e)
        {
            var val = this.dtvPlayerList.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int playerId = int.Parse(val);


            var repo = new PlayerRepositories();
            var player = repo.GetPlayer(playerId);

            if (player == null) return;

            frmEditPlayer form = new frmEditPlayer();
            form.Editplayer(player);
            if (form.ShowDialog() == DialogResult.OK)
            {
                //update list of players
                readPlayers();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmHome form = new frmHome();
            form.Show();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            if (dtvPlayerList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a player first.");
                return;
            }

            var val = dtvPlayerList.SelectedRows[0].Cells["PlayerID"].Value?.ToString();
            if (string.IsNullOrEmpty(val)) return;

            var player = new PlayerRepositories().GetPlayer(int.Parse(val));
            if (player == null) return;

            frmPlayerStats form = new frmPlayerStats();
            form.LoadStats(player);
            if (form.ShowDialog() == DialogResult.OK)
            {
                this.Hide();

                var home = Application.OpenForms.OfType<frmHome>().FirstOrDefault();
                if (home != null) home.Show(); else new frmHome().Show();
            }
        }
    }

}
