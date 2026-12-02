
using System;

namespace PocketPaws
{
    public abstract class Pet
    {
        public string Name { get; private set; }

        public abstract string Species { get; }
        public abstract string Emoji { get; }

        public int Fullness { get; private set; } = 70;
        public int Happiness { get; private set; } = 70;
        public int Energy { get; private set; } = 80;
        public int Hygiene { get; private set; } = 80;
        public int XP { get; private set; } = 0;

        public int Level => 1 + XP / 100;

        protected Pet(string name)
        {
            Name = name;
        }

        public void Rename(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name.Trim();
        }

        public virtual string Feed()
        {
            Fullness = Math.Min(100, Fullness + 20);
            Happiness = Math.Min(100, Happiness + 5);
            XP += 10;

            return $"{Name} loved the food!";
        }

        public virtual string Play()
        {
            if (Energy < 15)
                return $"{Name} is too tired to play.";

            if (Fullness < 10)
                return $"{Name} needs some food first.";

            Happiness = Math.Min(100, Happiness + 20);
            Energy = Math.Max(0, Energy - 15);
            Fullness = Math.Max(0, Fullness - 10);
            Hygiene = Math.Max(0, Hygiene - 5);

            XP += 15;

            return $"{Name} had so much fun!";
        }

        public virtual string Sleep()
        {
            Energy = Math.Min(100, Energy + 30);
            XP += 5;

            return $"{Name} feels well rested!";
        }

        public virtual string Bathe()
        {
            Hygiene = Math.Min(100, Hygiene + 30);
            Happiness = Math.Min(100, Happiness + 5);
            XP += 5;

            return $"{Name} is fresh and clean!";
        }

        public void RestoreStats(
            int fullness,
            int happiness,
            int energy,
            int hygiene,
            int xp)
        {
            Fullness = Math.Clamp(fullness, 0, 100);
            Happiness = Math.Clamp(happiness, 0, 100);
            Energy = Math.Clamp(energy, 0, 100);
            Hygiene = Math.Clamp(hygiene, 0, 100);
            XP = Math.Max(0, xp);
        }

        public string GetMood()
        {
            if (Fullness < 30)
                return "Hungry";

            if (Energy < 30)
                return "Sleepy";

            if (Hygiene < 30)
                return "Needs a bath";

            if (Happiness < 30)
                return "Sad";

            return "Happy";
        }
    }

    public class Cat : Pet
    {
        public override string Species => "Cat";
        public override string Emoji => "🐱";

        public Cat(string name) : base(name)
        {
        }

        public override string Play()
        {
            if (Energy < 15 || Fullness < 10)
                return base.Play();

            base.Play();

            return $"{Name} chased a little toy mouse!";
        }
    }

    public class Dog : Pet
    {
        public override string Species => "Dog";
        public override string Emoji => "🐶";

        public Dog(string name) : base(name)
        {
        }

        public override string Play()
        {
            if (Energy < 15 || Fullness < 10)
                return base.Play();

            base.Play();

            return $"{Name} happily played fetch!";
        }
    }

    public class Bunny : Pet
    {
        public override string Species => "Bunny";
        public override string Emoji => "🐰";

        public Bunny(string name) : base(name)
        {
        }

        public override string Play()
        {
            if (Energy < 15 || Fullness < 10)
                return base.Play();

            base.Play();

            return $"{Name} hopped around happily!";
        }
    }
}
