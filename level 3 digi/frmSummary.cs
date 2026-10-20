using level_3_digi.Models;
using level_3_digi.Repositories;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace level_3_digi
{
    public partial class frmSummary : Form
    {
        public frmSummary()
        {
            InitializeComponent();
            dtvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtvSummary.AllowUserToAddRows = false;
            dtvSummary.ReadOnly = true;
            readSummary();
        }


        private void readSummary()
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

            var players = new PlayerRepositories().GetPlayersWithStats();

            foreach (var player in players)
            {
                var row = dataTable.NewRow();

                row["PlayerID"] = player.PlayerId;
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

            this.dtvSummary.DataSource = dataTable;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            var home = Application.OpenForms.OfType<frmHome>().FirstOrDefault();
            if (home != null) home.Show(); else new frmHome().Show();
        }

        private void dtvSummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHome_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            frmHome form = new frmHome();
            form.Show();
        }
    }
}