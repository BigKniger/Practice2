using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    public class Triangle : Figure, ICostable
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(string color, double a, double b, double c)
            : base("Triangle", color)
        {
            A = a;
            B = b;
            C = c;
        }

        public override double GetPerimeter()
            => A + B + C;

        public override double GetArea()
        {
            double p = GetPerimeter() / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }

        public double CalculateMaterialCost(double pricePerUnit)
            => GetArea() * pricePerUnit;

        public override string GetInfo()
            => base.GetInfo() + $" | Sides: {A}, {B}, {C}";
    }
}
