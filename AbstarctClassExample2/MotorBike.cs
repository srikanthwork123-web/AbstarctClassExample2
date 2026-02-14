using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstarctClassExample2
{/*
  *Abstract class is a collection of abstract members and non abstract members.
in abstact class we can write abstarct methods and non abstact methods(norma methods,static methods)
in normal class you can't write abstarct methods.if you write it wil throw compile time error.
    */
    internal abstract class MotorBike
    {
        // public abstract int userName;//The modifier 'abstract' is not valid on fields. Try using a property instead.
        //public  void Brake();//this is abstarct method.beafore returntype we must use abstract.
        public abstract void abstract_Brake();//this is abstract method.
                                              //public void Bike();//this is non abstarct method.for non abstarct method it contains method heading+Body

        //abstract property
        internal abstract string Color
        {
            get;
            set;
        }

        public void NormalMethod_DisplayData()//non abstarct method or (norml method) it contains method heading+Body
        {
            Console.WriteLine("I am Displayig Data");
        }
        public static  void StaticMethod_DisplayCollegeInfomration()//This is Static Method.
        {
            Console.WriteLine("I am Studying Jntu college");
        }
    }
}
