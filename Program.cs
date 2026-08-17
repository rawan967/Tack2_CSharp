using System;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task2_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            #region
            //Sum x , y 
            /*
            adding  x and y 
            assign the result of addition to 
            variable sum and display it in Console
            */
            int x = 10;
            int y = 20;
            int sum = x + y;
            Console.WriteLine(sum);

            //shortCut
            //(Comment) => ctrl + k + c
            //(Uncomment) => ctrl + k + u
            #endregion

            //------------------------------------------------------
            // 2  =>
            #region
            // Syntax Error => brecause y is not declared
            //               & because the value which assigned to x is string and the datatype of x is int

            int x = "10";
            console.WriteLine(x + y);

            //fix =>
            /*
                int x = 10;
                int y = 20 ;
                Console.WriteLine(x + y); //30
              
            */
            //Logical Error => the is running nature without any syntax error and it will be wrong in your result but without any clear errors
            //Ex:
            //int a = 10;
            //int b = 20;
            //int result = a - b; // Wrong logic if we want the sum
            //Console.WriteLine(result);

            //Runtime Error => this error cause in stoping the program execution at the runtime  suddenly
            //Ex:
            //int x = 5;
            //int y = 0;
            //Console.WriteLine(x / y);
            #endregion

            //------------------------------------------------------
            // 3  =>
            #region
            //string fullName = "Rawan Tarek";
            //int age = 20;
            //decimal salary = 10_000;
            //bool isStudent = true;

            //Question answer : to make variable name more describtive and readable,
            //and help developers easily identify the purpose of variables and maintain the code
            #endregion
            //------------------------------------------------------
            // 4 =>
            #region
           class Point
            {
                public int X;
            }

            Point p1 = new Point();
            Point p2 = p1;
            p1.X = 10;

            Console.WriteLine(p2.X); // 10 

            //Question answer :

            // Value Types:
            // Store the actual value.
            // Each variable has its own copy of the value.

            // Reference Types:
            // Store a reference to an object.
            // Multiple variables can refer to the same object.

        #endregion

            // 5  =>
            #region
            int x = 15, y = 4;

                Console.WriteLine("Sum = " +( x + y));
                Console.WriteLine("Sub = " + (x - y));
                Console.WriteLine("Mult = " + (x * y));
                Console.WriteLine("Division = " + (x / y));
                Console.WriteLine("Remainder = " + (x % y));

                /*
                 The output of the following code :
                int a = 2, b = 7; 
                Console.WriteLine(a % b);
                output is = 2
                 */
                #endregion
            //------------------------------------------------------
            // 6  =>
            #region
            int num =  int.Parse(Console.ReadLine());

            if (num > 10 && num % 2 == 0)
            {
                Console.WriteLine(num + " is a Valid Number");
            }


             //Question answer :
             //&& => is logical operator used in combine with two conditions
             //     and both must be true to make the total condition true other wise it will be false

                //&  => is bitwise used in bits with  Binary numbers (base 2 => 0 || 1 ) 
                //1 & 1 = 1  and 1 & 0 = 0 
                /*Ex: 
                   1001 = 9
                 & 0101 = 5
                 ----------
                   0001 = 1
                 */

                #endregion
            //------------------------------------------------------
            // 7  =>
            #region
            double input = double.Parse(Console.ReadLine());
            int i = (int)input;
            Console.WriteLine("explicit casting : " + i);

            double inpt = double.Parse(Console.ReadLine());
            int j = inpt;  //error 
            Console.WriteLine("implicit casting : " + j);


            //Question answer :
            //because double => 8bytes and int 4 bytes 
            //A double can store a wider range of values and fractional values, while an int stores only whole numbers.
            //Converting double to int may cause data loss, so explicit casting is required.
            #endregion
            //------------------------------------------------------
            // 8  =>
            #region
            string user_age = Console.ReadLine();
            int _age = int.Parse(user_age);
            bool check_validation = _age > 0;
           

            //Question answer
            //Error => FormatException  because we use (int.parse)
            //Handle It  with int.TryParse() || (try - catch) 

            #endregion
            //------------------------------------------------------
            // 9  =>
            #region
            int n1 = 5;
            int n2 = 5;
            Console.WriteLine("Prefix: " + (++n1)); //6  n1 = 6
            Console.WriteLine("Postfix: " + (n2++)); //5  n2 = 6


            //Question answer
            /*
                int x = 5; 
                int y = ++x + x++; 
                    =>  y = 12 , x = 7

                */
            #endregion

        }
    }
}
