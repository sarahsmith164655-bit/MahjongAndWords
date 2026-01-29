using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MahjongAndWords
{
    class Tile
    {
        public Color Color { get; set; }
        public Point Position { get; set; }
        public int Layer { get; set; }
        public bool IsActive { get; set; }
        public bool IsSelected { get; set; }
        public bool IsHinted { get; set; }
        public string Text { get; set; }
        public bool IsFirstPart { get; set; }
        public string FullWord { get; set; }

        public Tile(Color color, Point position, int layer, string text, bool isFirstPart, string fullWord)
        {
            Color = color;
            Position = position;
            Layer = layer;
            Text = text;
            IsFirstPart = isFirstPart;
            FullWord = fullWord;
            IsActive = false;
            IsSelected = false;
            IsHinted = false;
        }
    }
}
