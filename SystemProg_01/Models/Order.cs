using System;
using System.Collections.Generic;
using System.Text;

namespace SystemProg_01.Models
{
    public class Order
    {
        public Fuel SelectedFuel { get; set; }
        public double FuelLiters { get; set; }
        public double FuelAmount { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();

        public double TotalFuelCost => SelectedFuel != null && FuelLiters > 0
            ? FuelLiters * SelectedFuel.Price
            : FuelAmount;

        public double TotalProductsCost
        {
            get
            {
                double total = 0;
                foreach (var product in Products)
                {
                    if (product.IsSelected && product.Quantity > 0)
                        total += product.Price * product.Quantity;
                }
                return total;
            }
        }

        public double TotalCost => TotalFuelCost + TotalProductsCost;
    }
}
