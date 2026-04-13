using System;

namespace Cybersecurity_Chatbot
{
    internal class greet_and_name
    {
        //global variable
        private string username = string.Empty;

        // Bot label constant for consistent messages across the project
        private const string BOT_LABEL = "CyberShield Bot: ";

        //void method to welcome the user
        public void welcome()
        { //start of method

            //no return because we only want to print the message to the console
            //display the welcome message with text color

            Console.ForegroundColor = ConsoleColor.Red;  //setting the text color to magenta
            Console.WriteLine("==============================="); //displaying the welcome message

            Console.ForegroundColor = ConsoleColor.DarkRed; //setting the text color to red
            Console.WriteLine("[Welcome to CyberShield Bot]"); //displaying the welcome message

            Console.ForegroundColor = ConsoleColor.Red; //setting the text color to magenta
            Console.WriteLine("==============================="); //displaying the welcome message

            //RESETTING THE COLOR TO DEFAULT
            Console.ResetColor();

        }//end of method

        //prompting the user to enter their username
        public void ask_name()
        { //start of method. doesnt need a parameter because we will assign the value to the global variable username

            // Bot instruction (uses BOT_LABEL for consistency)
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write(BOT_LABEL);

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("HEY! Enter your name."); //displaying the AI instruction

            // RESETTING THE COLOR TO DEFAULT
            Console.ResetColor();

            // DO WHILE TO REPROMPT THE USER IF THEY ENTER AN EMPTY STRING
            do
            {//start of do while

                // user prompting with text color
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("USER: ");

                // now set the color for when they enter their name
                Console.ForegroundColor = ConsoleColor.DarkCyan;

                // Read and trim input; guard against null by using null-coalescing to empty string
                // This trims leading/trailing whitespace and prevents null reference issues.
                username = (Console.ReadLine() ?? string.Empty).Trim();

                // reset the color to default
                Console.ResetColor();

            } while (!isEmpty()); //end of do while

        } //end of method


        //the boolean method to check if the user input is empty or not
        private Boolean isEmpty()
        { //start of method

            // Use IsNullOrWhiteSpace to catch whitespace-only input as empty
            if (!string.IsNullOrWhiteSpace(username))
            {//start of if

                // return success message if not empty
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(BOT_LABEL);

                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("Nice to meet you, " + username + "!"); //displaying the success message with the user's name

                // reset colour after message
                Console.ResetColor();

                // return true if the username is not empty
                return true;

            }//end of if
            else
            { //start of else

                // return error message if empty (use consistent BOT_LABEL)
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(BOT_LABEL);

                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("Please enter your name."); //displaying the error message

                // reset colour after message
                Console.ResetColor();

                // return false if the username is empty
                return false;

            } //end of else

        }//end of method

        public string getName()
        {//start of method

            return username;

        }//end of method

    }//end of class

}//end of namespace