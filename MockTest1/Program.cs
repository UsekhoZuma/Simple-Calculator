

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MockTest1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Simple Calculator!!!"); //Heading

            Console.WriteLine("\n1 - Addition \n2 - Subtraction \n3 - Multiplication \n4 - Division");//Print the list of options for the user
            Console.Write("\nChoose a category (1 - 4): "); //Inform user of what is expected from them

            int iCategory = int.Parse(Console.ReadLine()); //Prompt user to enter option

            if (iCategory < 1 || iCategory > 4) //Check if user input is invalid and inform user if it is
            {
                Console.WriteLine("Please enter a valid input!"); //Inform user in case of invalid code
            }
            else //user input is valid, continue with code
            {
                Console.Write("Enter first number: ");//Inform user to enter first number
                int iNum1 = int.Parse(Console.ReadLine());//Prompt user to enter first number

                Console.Write("Enter second number: ");//Inform user to second first number
                int iNum2 = int.Parse(Console.ReadLine());//Prompt user to second first number

                if (iNum1 <= 0 || iNum2 <= 0) //Stop program if any of the numbers is equal to or less than zero
                {
                    Console.WriteLine("Both numbers must be greater than zero to perform the calculation"); //Inform user of invalid input
                }

                else //Input is valid, continue with code
                {
                    switch (iCategory)//Desides which operation to use depending on chosen user category.
                    {
                        case 1:
                            Console.WriteLine("Answer = " + (iNum1 + iNum2)); //Prints out answer
                            break;

                        case 2:
                            Console.WriteLine("Answer = " + (iNum1 - iNum2)); //Prints out answer
                            break;

                        case 3:
                            Console.WriteLine("Answer = " + iNum1 * iNum2); //Prints out answer
                            break;

                        case 4:
                            Console.WriteLine("Answer = " + iNum1 / iNum2); //Prints out answer
                            break;


                    }

               
                }
            }
            Console.WriteLine("\nEnter any key to exit! ");//Tells user what to do to close program after full completion
            Console.ReadKey(); //Keeps program running until user closes it.
        }//Method
    }//Class
}
