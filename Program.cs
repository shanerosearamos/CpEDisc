using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCpeDisc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numOfStudents = 5;
            int[] grades = new int[numOfStudents];
            Console.WriteLine("Input student grades: ");
            int x = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Input the amount of subjects");
            int y = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < y ; i++)
            {
                string[] input = Console.ReadLine().Split(' ');

            }







        }
    }
}
