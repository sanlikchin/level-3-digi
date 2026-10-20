using System;
using System.Collections.Generic;
using System.Text;


namespace level_3_digi.Models
{
    public class Player
    {
        public List<string> Houses = new List<string>() { "Colin", "Forest", "Redwood", "Reignier" };
        public List<string> Teams = new List<string>() { "Junior Social", "Junior Competitive", "Senior Social", "Senior Competitive" };
        public int PlayerId;
        public string FirstName = "";
        public string LastName = "";
        public string Positions = "";
        public int YearGroup;
        public int HouseId;
        public string House;
        public int TeamId;
        public string Team;

        public int MatchesPlayed { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }
        public int YellowCards { get; set; }
        public int RedCards { get; set; }
        public class TeamPlayerCount
        {
            public string Team { get; set; } = "";
            public int PlayerCount { get; set; }
        }
    }
}
