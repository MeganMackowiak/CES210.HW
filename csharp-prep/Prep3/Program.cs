using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

public class Program
{
    static void Main(string[] args)
    {

        Random randomGenerator = new Random(); //tell the code to decide a random number static links the local variable to the class 
        int number = randomGenerator.Next(1, 50);

        int guess = 0;
        while (guess != number) //looping through till the right answer is guessed 
        {
            Console.Write("Guess a number: "); //asked user for an input
            guess = int.Parse(Console.ReadLine()); //declared it will be a number and told it to read line 14 and hold the value 


            if (number < guess) 
            {
                Console.WriteLine("close try a lower number");
            }

            else if (number > guess)
            {
                Console.WriteLine("eh not close enough try higher");
            }

            else
            {
                Console.WriteLine("Perect! That is correct!"); //this loop goes through and through until the correct number is guessed 
            }
                
            }
        }

    }

