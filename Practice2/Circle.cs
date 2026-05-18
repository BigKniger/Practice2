using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    public class Circle : Figure, ICostable
    {
        public double Radius { get; set; }

        public Circle(string color, double radius)
            : base("Circle", color)
        {
            Radius = radius;
        }

        public override double GetArea()
            => Math.PI * Radius * Radius;

        public override double GetPerimeter()
            => 2 * Math.PI * Radius;

        public double CalculateMaterialCost(double pricePerUnit)
            => GetArea() * pricePerUnit;

        public override string GetInfo()
            => base.GetInfo() + $" | Radius: {Radius}";
    }
}
