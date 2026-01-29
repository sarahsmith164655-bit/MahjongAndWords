using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MahjongAndWords
{
    class TilePosition
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Layer { get; set; }

        public TilePosition(int x, int y, int layer)
        {
            X = x;
            Y = y;
            Layer = layer;
        }
    }
}
