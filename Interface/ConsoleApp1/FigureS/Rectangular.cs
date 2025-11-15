using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.FigureS
{
    internal class Rectangular : Figure
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public Rectangular(double length, double width)
        {
            if (length < 0 || width < 0)
                throw new ArgumentException("Length and width cannot be negative.");
            Length = length;
            Width = width;
        }
        public override double CalcArea()
        {
            return Length * Width;
        }
    }
}
