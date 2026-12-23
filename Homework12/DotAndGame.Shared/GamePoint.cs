using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotAndGame.Shared
{
    public class GamePoint
    {
        public float X { get; set; }

        public float Y { get; set; }

        public string PlayerId { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;
    }
}
