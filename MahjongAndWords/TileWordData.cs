using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MahjongAndWords
{
    class TileWordData
    {
        public string FullWord { get; set; }
        public string Text { get; set; }
        public bool IsFirstPart { get; set; }

        public TileWordData(string fullWord, string text, bool isFirstPart)
        {
            FullWord = fullWord;
            Text = text;
            IsFirstPart = isFirstPart;
        }
    }
}
