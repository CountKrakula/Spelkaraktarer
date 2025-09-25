using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spelkaraktärer
{
    internal class Wizard : Character   
    {
        public void CastSpell()
        {
            Console.WriteLine($"{Name} the Wizard, rolls up their sleeve of wizard and casts a spell!");
        }
    }
}
