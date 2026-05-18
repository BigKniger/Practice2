using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    public abstract class Figure
    {
        public string Color { get; set; }
        public string Name { get; set; }

        protected Figure(string name, string color)
        {
            Name = name;
            Color = color;
        }

        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual string GetInfo()
        {
            return $"{Name} | Color: {Color} | Area: {GetArea():F2} | Perimeter: {GetPerimeter():F2}";
        }

        public static bool operator >(Figure a, Figure b)
            => a.GetArea() > b.GetArea();

        public static bool operator <(Figure a, Figure b)
            => a.GetArea() < b.GetArea();

        public static double operator +(Figure a, Figure b)
            => a.GetPerimeter() + b.GetPerimeter();

        public static bool operator ==(Figure a, Figure b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;

            return Math.Abs(a.GetArea() - b.GetArea()) < 0.01;
        }

        public static bool operator !=(Figure a, Figure b)
            => !(a == b);

        public override bool Equals(object obj)
            => obj is Figure f && this == f;

        public override int GetHashCode()
            => GetArea().GetHashCode();
    }
}
