using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstarctClassExample2
{
    internal class SportsBike : MotorBike
    {
        //Parent class Abstrct method must be implement in child class with override keyword.
        //If you are not override parent class abstarct method in the child class it will throw compiletime error. like(mplemet that abstarct method in child class)

        public override void abstract_Brake()
        {
            //Here you can write your logic as per ur requirment.
            Console.WriteLine("I am writing logic");
        }


        string color;
        internal override string Color
        {
            get
            {
                return color;
            }
            set
            {
                color = value;
            }
        }
    }
}
