using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Farm myFarm = new Farm("123");

            Cow cow1 = new Cow("Буренка", 4, 15.5);
            Cow cow2 = new Cow("Зорька", 3, 12.0);
            Chicken chicken1 = new Chicken("Ряба", 1, 3);
            Chicken chicken2 = new Chicken("Пеструшка", 2, 2);
            Sheep sheep1 = new Sheep("Кудряшка", 5, 1.5);
            Sheep sheep2 = new Sheep("Облачко", 2, 0.8);

            myFarm.AddAnimal(cow1);
            myFarm.AddAnimal(cow2);
            myFarm.AddAnimal(chicken1);
            myFarm.AddAnimal(chicken2);
            myFarm.AddAnimal(sheep1);
            myFarm.AddAnimal(sheep2);

            Console.WriteLine(" Животные на ферме " + myFarm.FarmName + ": ");

            List<FarmAnimal> list = myFarm.Animals;
            foreach (FarmAnimal animal in list)
            {
                Console.WriteLine(animal.ToString());
            }

            Console.WriteLine();

            myFarm.PrintProductionReport();

            Console.WriteLine();

            try
            {
                Cow badCow = new Cow("Ошибка", 2, -5);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}