using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    /// <summary>
    /// класс Chair дочерний от Furniture
    /// </summary>
    public class Chair : Furniture
    {
        /// <summary>
        /// получение LegsCount
        /// </summary>
        public int LegsCount { get; set; }

        /// <summary>
        /// проверка на IsStool(LegsCount <= 3)
        /// </summary>
        public bool IStool => LegsCount <= 3;

        /// <summary>
        /// конструкотор Chair
        /// </summary>
        /// <param name="name">название</param>
        /// <param name="price">цена</param>
        /// <param name="legsCount">кол-во ножек</param>
        public Chair (string name, decimal price, int legsCount) : base(name)
        {
            Name = name;
            Price = price;
            LegsCount = legsCount;
        }


        /// <summary>
        /// вывод описания и проверка на IsStool
        /// </summary>
        /// <returns></returns>
        public override string Describe()
        {
            if (IStool) return "Chair is a stool";
            return "Chair is not a stool";
        }

        /// <summary>
        /// вывод всей инфы
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"[{GetType().Name}] {Name}, {Price}, material: {Material}, legs: {LegsCount}\nprice with VAT: {PriceWithVat}";
        }
    }
}
