using System;

namespace Loops_Varnell_Bridget
{
    class Program
    {
        static void Main(string[] args)
        {
            //Asking user why they want to create video games
            Console.WriteLine("Why do you want to make games?");
            string response = Console.ReadLine();
            //Telling user how many spaces are in the sentence they typed out to answer the question
            Console.WriteLine($"The sentence, \"{response})\" has {CountNumberOfSpaces(response)} spaces in it.");
            //Asking user to input a whole number
            Console.WriteLine("Please enter a whole number!");
            string response2 = Console.ReadLine();
            Console.WriteLine($"The sum of the individual digits of{response2} is {SumOfDigits(response2)}!");
        }

        /// <summary>
        /// Counts how many spaces are in a given sentence
        /// </summary>
        /// <param name="sentence">The sentence to count number of spaces in</param>
        /// <returns>Number of spaces in the sentence</returns>
        static int CountNumberOfSpaces(string sentence)
        {
int numberOfSpace = 0;
            foreach (char character in sentence)
            {
                if (character == ' ')
                {
                    numberOfSpace++;
                }
            } 
            return numberOfSpace;
        }

        /// <summary>
        /// Calculates the sum of all numric digits in a string
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        static int SumOfDigits(string number)
        {
            int sum = 0;
            foreach (char digit in number)
            {
                sum += (int)Char.GetNumericValue(digit);
            }
            return sum;
        }
    }
}