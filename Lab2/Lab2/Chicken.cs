using System;

namespace Lab2
{
    public class Chicken : FarmAnimal
    {
        private int eggsPerDay;

        public Chicken(string name, int age, int eggsPerDay) : base(name, age)
        {
            if (eggsPerDay < 0)
            {
                throw new ArgumentOutOfRangeException("Количество яиц не может быть отрицательным.");
            }
            this.eggsPerDay = eggsPerDay;
        }

        public override string Unit
        {
            get { return "шт. яиц"; }
        }

        public override double ProduceDaily()
        {
            return eggsPerDay;
        }

        public override string ToString()
        {
            return "Курица " + Name + " (возраст: " + Age + ") несёт " + ProduceDaily() + " " + Unit + " в день.";
        }
    }
}