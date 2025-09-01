using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Xml.Schema;
using static System.Formats.Asn1.AsnWriter;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Basic
{
    public static void Main()
    {
        /* -----Variables----*/

        //Variables are containers for storing data values.

        /*string name = "test";
        Console.WriteLine(name);*/

        /* int myNum = 889;
         Console.WriteLine(myNum);*/

        /*int myNum;
        myNum  = 896;
        Console.WriteLine(myNum);*/

        /* int myNum = 689;
         myNum = 786;
         Console.WriteLine((myNum));*/

        /*int myNum = 8;
          double myDoubleNum = 868.8;
          char myLetter = 'k';
          bool myBool = false;
          string mytext = "Hey dude";
          Console.WriteLine(myNum);
          Console.WriteLine(myDoubleNum);
          Console.WriteLine(myLetter);
          Console.WriteLine(myBool);
          Console.WriteLine(mytext);*/

        /*----------Constant--------*/

        /*If you don't want others (or yourself) to overwrite existing values, you can add the const 
         keyword in front of the variable type.*/

        /*--------Display Variables---------*/

        //The WriteLine() method is often used to display variable values to the console window.

        /*string name = "Ayush";
        Console.WriteLine("Hey " + name);*/

        /*string firstName = "Atul ";
        string lastName = "Singh";
        string fullName = (firstName + lastName);
        Console.WriteLine(fullName);*/

        /*int a = 8;
        int b = 5;
        Console.WriteLine(a + b);*/

        /*-------Multiple Variables---------*/

        // To declare more than one variable of the same type, use a comma-separated list:

        /*int x = 5, y = 8, z = 4;
        Console.WriteLine(x + y + z);*/

        /*int x, y, z;
        x = y = z = 87;
        Console.WriteLine(x + y + z);*/


        /*---------DataTypes----------*/

        //define what kind of data a variable can store.


        /*---------Type Casting--------*/

        // Type casting is when you assign a value of one data type to another type.

        /*   
           // implicit casting- converting a smaller type to a larger type size
         
             int myInt = 9;
             double myDouble = myInt; 

           Console.WriteLine(myInt);
           Console.WriteLine(myDouble); */
        /*
                 // Explicit Casting- converting a larger type to a smaller size type
                double myDouble = 9.78;
                int myInt = (int)myDouble;

                Console.WriteLine(myDouble);
                Console.WriteLine(myInt);*/

        /*-------User Input--------*/

        /*Console.WriteLine("Enter Username: ");
        string user = Console.ReadLine();
        Console.WriteLine("Your username is:" + user);*/

        /*Console.WriteLine("Enter your Age: ");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Your age is: " + age);*/

        /*---------Operators----------*/
        // Operators are used to perform operations on variables and values.

        /*int x = 7 + 7;SSSS
        Console.WriteLine(x);
        Console.ReadLine();*/

        /* int sum1 = 6;
         int sum2 = 7;
         int sum3 = sum1 + sum2;
         Console.WriteLine(sum3);
         Console.ReadLine();*/


        /* int sub1 = 8;
         int sub2 = 4;
         Console.WriteLine(sub1 - sub2);
         Console.ReadLine();*/

        /* int mul1 = 10;
         int mul2 = 9;
         Console.WriteLine(mul1 * mul2);*/

        /*int mod1 = 7;
        int mod2 = 3;
        Console.WriteLine(mod1 % mod2);
        Console.ReadLine();*/

        /*int x = 4;
        x++;
        Console.WriteLine(x);
        Console.ReadLine();*/

        /*int y = 9;
        y--;
        Console.WriteLine(y);
        Console.ReadLine();*/

        /*int x = 10;
        int y = 5;
        Console.WriteLine(x / y);
        Console.ReadLine();*/

        /*int x = 7;
        x += x;                //Assignment  Operator
        Console.WriteLine(x);
        Console.ReadLine();*/

        /*int y = 8;
        y -= y;
        Console.WriteLine(y);
        Console.ReadLine();*/

        /*int x = 8;
        int y = 10;
        Console.WriteLine(x > y);   //Comparison Operator
        Console.ReadLine();*/

        /*int x = 6;
        int y = 6;
        Console.WriteLine(x == y);
        Console.ReadLine();*/

        /*int x = 8;
        int y = 10;
        Console.WriteLine(x != y);*/

        /*int x = 4;
        int y = 5;
        Console.WriteLine(x <= y);*/

        /*int x = 9;
        int y = 4;
        Console.WriteLine(x >= y);*/

        /*int x = 9;
        Console.WriteLine(x > 3 && x < 10);*/   // Logical and Operator

        /*int x = 7;
        Console.WriteLine(x < 8 || x > 20);*/   // Logial Or Operator

        /*int x = 9;
        Console.WriteLine(!(x < 10 && x < 15));*/  // Logical not Operator

        /*------------String----------*/

        //A string variable contains a collection of characters surrounded by double quotes:

        /*string greeting = "hey dude";
        Console.WriteLine(greeting);*/

        /*string txt = "OUYUTIYKTJSRDHGJHK";
        Console.WriteLine("The length of text string is: " + txt.Length);*/   //String Length

        /*  string txt = "hey Developers";
          Console.WriteLine(txt.ToUpper());*/

        /*string txt = "HEY dude";
        Console.WriteLine(txt.ToLower());*/

        /*string firstName = "Ayush ";
        string lastName = "Singh";
        string fullName = firstName + lastName;   // Concatenation string
        Console.WriteLine(fullName);
        Console.ReadLine();*/

        /*string firstName = "Piyush ";
        string lastName = "Singh";
        string fullName = string.Concat(firstName, lastName);
        Console.WriteLine(fullName);*/

        /* string x = "78";
         string y = "56";
         string z = x + y;
         Console.WriteLine(z);*/

        /* string firstName = "Piyush";
         string lastName = "Singh";
         string name = $"My full name is: {firstName} {lastName}";   //string Interpolation
         Console.WriteLine(name);*/

        /* string myString = "piyush singh";   
         Console.WriteLine(myString[5]);*/                  //Access String

        /*---------If & esle Statement------------*/

        /*if (8 > 7)
        Console.WriteLine("4 is greater than 7");*/

        /*int x = 3;
        int y = 8;
        if (x < y);
        {
            Console.WriteLine("X is less than Y");
        }*/

        /*int time = 20;
        if (time < 18)
        {
            Console.WriteLine("Good Morning");
        }
        else
        {
            Console.WriteLine("Good Evening");
        }*/

        /* int time = 20;
         if (time < 10)
         {
             Console.WriteLine("Good Morning");
         }
         else if(time < 20)
         {
             Console.WriteLine("Good Day");
         }
         else
         {
             Console.WriteLine("Good Evening");
         }*/

        /*int time = 20;
        string result = (time < 18) ? "Good Day" : "Good Evening";  // Ternory Operator
        Console.Write(result);*/

        /*--------Switch Statement---------*/
        //Use the switch statement to select one of many code blocks to be executed.

        /*int day = 5;
        switch (day)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;
        }*/

        /*----------Loops----------*/

        // Loops can execute a block of code as long as a specified condition is reached.

        /*int i = 8;
        while (i < 10) ;          // while loop
        {
            Console.WriteLine(i);
            i++;   
        }*/


        /* int i = 0;
         do                             // Do while loop
         {
             Console.WriteLine(i);
             i++;
         }
         while (i < 5);*/

        /*for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(i);       // For loop
        }*/

        /* string[] cars = { "volo", "ford", "mercedes" };
         foreach (string i  in cars)          // For each loop
         {
             Console.WriteLine(i);  
         }*/

        /*---------Break/Continue Statement---------*/
        /*
                for (int i = 0; i < 10; i++)
                {
                    if (i == 4)
                    {
                        break;                         //Break statement
                    }
                    Console.WriteLine(i);
                }*/

        /* for (int i = 0; i < 10; i++)
         {
            if (i == 8)
             {
                 continue;                     //Continue Statement
             }
             Console.WriteLine(i);
         }
         Console.ReadKey();*/

        /*------------Array----------*/

        //Array are used to store multiple value in single vriable.

       /* string[] cars = { "volo", "farari", "Defender" };
        Console.WriteLine(cars[2]);*/



    }
}