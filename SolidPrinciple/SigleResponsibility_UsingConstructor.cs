using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciple
{
    class Student
    {
        int Sid;
        string Name;
        public Student()
        {
            Sid = 1;
            Name = "ABC";
            Console.WriteLine("Student Details Assigned");
        }  
        public void StudentDetails()
        {
            Console.WriteLine("Student id is "+ Sid);
            Console.WriteLine("Student Name is " + Name);
        }
    }
    internal class SigleResponsibility_UsingConstructor
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.StudentDetails(); 
        }
    }
}
