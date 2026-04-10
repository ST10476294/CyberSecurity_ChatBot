using System;

namespace Cybersecurity_Chatbot
{
    internal class greet_and_name
    {
   //global variable
private string username = string.Empty;

    //void method to welcome the user
    public void welcome()
    { //start of method

        //no return because we only want to print the message to the console
        //display the welcome message with text color

        Console.ForegroundColor = ConsoleColor.Yellow;  //setting the text color to magenta
        Console.WriteLine("==============================="); //displaying the welcome message

        Console.ForegroundColor = ConsoleColor.Blue; //setting the text color to red
        Console.WriteLine("[Welcome to CHATBOT]"); //displaying the welcome message

        Console.ForegroundColor = ConsoleColor.Yellow; //setting the text color to magenta
        Console.WriteLine("==============================="); //displaying the welcome message

        //RESETTING THE COLOR TO DEFAULT
        Console.ResetColor();

    }//end of method

    //prompting the user to enter their username
    public void ask_name()
    { //start of method. doesnt need a parameter because we will assign the value to the global variable username

        //AI chat message and name
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("AI NAME: ");

        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("HEY! Enter your name."); //displaying the AI name

        //RESETTING THE COLOR TO DEFAULT
        Console.ResetColor();

        //DO WHILE TO REPROMT THE USER IF THEY ENTER AN EMPTY STRING
        do
        {//start of do while

            //user prompting with text color
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("USER: ");

            //now set the color for when they enter their name
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            username = Console.ReadLine();

            //reset the color to default
            Console.ResetColor();

        } while (!isEmpty()); //end of do while

    } //end of method

    //the boolean method to check if the user input is empty or not
    private Boolean isEmpty()
    { //start of method

        // if statement to check if the username is empty or not
        if (username != "")
        {//start of if

            //return success message if not empty
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("AI NAME: ");

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Nice to meet you, " + username + "!"); //displaying the success message with the user's name)

            //return true if the username is not empty
            return true;

        }//end of if
        else
        { //start of else

            //return error message if empty
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("AI NAME: ");

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Please enter your name."); //displaying the error message

            //return false if the username is empty
            return false;

        } //end of else


    }//end of method

        public string getName()
        { //start of method
            //return the username to be used in the chats class
            return username;
        } //end of method

    }//end of class
}//end of namespa