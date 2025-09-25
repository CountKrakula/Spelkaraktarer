using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spelkaraktärer
{
    internal class Warrior : Character
    {
        public void Attack()
        {
            Console.WriteLine($"{Name} the Warrior attacks with a ferocious hit.");
        }
    }
}
