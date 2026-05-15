using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PassingData_1_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number = 50;
            ChangeNumber(ref number);// ref = a change on the outside method will affect the inside method...

            Console.WriteLine();
            Console.WriteLine("Outside method: "+number);
            Console.WriteLine("Press any key to exit...");
        }

        static void ChangeNumber(ref int x)
        {
            x = 80;
            Console.WriteLine("Inside method: "+x);
        }
        //Refrence parameters instead of two memory cells you will only have one
    }
}
