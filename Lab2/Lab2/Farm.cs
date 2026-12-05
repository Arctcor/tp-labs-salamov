using System;
using System.Collections.Generic;

namespace Lab2
{
    public class Farm
    {
        private string farmName;
        private List<FarmAnimal> animals;

        public string FarmName
        {
            get { return farmName; }
        }

        public List<FarmAnimal> Animals
        {
            get { return animals; }
        }

        public Farm(string farmName)
        {
            if (string.IsNullOrWhiteSpace(farmName))
            {
                throw new ArgumentException("Название фермы не может быть пустым.");
            }
            this.farmName = farmName;
            this.animals = new List<FarmAnimal>();
        }

        public void AddAnimal(FarmAnimal animal)
        {
            if (animal == null)
            {
                throw new ArgumentNullException("animal");
            }
            animals.Add(animal);
        }

        public void PrintProductionReport()
        {
            double totalMilk = 0;
            double totalEggs = 0;
            double totalWool = 0;

            Console.WriteLine(" Отчет по продукции ");
            foreach (FarmAnimal animal in animals)
            {
                if (animal is Cow)
                {
                    totalMilk = totalMilk + animal.ProduceDaily();
                }
                else if (animal is Chicken)
                {
                    totalEggs = totalEggs + animal.ProduceDaily();
                }
                else if (animal is Sheep)
                {
                    totalWool = totalWool + animal.ProduceDaily();
                }
            }

            Console.WriteLine("Всего молока: " + totalMilk + " л");
            Console.WriteLine("Всего яиц: " + totalEggs + " шт");
            Console.WriteLine("Всего шерсти: " + totalWool + " кг");
        }
    }
}