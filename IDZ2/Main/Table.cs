using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    internal class Table : Furniture, IAssemblable
    {
        /// <summary>
        /// получает количество сидений
        /// </summary>
        public int SeatsCount { get; set; }

        /// <summary>
        /// проверка на > 4 сидений
        /// </summary>
        public bool IsBigTable => SeatsCount > 4;

        /// <summary>
        /// 
        /// </summary>
        public void Assemble()
        {
            Console.WriteLine("Table assembled successfully");
        }

        /// <summary>
        /// класс Table
        /// </summary>
        /// <param name="name">название</param>
        /// <param name="price">цена</param>
        /// <param name="seatsCount">кол-во сидений</param>
        public Table(string name, decimal price, int seatsCount) : base(name)
        {
            Name = name;
            Price = price;
            SeatsCount = seatsCount;
        }

        /// <summary>
        /// вывод описания
        /// </summary>
        /// <returns>Table seats {SeatsCount} people</returns>
        public override string Describe()
        {
            return $"Table seats {SeatsCount} people.";
        }

        /// <summary>
        /// вывод всей инфы
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"[{GetType().Name}] {Name}, {Price}, material: {Material}, legs: {SeatsCount}\nprice with VAT: {PriceWithVat}";
        }
    }
}
