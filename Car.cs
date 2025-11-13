using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp21
{
    internal class Car
    {
        //properties

        public int id;
        public string Name;
        public string Model;
        public string Company;
        public int speed;



        //constructor

        public Car(int id , string name, string model , int speed)
        {
            this.id = id;
            this.Name = name;
            this.Model = model;
            this.Company = Company;
            this.speed = speed;
        }

        //constructor 
        public Car(int id , string naem,string model, string company ,int speed)
        {
            this.id = id;   
            this.Name=Name;
            this.Model = model;
            this.Company = company;
            this.speed = speed;

        }

        //Methods
        public void Tellinfo()
        {
            Console.WriteLine($"The id of cars is {this.id}");
            Console.WriteLine($"The name of cars is {this.Name}");
            Console.WriteLine($"The model of cars is {this.Model}");
            Console.WriteLine($"The company of cars is {this.Company}");
            
        }
        public void start()
        {
            Console.WriteLine($"this car is starting");

        }
        public void Acceleration()
        {
            this.speed += 20;
            Console.WriteLine($"the car is running at {this.speed}");

        }
        public void deceleration()

        {
            this.speed -= 20;
            Console.WriteLine($"the car is declerating at {this.speed}");
        }

    }
}
