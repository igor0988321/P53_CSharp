using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public abstract class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        protected Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public abstract decimal CalculateDiscount();

    }

    public class Electronics : Product
    {
        public Electronics(string name, decimal price) : base(name, price) { }

        public override decimal CalculateDiscount()
        {
            return Price * 0.10m;
        }
    }

    public class Furniture : Product
    {
        public Furniture(string name, decimal price) : base(name, price)
        {
        }

        public override decimal CalculateDiscount()
        {
            if (Price > 5000)
            {
                return Price * 0.20m;
            }
            else
            {
                return Price * 0.15m;
            }
        }
    }
}
