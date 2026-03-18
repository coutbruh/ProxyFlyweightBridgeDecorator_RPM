using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ProxyFlyweightBridgeDecorator
{
   public class Character
    {
        private char _symbol;
        private string _font;
        private int _fontSize;

        public Character(char symbol, string font, int fontSize)
        {
            _symbol = symbol;
            _font = font;
            _fontSize = fontSize;
        }
        public void Display(int positionX, int positionY)
        {
            Console.WriteLine($"Символ '{_symbol}' (шрифт: {_font}, размер: {_fontSize}) " +
                             $"в позиции ({positionX}, {positionY})");
        }
    }
}
