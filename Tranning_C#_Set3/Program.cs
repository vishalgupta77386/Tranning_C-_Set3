
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tranning_C__Set3
{
    
    internal class Program
    {

        static void Main(string[] args)
        {

            string Reverse<T>(T value)
            {
                char[] arr = value.ToString().ToCharArray();
                Array.Reverse(arr);

                return new string(arr);
            }


            Console.WriteLine("Enter string :");
            string str = Console.ReadLine();
            Console.WriteLine("Reverse string : " + Reverse(str));


            Console.WriteLine("Enter number :");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Reverse number : " + Reverse(num));


        }
    }
}
