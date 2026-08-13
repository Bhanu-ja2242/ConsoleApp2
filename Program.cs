using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{   
namespace Lab1_AccessModifiers
    {
        public class Student
        {
            // Data members with different access modifiers
            public string Name = "Rahul";
            private int Age = 20;
            protected string Department = "Computer Science";
            internal double CGPA = 8.5;
            protected internal string College = "ABC College";
            private protected string Address = "Aligarh, Uttar Pradesh";

            // Public method
            public void Display()
            {
                // Accessing all members inside the same class
                Console.WriteLine("Student Details:");
                Console.WriteLine("------------------------");

                Console.WriteLine("Name       : " + Name);
                Console.WriteLine("Age        : " + Age);
                Console.WriteLine("Department : " + Department);
                Console.WriteLine("CGPA       : " + CGPA);
                Console.WriteLine("College    : " + College);
                Console.WriteLine("Address    : " + Address);
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Student student = new Student();

                // Calling the public method
                student.Display();

                Console.ReadLine();
            }
        }
    }
}
    }
}
