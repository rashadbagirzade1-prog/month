using System;

namespace PharmacyApp
{
    class Medicine
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Count { get; set; }

        public Medicine(string name, double price, int count)
        {
            Name = name;
            Price = price;
            Count = count;
        }
    }
}