using System;
using System.Xml.Linq;

namespace Lab2
{
    public class Cow : FarmAnimal
    {
        private double milkLiters;

        public Cow(string name, int age, double milkLiters) : base(name, age)
        {
            if (milkLiters < 0)
            {
                throw new ArgumentOutOfRangeException("Удой не может быть отрицательным.");
            }
            this.milkLiters = milkLiters;
        }

        public override string Unit
        {
            get { return "л молока"; }
        }

        public override double ProduceDaily()
        {
            return milkLiters;
        }

        public override string ToString()
        {
            return "Корова " + Name + " (возраст: " + Age + ") даёт " + ProduceDaily() + " " + Unit + " в день.";
        }
    }
}