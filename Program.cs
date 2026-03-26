using System.Globalization;

namespace Arrays_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        { // Asks for array size and converts and stores 
            Console.WriteLine("Enter a whole number for the array size");
            int arraySize = Convert.ToInt32(Console.ReadLine());
            int[] numbers = new int[arraySize];
            int sum = 0;
            // Checks for array size, then asks for numbers to put in the array
            for(int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine("Add a whole numeber to add to the array");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
                sum += numbers[i];
            }
            // Tell sum value, sorts and prints all the number in the array
            Console.WriteLine($"The sum of the array is {sum}\n");

            Array.Sort(numbers);

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
