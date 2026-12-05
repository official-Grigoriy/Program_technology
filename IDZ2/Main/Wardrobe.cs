using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    internal class Wardrobe : Furniture
    {
        public int ShelvesCount { get; set; }

        public bool IsSpacious => ShelvesCount >= 4;

        public Wardrobe(string name, decimal price, int shelvesCount) : base(name)
        {
            Name = name;
            Price = price;
            ShelvesCount = shelvesCount;
        }

        public override string Describe()
        {
            return $"Shelf have {ShelvesCount} shelves";
        }

        public override string ToString()
        {
            return $"[{GetType().Name}] {Name}, {Price}, material: {Material}, shelves: {ShelvesCount}\nprice with VAT: {PriceWithVat}";
        }
    }
}
