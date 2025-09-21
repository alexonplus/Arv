using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv
{
    public class Student: Person  //Nu, tack vare arv, lägger vi till student-ID
    {
        public int StudentId; // + info arv

        public void PrintStudentInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, StudentId: {StudentId}");
            
        }


    }
}
