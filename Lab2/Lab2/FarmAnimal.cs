using System;

namespace Lab2
{
    public abstract class FarmAnimal
    {
        private string name;
        private int age;

        public string Name
        {
            get { return name; }
        }

        public int Age
        {
            get { return age; }
        }

        protected FarmAnimal(string name, int age)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя не может быть пустым.");
            }
            if (age < 0)
            {
                throw new ArgumentOutOfRangeException("Возраст не может быть отрицательным.");
            }
            this.name = name;
            this.age = age;
        }

        public abstract double ProduceDaily();

        public abstract string Unit { get; }

        public virtual string GetInfo()
        {
            return GetType().Name + " по имени " + Name + ", возраст: " + Age + " лет. Даёт: " + ProduceDaily() + " " + Unit;
        }

        public override string ToString()
        {
            return GetInfo();
        }
    }
}