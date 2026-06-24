using System;
using System.Collections.Generic;
using System.Text;

namespace SystemProg_01.Models
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public bool IsSelected { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
            Quantity = 1;
            IsSelected = false;
        }
    }
}
