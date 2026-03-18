using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyFlyweightBridgeDecorator
{
    public class CharacterFactory
    {
        private Dictionary<string, Character> _characters = new();
        public Character GetCharacter(char symbol, string font, int fontSize)
        {
            //формируем строковый ключ для поиска по словарю
            string key = $"{symbol}_{font}_{fontSize}";
            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(symbol,font,fontSize);
                Console.WriteLine($"Creating new character: {key}");
            }
            return _characters[key];
        }
        public int GetCount() => _characters.Count;
    }
}
