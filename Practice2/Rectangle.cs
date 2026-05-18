using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    public class Rectangle : Figure, ICostable
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(string color, double width, double height)
            : base("Rectangle", color)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
            => Width * Height;

        public override double GetPerimeter()
            => 2 * (Width + Height);

        public double CalculateMaterialCost(double pricePerUnit)
            => GetArea() * pricePerUnit;

        public override string GetInfo()
            => base.GetInfo() + $" | W: {Width}, H: {Height}";
    }
}
