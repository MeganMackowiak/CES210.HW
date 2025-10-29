using System;
using System.Net.Security;
//using System.Runtime.InteropServices.Marshalling;

class Program
{

    static void Main(string[] args)
    {
        int score =0; // established the int 
        
        Console.Write("Please input your final grade: ");//asked for an input 

        bool Input = int.TryParse(Console.ReadLine(), out score);//definded the bool to make sure it reads how I want it to

        if (score >= 90) // if statements decide if it is true and if false it moves on to the next statement 
        {
            Console.WriteLine(" Your grade is an A!");// if this statement is true it will return this line in the console
        }

        else if (score >= 80)
        {
            Console.WriteLine("Your grade is a B");
        }

        else if (score >= 70)
        {
            Console.WriteLine("Your grade is a C");
        } 

        else if (score >= 60)
        {
            Console.WriteLine("Your grade is a d");
        }

        else if (score >= 50)
        {
            Console.WriteLine("Your grade is a F");
        }

        else
        {
            Console.WriteLine("Please input a valued number");

            if (score >= 70)
            {
                Console.WriteLine("Congrats you passed!!");
            }

            else
            {
                Console.WriteLine("I am sorry you did not pass :(");
            }
        
        }
    }
}