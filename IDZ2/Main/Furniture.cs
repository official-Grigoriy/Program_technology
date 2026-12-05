using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    public abstract class Furniture
    {
        private int _id;

        /// <summary>
        /// получает или задает название
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// получает или задает стоимость
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// получает или задает материал(по умолчанию дерево)
        /// </summary>
        public Material Material { get; set; } = Material.Wood;

        /// <summary>
        /// цена с НДС
        /// </summary>
        public decimal PriceWithVat => Price * 1.2m;

        /// <summary>
        /// конструктор для мебели
        /// </summary>
        /// <param name="id"></>
        /// <param name="name"></param>
        /// <param name="price"></param>
        Furniture(int id, string name, decimal price)
        {
            _id = id;
            Name = name;
            Price = price;
        }

        /// <summary>
        /// коструктор только с именем
        /// </summary>
        /// <param name="name"></param>
        public Furniture(string name) : this(0, name, 0) { }

        /// <summary>
        /// описание мебели
        /// </summary>
        /// <returns></returns>
        public abstract string Describe();
    }
}
