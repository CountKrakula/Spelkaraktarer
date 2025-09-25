using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spelkaraktärer
{
    internal class Character
    {
        public string Name { get; set; }
        public int Health { get; set; }

        public void Introduce()
        {
            Console.WriteLine($"{Name} has health {Health}");
        }

        public void Taunt()
        {
            Console.WriteLine($"{Name}, grinning, taunts their foe!");
        }


    }
}
