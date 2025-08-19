using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class MyMath
    {
        public static int leseArrayein(int[] array)
        {
            int i = 0;
            while (i < array.Length)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                {
                    array[i] = value;
                    i++;
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte eine ganze Zahl eingeben.");
                }
            }
            return i;
        }
        public static int Calc_ggT(int x, int y) { 
            while (y != 0)
            {
                int z = x % y;
                x = y;
                y = z;
            }
            return x;
        }

        public static int Calc_ggT_r(int x, int y)
        {
            if (y == 0)
            {
                return x;
            }
            else
            {
                return Calc_ggT_r(y, x % y);
                

                
            }
        }
        
        public static int Calc_kgV(int x, int y)
        {
            return (x * y) / Calc_ggT(x, y);
        }

        public static double mittelwert(int[] array)
        {
            double sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }
            return sum / array.Length;
        }

        public static int groessterwert(int x, int y)
        {
            if (x > y)
            {
                return x;
            }
            else
            {
                return y;
            }
        }

        public static int swapVariable(int x, int y)
        {
            int temp = x;
            x = y;
            y = temp;
            return x;
        }

        public static int[] reverseArray(int[] array)
        {
            
            int[] reversedArray = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                reversedArray[i] = array[array.Length - 1 - i];
            }
            return reversedArray;
        }

        public static int[] SortArray(int[] array)
        {
            Array.Sort(array);  
            return array;
        }


        public static int kleinsterwert(int x, int y)
        {
            if (x < y)
            {
                return x;
            }
            else
            {
                return y;
            }
        }

        public static int ReadInt(string prompt)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte eine ganze Zahl eingeben.");
                }
            }
        }
        public static void showResult(int x, int y)
        {
            Console.WriteLine($"ggT von({x} und {y}) = {Calc_ggT(x, y)}");
            Console.WriteLine($"kgV von({x} und {y}) = {Calc_kgV(x, y)}");
        }
    }
}
