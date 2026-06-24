using System;
using System.Collections.Generic;
using System.Text;

namespace SystemProg_01.Models
{
    public class Fuel
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Fuel(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
