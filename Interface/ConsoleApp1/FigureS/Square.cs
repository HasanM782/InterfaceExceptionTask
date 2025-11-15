using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.FigureS
{
    internal class Square : Figure
    {

        public double Side { get; set; }
      
        public Square(double side)
        {
            if (side < 0)
                throw new ArgumentException("Side length cannot be negative.");
            Side = side;
        }

        public override double CalcArea()
        {
          Side = Side * Side;
            return Side;
        }
    }
}
