using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    internal class Wardrobe : Furniture, IAssemblable
    {
        /// <summary>
        /// получение кол-ва полок
        /// </summary>
        public int ShelvesCount { get; set; }

        /// <summary>
        /// Проверка на IsSpacious (>=4 полок)
        /// </summary>
        public bool IsSpacious => ShelvesCount >= 4;

        /// <summary>
        /// конструктор Wardrobe
        /// </summary>
        /// <param name="name">название</param>
        /// <param name="price">цена</param>
        /// <param name="shelvesCount">кол-во полок</param>
        public Wardrobe(string name, decimal price, int shelvesCount) : base(name)
        {
            Name = name;
            Price = price;
            ShelvesCount = shelvesCount;
        }

        public void Assemble()
        {
            System.Console.WriteLine("Wardrobe assembled successfully.");
        }

        /// <summary>
        /// вывод описания
        /// </summary>
        /// <returns></returns>
        public override string Describe()
        {
            return $"Shelf have {ShelvesCount} shelves";
        }

        /// <summary>
        /// вывод всей инфы
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"[{GetType().Name}] {Name}, {Price}, material: {Material}, shelves: {ShelvesCount}\nprice with VAT: {PriceWithVat}";
        }
    }
}
