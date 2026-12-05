using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    /// <summary>
    /// 
    /// </summary>
    public class Chair : Furniture
    {
        public int LegsCount { get; set; }

        public bool IStool => LegsCount <= 3;

        public Chair (string name, decimal price, int legsCount) : base(name)
        {
            Price = price;
            LegsCount = legsCount;
        }

        public override string Describe()
        {
            //throw new NotImplementedException(); Нужно ли?
            if (IStool) return "Chair is a stool";
            return "Chair is not a stool";
        }

        public override string ToString()
        {
            return $"[{GetType().Name}] {Name}, {Price}, material: {Material}, legs: {LegsCount}\nprice with VAT: {PriceWithVat}";
        }
    }
}
