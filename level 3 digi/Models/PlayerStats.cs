using System;
using System.Collections.Generic;
using System.Text;

namespace level_3_digi.Models
{
    public class PlayerStats
    {
        public int PlayerId { get; set; }
        public int MatchesPlayed { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }
        public int YellowCards { get; set; }
        public int RedCards { get; set; }
    }
}
