namespace Spelkaraktärer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var wizard = new Wizard();
            Warrior warrior = new Warrior();

            wizard.Name = "Alfons";
            wizard.Health = 100;

            warrior.Name = "Rubrik";
            warrior.Health = 150;

            wizard.CastSpell();
            warrior.Attack();

            wizard.Taunt();

            Console.ReadKey();
        }
    }
}
