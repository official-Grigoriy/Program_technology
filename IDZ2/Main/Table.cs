using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    internal class Table : Furniture, IAssemblable
    {
        public int SeatsCount { get; set; }

        public bool IsBigTable => SeatsCount > 4;

        public void Assemble()
        {
            Console.WriteLine("Table assembled successfully");
        }

        public Table(string name, decimal price, int seatsCount) : base(name)
        {
            Name = name;
            Price = price;
            SeatsCount = seatsCount;
        }

        public override string Describe()
        {
            return $"Table seats {SeatsCount} people.";
        }

        public override string ToString()
        {
            return $"[{GetType().Name}] {Name}, {Price}, material: {Material}, legs: {SeatsCount}\nprice with VAT: {PriceWithVat}";
        }
    }
}
