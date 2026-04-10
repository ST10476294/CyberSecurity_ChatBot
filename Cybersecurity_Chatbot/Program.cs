using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cybersecurity_Chatbot
{
    internal class Program
    {
        static void Main(string[] args) { 
          //creating an instance for the class greet_and_name with an object name greeting_and_name

        //creaing an instance for the greet_voice class
        //class with a constructor

            new greet_voice()
        {
        }; //creating an instance for the greet_voice class without an object name because we only want to call the constructor

        //instance for the logo class with a constructor
        new logo() { };

        greet_and_name greeting_and_name = new greet_and_name();

        //calling the method welcome using the object name greeting_and_name
        greeting_and_name.welcome();

            //calling the method ask_name using the object name greeting_and_name
            greeting_and_name.ask_name();

            //get the username from greet_and_name
            string name = greeting_and_name.getName();

        //create a class called chats with an objects name chatting
        chats chatting = new chats();

        //call the method ai_chat with a parameter
        chatting.ai_chat(name);

        }//end of main method
}//end of class
}//end of namespace
