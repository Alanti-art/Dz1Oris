using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotAndGame.Shared
{
    public class GameMessage
    {
        public string Type { get; set; } = string.Empty;

        public string? Name { get; set; }

        public string? PlayerId { get; set; }

        public float X { get; set; }

        public float Y { get; set; }

        public List<Player>? Players { get; set; }

        public List<GamePoint>? Points { get; set; }


        public string? Color { get; set; }
        public string? Error { get; set; }
    }

    

}
