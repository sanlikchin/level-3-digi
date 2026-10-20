using level_3_digi.Models;
using level_3_digi.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace level_3_digi.Repositories
{
    public class StatsRepositories
    {
        private readonly string connectionString = "Data Source=.;Initial Catalog=sportbd;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public PlayerStats GetStats(int playerId)
        {
            var stats = new PlayerStats { PlayerId = playerId };

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT MatchesPlayed, Goals, Assists, YellowCards, RedCards " +
                                 "FROM tblPlayerStats WHERE PlayerId = @id;";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", playerId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                stats.MatchesPlayed = reader.GetInt32(0);
                                stats.Goals = reader.GetInt32(1);
                                stats.Assists = reader.GetInt32(2);
                                stats.YellowCards = reader.GetInt32(3);
                                stats.RedCards = reader.GetInt32(4);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return stats;   // all zeros if the player has no row yet
        }

        public void SaveStats(PlayerStats stats)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql =
                        "UPDATE tblPlayerStats SET MatchesPlayed=@played, Goals=@goals, Assists=@assists, " +
                        "YellowCards=@yellow, RedCards=@red WHERE PlayerId=@id; " +
                        "IF @@ROWCOUNT = 0 " +
                        "INSERT INTO tblPlayerStats (PlayerId, MatchesPlayed, Goals, Assists, YellowCards, RedCards) " +
                        "VALUES (@id, @played, @goals, @assists, @yellow, @red);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", stats.PlayerId);
                        command.Parameters.AddWithValue("@played", stats.MatchesPlayed);
                        command.Parameters.AddWithValue("@goals", stats.Goals);
                        command.Parameters.AddWithValue("@assists", stats.Assists);
                        command.Parameters.AddWithValue("@yellow", stats.YellowCards);
                        command.Parameters.AddWithValue("@red", stats.RedCards);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}


