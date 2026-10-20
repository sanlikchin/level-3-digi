using level_3_digi.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static level_3_digi.Models.Player;

namespace level_3_digi.Repositories
{
    public class PlayerRepositories
    {
        private readonly string connectionString = "Data Source=.;Initial Catalog=sportbd;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

     
        public List<Player> GetPlayers()
        {

            var players = new List<Player>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT p.PlayerId, p.FirstName, p.LastName, p.Positions, p.YearGroup, h.House, t.Team, " +
                                 "ISNULL(s.MatchesPlayed, 0), ISNULL(s.Goals, 0), ISNULL(s.Assists, 0), " +
                                 "ISNULL(s.YellowCards, 0), ISNULL(s.RedCards, 0) " +
                                 "FROM tblPlayer p " +
                                 "LEFT JOIN tblHouse h ON p.HouseId = h.HouseId " +
                                 "LEFT JOIN tblTeam t ON p.TeamId = t.TeamId " +
                                 "LEFT JOIN tblPlayerStats s ON s.PlayerId = p.PlayerId " +
                                 "ORDER BY p.PlayerId;";
                    //    string sql = "SELECT p.PlayerId, p.FirstName, p.LastName, p.Positions, p.YearGroup, h.House, t.Team " +
                    //"FROM tblPlayer p " +
                    //"LEFT JOIN tblHouse h ON p.HouseId = h.HouseId " +
                    //"LEFT JOIN tblTeam t ON p.TeamId = t.TeamId " +
                    //"ORDER BY p.PlayerId;";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Player player = new Player();

                                player.PlayerId = reader.GetInt32(0);
                                player.FirstName = reader.GetString(1);
                                player.LastName = reader.GetString(2);
                                player.Positions = reader.GetString(3);
                                player.YearGroup = reader.GetInt32(4);

                               
                                player.House = reader.IsDBNull(5) ? null : reader.GetString(5);
                                player.Team = reader.IsDBNull(6) ? null : reader.GetString(6);

                                player.MatchesPlayed = reader.GetInt32(7);
                                player.Goals = reader.GetInt32(8);
                                player.Assists = reader.GetInt32(9);
                                player.YellowCards = reader.GetInt32(10);
                                player.RedCards = reader.GetInt32(11);
                                players.Add(player);


                            }
                        }

                    }


                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
            }

            return players;

        }

        public List<Player> GetPlayersWithStats()
        {
            var players = new List<Player>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT p.PlayerId, p.FirstName, p.LastName, p.Positions, p.YearGroup, h.House, t.Team, " +
                        "s.MatchesPlayed, s.Goals, s.Assists, s.YellowCards, s.RedCards " +
                        "FROM tblPlayer p " +
                        "INNER JOIN tblPlayerStats s ON s.PlayerId = p.PlayerId " +
                        "LEFT JOIN tblHouse h ON p.HouseId = h.HouseId " +
                        "LEFT JOIN tblTeam t ON p.TeamId = t.TeamId " +
                        "ORDER BY p.PlayerId;";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Player player = new Player();

                            player.PlayerId = reader.GetInt32(0);
                            player.FirstName = reader.GetString(1);
                            player.LastName = reader.GetString(2);
                            player.Positions = reader.GetString(3);
                            player.YearGroup = reader.GetInt32(4);
                            player.House = reader.IsDBNull(5) ? null : reader.GetString(5);
                            player.Team = reader.IsDBNull(6) ? null : reader.GetString(6);
                            player.MatchesPlayed = reader.GetInt32(7);
                            player.Goals = reader.GetInt32(8);
                            player.Assists = reader.GetInt32(9);
                            player.YellowCards = reader.GetInt32(10);
                            player.RedCards = reader.GetInt32(11);

                            players.Add(player);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return players;
        }
        public Player? GetPlayer(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT PlayerId, FirstName, LastName, Positions, YearGroup, HouseId, TeamId " +
                "FROM tblPlayer WHERE PlayerId = @id;";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Player player = new Player();
                                player.PlayerId = reader.GetInt32(0);
                                player.FirstName = reader.GetString(1);
                                player.LastName = reader.GetString(2);
                                player.Positions = reader.GetString(3);
                                player.YearGroup = reader.GetInt32(4);
                                player.HouseId = reader.GetInt32(5);
                                
                                player.TeamId = reader.GetInt32(6);

                             

                                return player;


                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
            }
            return null;

        }
        public void CreatePlayer(Player player)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO tblPlayer" +
                        "(FirstName, LastName, Positions, YearGroup, HouseId, TeamId) VALUES" +
                        "(@firstname, @lastname, @positions, @yeargroup, @house, @team);";

                    

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@firstname", player.FirstName);
                        command.Parameters.AddWithValue("@lastname", player.LastName);
                        command.Parameters.AddWithValue("@positions", player.Positions);
                        command.Parameters.AddWithValue("@yeargroup", player.YearGroup);
                        command.Parameters.AddWithValue("@house", player.HouseId);
                        command.Parameters.AddWithValue("@team", player.TeamId);

                        string debugQuery = command.CommandText;

                        foreach (SqlParameter p in command.Parameters)
                        {
                            // Handle null values safely
                            string valueStr = p.Value == DBNull.Value || p.Value == null ? "NULL" : p.Value.ToString();

                            // Wrap strings and dates in single quotes for valid SQL syntax
                            if (p.DbType == DbType.String || p.DbType == DbType.DateTime || p.DbType == DbType.AnsiString)
                            {
                                valueStr = $"'{valueStr.Replace("'", "''")}'"; // Escape existing quotes
                            }

                            debugQuery = debugQuery.Replace(p.ParameterName, valueStr);
                        }

                        MessageBox.Show(debugQuery);

                        command.ExecuteNonQuery();

                    }
                }
            }


            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
            }

        }

        public void UpdatePlayer(Player player)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "UPDATE players" +
                        "SET firstname=@firstname, lastname=@lastname," +
                        "positions=@positions, yeargroup=@yeargroup, house=@house, team=@team" +
                        "WHERE id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@firstname", player.FirstName);
                        command.Parameters.AddWithValue("@lastname", player.LastName);
                        command.Parameters.AddWithValue("@positions", player.Positions);
                        command.Parameters.AddWithValue("@yeargroup", player.YearGroup);
                        command.Parameters.AddWithValue("@house", player.HouseId);
                        command.Parameters.AddWithValue("@team", player.TeamId);
                        command.ExecuteNonQuery();

                    }

                }
            }


            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
            }
        }


        public void DeletePlayer(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM tblPlayer WHERE PlayerId = @id;";


                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {

                        command.Parameters.AddWithValue("@id", id);

                        command.ExecuteNonQuery();

                    }

                }
            }


            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
            }

        }

        public List<TeamPlayerCount> GetPlayerCountsByTeam()
        {
            var counts = new List<TeamPlayerCount>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT t.Team, COUNT(p.PlayerId) AS PlayerCount " +
                        "FROM tblTeam t " +
                        "LEFT JOIN tblPlayer p ON p.TeamId = t.TeamId " +
                        "GROUP BY t.Team " +
                        "ORDER BY t.Team;";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            counts.Add(new TeamPlayerCount
                            {
                                Team = reader.GetString(0),
                                PlayerCount = reader.GetInt32(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:" + ex.ToString());
            }

            return counts;
        }


    }
}

