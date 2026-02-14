using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstarctClassExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Motor bike is abstract class you can not create object for that one.
            //if you try to create object it will throw compiletime error.
            // MotorBike obj = new MotorBike();

            SportsBike obj= new SportsBike();//CHILDCLASSNMAE OBJECTNAME=NEW CHILDCLASSNAME();
            //If you want to access abstarct methods always create object for child class and access abstract methods by using child class object.
            obj.NormalMethod_DisplayData();//calling the normal method
            obj.abstract_Brake();//calling the abstarct method 
            MotorBike.StaticMethod_DisplayCollegeInfomration();//we can access static methods by using classname.staticmethodname()
             obj.Color = "red";                                                  //by using abstarct class name you call call the static methods.
            Console.WriteLine(obj.Color);                                                                      //  (OR)the below way aslo we can access the abstarct clas memebers.
            MotorBike obj1 = new SportsBike();//abstactclassname objectname=new childclassname();
            obj1.abstract_Brake();
            obj1.NormalMethod_DisplayData();
            //you can not create object for abstarct class.but we can create a refrence varibale(MotorBike obj1).
            //always create the object for child class.
        }
    }
}
