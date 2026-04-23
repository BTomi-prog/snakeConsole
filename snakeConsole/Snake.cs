using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace snakeConsole
{
    public class Snake
    {
        public int id { get; set; }
        public string name { get; set; }
        public double avgLength { get; set; }
        public string funFact { get; set; }

        public override string ToString()
        {
            return $"id: {id},| name: {name},| avg length: {avgLength},| fun fact: {funFact}";
        }

        public Snake(string name, double avgLength, string funFact = null)
        {
            this.name = name;
            this.avgLength = avgLength;
            this.funFact = funFact;
        }
    }
}
