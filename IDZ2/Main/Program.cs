namespace Main
{
    using System;
    public class Program
    {
        private static readonly string _separator = "----------------------------------------";

        /// <summary>
        /// главная прграмма
        /// </summary>
        public static void Main()
        {
            Chair chair = new Chair("Stool", 1500, 5);
            chair.Material = Material.Wood;

            Table table = new Table("Dining", 8000, 6);
            table.Material = Material.Wood;

            Wardrobe wardrobe = new Wardrobe("Closet", 12000, 5);
            wardrobe.Material = Material.Wood;

            PrintFurnitureInfo(chair);
            Console.WriteLine(_separator);
            PrintFurnitureInfo(table);
            Console.WriteLine(_separator);
            PrintFurnitureInfo(wardrobe);
        }

        /// <summary>
        /// выводит инфу о мебели
        /// </summary>
        private static void PrintFurnitureInfo(Furniture furniture)
        {
            Console.WriteLine(furniture.ToString());
            Console.WriteLine(furniture.Describe());

            if (furniture is IAssemblable assemblable)
            {
                assemblable.Assemble();
            }
            else
            {
                Console.WriteLine($"{furniture.GetType().Name} cannot be assembled.");
            }
        }
    }
}
