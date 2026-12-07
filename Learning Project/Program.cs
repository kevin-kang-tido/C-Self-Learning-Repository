


using System.Reflection.Metadata.Ecma335;

namespace Learning_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int myNum = 5;               // Integer (whole number)
            double myDoubleNum = 5.99D;  // Floating point number
            char myLetter = 'D';         // Character
            bool myBool = true;          // Boolean
            string myText = "Hello";     // String 
            String myStirngText = "This is text";
            ///  "" 


            /// How to Convert String to int 
            string textAage = "23";
            string numberText = "30";
            int convertResult = Convert.ToInt32(textAage);
            int convertResult1 = Convert.ToInt32(numberText);

            // 1. String interpolation (recommended, the modern way)
            Console.WriteLine($"Here is new Convert Result! : {convertResult}");

            // 2. Placeholder {0}
            Console.WriteLine("Here is new Convert Result! : {0}", convertResult);

            // 3. Concatenation with +
            Console.WriteLine("Here is new Convert Result! : " + convertResult);


            Console.WriteLine(" Enter your name : ");
            string? name = Console.ReadLine();
            Console.WriteLine(name);


            //  Texting with code learning ! 
            long myLong = 900000L;

            Console.WriteLine(myLong);

            // Locking console ! 
            Console.WriteLine("Hello, World!");
            Console.WriteLine("This is for Testing Messsage!");
            Console.WriteLine(" New Line Tesitng");
        }
    }
}
