using System;

namespace Lab2
{
    public class Sheep : FarmAnimal
    {
        private double woolKg;

        public Sheep(string name, int age, double woolKg) : base(name, age)
        {
            if (woolKg < 0)
            {
                throw new ArgumentOutOfRangeException("Количество шерсти не может быть отрицательным.");
            }
            this.woolKg = woolKg;
        }

        public override string Unit
        {
            get { return "кг шерсти"; }
        }

        public override double ProduceDaily()
        {
            return woolKg;
        }

        public override string ToString()
        {
            return "Овца " + Name + " (возраст: " + Age + ") даёт " + ProduceDaily() + " " + Unit + " в день.";
        }
    }
}