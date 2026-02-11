using System;
using System.Collections.Generic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment3._3
{
   
    class Program
    {
        public static bool CanPlaceFlowers(int[] array, int flowersToPlant) //O(n)
        {
            if (flowersToPlant == 0) return true; // if zero plants to plant ->True
            int previous = 0, current = 1;

            while (current < array.Length)
            {
                if (array[previous] == 1)
                {
                    current = current + 2;
                    previous = current - 1;
                }
                else if (array[current] == 1)
                {
                    current = current + 2;
                    previous = current - 1;
                }
                else
                {
                    array[previous] = 1;
                    flowersToPlant--;
                    if (flowersToPlant == 0)
                        return true;
                    current = current + 2;
                    previous = current - 1;
                }

            }
            if (array[array.Length - 2] == 0 && array[array.Length - 1] == 0)
            {
                flowersToPlant--;
            }
            if (flowersToPlant <= 0)
                return true;
            return false;
        }

        static int FibDPStaircase(int n) 
        {
            int num1 = 0;
            int num2 = 1;
            int num3 =0;
            int i = 0;
            
            while (i < n)
            {
                num3 = num2 + num1;
                num1 = num2;
                num2 = num3;
                i++;
            }
            return num3;
        }



        static void Main(string[] args)
        {

            
            Console.WriteLine("--- Flowers Test Cases ---");
            Console.WriteLine("Test 1 Expexted (True): Input: 1,0,0,0,1 with 1 plant to be planted: " + CanPlaceFlowers(new int[] { 1, 0, 0, 0, 1 }, 1));
            Console.WriteLine("Test 2 Expected (False):Input: 1,0,0,0,1 with 2 plants to be planted: " + CanPlaceFlowers(new int[] { 1, 0, 0, 0, 1 }, 2));
            Console.WriteLine("Test 3 Expected (True): Input: 0,0,1,0,0 with 1 plant to be planted: " + CanPlaceFlowers(new int[] { 0, 0, 1, 0, 0 }, 1));

            Console.WriteLine("\n--- Staircase Test Cases ---");
            Console.WriteLine("Test 1 (n=2): " + FibDPStaircase(2));            
            Console.WriteLine("Test 2 (n=3): " + FibDPStaircase(3));            
            Console.WriteLine("Test 3 (n=5): " + FibDPStaircase(5));

        }

       
    }
}