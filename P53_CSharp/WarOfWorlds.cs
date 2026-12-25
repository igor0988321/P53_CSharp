using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    /// <summary>
    /// Interface for special warrior skills.
    /// </summary>

    public interface ISkill
    {
        /// <summary>
        /// Executes the skill action on the specified target.
        /// </summary>
        /// <param name="target">The warrior targeted by the skill.</param>
        /// 
        void Execute(Warrior target);
    }

    /// <summary>
    /// FireBall skill that deals bonus damage to a target.
    /// </summary>
    public class FireBall : ISkill
    {
        int bDamage;

        /// <summary>
        /// Initializes a new instance of the FireBall skill.
        /// </summary>
        /// <param name="bonusDamage">The bonus damage dealt by the skill.</param>
        public FireBall(int bDamage = 15)
        {
            this.bDamage = bDamage;
        }

        /// <summary>
        /// Deals bonus damage to the target and prints a battle message.
        /// </summary>
        /// <param name="target">The warrior targeted by the FireBall.</param>
        public void Execute(Warrior target)
        {
            target.HP -= bDamage;
            Console.WriteLine( $" [Skill] FireBall hits {target.Name} for {bDamage} bonus damage");
        }
    }

    /// <summary>
    /// Abstract base class for all warriors.
    /// </summary>

    public abstract class Warrior
    {
        int hp;

        /// <summary>
        /// Gets the name or type of the warrior.
        /// </summary>

        public abstract string Name { get; }


        /// <summary>
        /// Gets or sets the current health points of the warrior (cannot be less than 0).
        /// </summary>
        public int HP
        {
            get { return hp; }
            set
            {
                if (value < 0)
                {
                    hp = 0;
                }
                else
                {
                    hp = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the base damage of the warrior.
        /// </summary>
        public int Damage { get; set; }

        /// <summary>
        /// Gets the optional special skill of the warrior.
        /// </summary>
        protected ISkill? Skill { get; }

        /// <summary>
        /// Initializes the base parameters of a warrior.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        /// <param name="skill">Optional special skill.</param>

        protected Warrior(int hp, int damage, ISkill? skill = null)
        {
            HP = hp;
            Damage = damage;
            Skill = skill;
        }

        /// <summary>
        /// Attacks the specified opponent and has a 50% chance to trigger a skill.
        /// </summary>
        /// <param name="target">The opponent warrior to attack.</param>
        /// 
        public virtual void Attack(Warrior target)
        {
            Console.WriteLine($"{Name} attack {target.Name} (-{Damage} HP)");
            target.HP -= Damage;

            if(Skill != null && target.HP > 0 && Random.Shared.Next(2) == 0)
            {
                Skill.Execute(target);
            }
        }

        /// <summary>
        /// Returns a formatted string representation of the warrior.
        /// </summary>
        /// <returns>A string containing the warrior's name, HP, and damage.</returns>
        public override string ToString()
        {
            return $"{Name.PadRight(12, '.')} HP: {HP,3}, Damage: {Damage,2}";
        }

    }

    /// <summary>
    /// Base class for warriors of the Light faction.
    /// </summary>
    public abstract class Light : Warrior
    {
        /// <summary>
        /// Initializes a Light faction warrior.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        /// <param name="skill">Optional special skill.</param>
        protected Light(int hp, int damage, ISkill? skill = null) : base(hp, damage, skill) { }
    }


    /// <summary>
    /// Archer unit of the Light faction.
    /// </summary>
    public class Archer : Light
    {
        /// <summary>
        /// Gets the unit name.
        /// </summary>
        public override string Name { get { return "Archer"; } }

        /// <summary>
        /// Initializes a new Archer.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        /// <param name="skill">Optional special skill.</param>

        public Archer(int hp, int damage, ISkill? skill = null) : base(hp, damage, skill) { }
    
    }

    /// <summary>
    /// Rider unit of the Light faction.
    /// </summary>
    public class Rider : Light
    {

        /// <summary>
        /// Gets the unit name.
        /// </summary>
        public override string Name {get { return "Rider"; } }


        /// <summary>
        /// Initializes a new Rider.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        /// <param name="skill">Optional special skill.</param>

        public Rider(int hp, int damage, ISkill? skill = null) : base(hp, damage, skill) { }
    }

    /// <summary>
    /// Swordsman unit of the Light faction.
    /// </summary>
    public class Swordsman : Light
    {
        /// <summary>
        /// Gets the unit name.
        /// </summary>
        public override string Name { get { return "Swordsman"; } }


        /// <summary>
        /// Initializes a new Swordsman.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        /// <param name="skill">Optional special skill.</param>
        public Swordsman(int hp, int damage, ISkill? skill = null) : base(hp, damage, skill) { }
    }


    /// <summary>
    /// Base class for warriors of the Dark faction.
    /// </summary>
    public abstract class Dark : Warrior
    {
        /// <summary>
        /// Initializes a Dark faction warrior.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        /// <param name="skill">Optional special skill.</param>
        protected Dark(int hp, int damage, ISkill? skill = null) : base(hp, damage, skill)
        {
        }
    }

    /// <summary>
    /// Ork unit of the Dark faction.
    /// </summary>
    public class Ork : Dark
    {
        /// <summary>
        /// Gets the unit name.
        /// </summary>
        public override string Name { get { return "Ork"; } }

        /// <summary>
        /// Initializes a new Ork.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        public Ork(int hp, int damage) : base(hp, damage) { }
    }

    /// <summary>
    /// Zombie unit of the Dark faction.
    /// </summary>
    public class Zombie : Dark
    {
        /// <summary>
        /// Gets the unit name.
        /// </summary>
        public override string Name { get { return "Zombie"; } }

        /// <summary>
        /// Initializes a new Zombie.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>

        public Zombie(int hp, int damage) : base(hp, damage) { }
    }


    /// <summary>
    /// Skeleton unit of the Dark faction.
    /// </summary>
    /// 
    public class Skeleton : Dark
    {
        /// <summary>
        /// Gets the unit name.
        /// </summary>
        public override string Name { get { return "Skeleton"; } }

        /// <summary>
        /// Initializes a new Skeleton.
        /// </summary>
        /// <param name="hp">Initial health points.</param>
        /// <param name="damage">Base attack damage.</param>
        public Skeleton(int hp, int damage) : base(hp, damage) { }
    }


    /// <summary>
    /// Main class that manages armies and battles between factions.
    /// </summary>
    public class WarOfWorlds
    {

        List<Light> lights = new List<Light>();
        List<Dark> darks = new List<Dark>();

        /// <summary>
        /// Creates two armies of the specified size with random warriors.
        /// </summary>
        /// <param name="size">The number of warriors in each army.</param>

        public WarOfWorlds(int size) 
        {
            Random rnd = Random.Shared;

            for(int i = 0; i < size; i++)
            {
                int lChoice = rnd.Next(3);
                Light light;
                if(lChoice == 0)
                {
                    light = new Archer(rnd.Next(50, 70), rnd.Next(10, 20), new FireBall());
                }
                else if (lChoice == 1)
                {
                    light = new Rider(rnd.Next(50, 80), rnd.Next(10, 20));
                }
                else
                {
                    light = new Swordsman(rnd.Next(50, 70), rnd.Next(10, 20));
                }
                lights.Add(light);

                int dChoice = rnd.Next(3);
                Dark dark;
                if (dChoice == 0)
                {
                    dark = new Ork(rnd.Next(50, 70), rnd.Next(10, 20));
                }
                else if (dChoice == 1)
                {
                    dark = new Zombie(rnd.Next(50, 80), rnd.Next(10, 20));
                }
                else
                {
                    dark = new Skeleton(rnd.Next(50, 70), rnd.Next(10, 20));
                }
                darks.Add(dark);
            }
        }

        /// <summary>
        /// Prints the current roster of both armies in two columns.
        /// </summary>

        public void PrintArmies()
        {
            Console.WriteLine($"{"---- LIGHT ----",-36} | ----- DARKS -----");
            Console.WriteLine(new string('-', 72));

            int Maxrows = Math.Max(lights.Count, darks.Count);
            for (int i = 0; i < Maxrows; i++)
            {
                string left = "";
                if(i < lights.Count)
                {
                    left = lights[i].ToString();
                }

                string right = "";
                if(i < darks.Count)
                {
                    right = darks[i].ToString();
                }

                Console.WriteLine($"{left, -36} | {right}");
            }
        }

        /// <summary>
        /// Starts the main game loop until one of the armies is completely defeated.
        /// </summary>

        public void StartGame()
        {
            Random rnd = Random.Shared;

            while(lights.Count > 0 && darks.Count > 0)
            {
                Console.Clear();
                PrintArmies();

                int l = rnd.Next(lights.Count);
                int d = rnd.Next(darks.Count);

                Light lightWar = lights[l];
                Dark darkWar = darks[d];

                Console.WriteLine("\n================ DUEL ================");
                Console.WriteLine($"LIGHT: {lightWar}");
                Console.WriteLine($"DARK:  {darkWar}");
                Console.WriteLine("--------------------------------------");

                Warrior lose = Fight(lightWar, darkWar);

                if(lose == lightWar)
                {
                    Console.WriteLine($"\n>>> {lightWar.Name} (LIGHT) has fallen!");
                    lights.RemoveAt(l);
                }
                else
                {
                    Console.WriteLine($"\n>>> {darkWar.Name} (Dark) has fallen!");
                    darks.RemoveAt(d);
                }

                Console.WriteLine("\nPress any key for the next battle...");
                Console.ReadKey(true);
            }

            Console.Clear();

            if( lights.Count > 0 )
            {
                Console.WriteLine("Vicory for light");
            }
            else
            {
                Console.WriteLine("Victory for Dark");
            }

        }

        /// <summary>
        /// Conducts a duel between two warriors until one of them falls.
        /// </summary>
        /// <param name="w1">The first warrior.</param>
        /// <param name="w2">The second warrior.</param>
        /// <returns>The defeated warrior.</returns>

        private static Warrior Fight(Warrior w1, Warrior w2)
        {
            Warrior f;
            Warrior s;

            if(Random.Shared.Next(2) == 0)
            {
                f = w1;
                s = w2;
            }
            else
            {
                f = w2;
                s = w1;
            }

            while( w1.HP > 0 && w2.HP > 0 )
            {
                f.Attack(s);
                if(s.HP <= 0)
                {
                    break;
                }
                s.Attack(f);
            }

            if (w1.HP <= 0)
            {
                return w1;
            }
            else
            {
                return w2;
            }
        }
    }

}
