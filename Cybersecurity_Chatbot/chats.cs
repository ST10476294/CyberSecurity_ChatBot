using System;
using System.Collections;
using System.Security.Cryptography;

namespace Cybersecurity_Chatbot
{
    public class chats { 
        // Answer index constants -> protects against reordering and makes code easier to explain
        private const int IDX_PASSWORD = 0;
    private const int IDX_PHISHING = 1;
    private const int IDX_SAFE_BROWSING = 2;
    private const int IDX_STATUS = 3;
    private const int IDX_PURPOSE = 4;
    private const int IDX_TOPICS = 5;

    // Bot / User display configuration
    private const string BOT_LABEL = "CyberShield Bot: ";
    private readonly ConsoleColor BotColor = ConsoleColor.Magenta;
    private readonly ConsoleColor UserColor = ConsoleColor.Cyan;

    //global arrays
    ArrayList answers = new ArrayList(); //going to hold/store the answers that the AI gives to the user
    ArrayList ignoring = new ArrayList();//going to hold/store the words that the AI is ignoring

    //METHOD TO CHAT
    public void ai_chat(string name)
    {//start of method

        //now store the answers
        answers.Add("A password must be at least 8 characters long and should include letters, numbers, and symbols." +
                    "A strong password should also be unique and hard to guess.");

        answers.Add("Phishing is when attackers trick you into giving personal information through fake emails or messages. " +
            "You should always verify links before clicking and never enter your details on suspicious websites");

        answers.Add("Safe browsing means using the internet in a secure way by avoiding suspicious websites and not downloading unknown files. " +
            "You should always check that a website is secure and keep your browser updated");

        //GENRAL ANSWERS
        answers.Add("I am just a program, but i am functioning correctly and ready to help you with cybersecurity information");

        answers.Add("My purpose is to help you understand cybersecurity and stay safe online");

        answers.Add("You can ask me about password safety, phishing, and safe browsing");

        //store ignore
        ignoring.Add("what");
        ignoring.Add("is");
        ignoring.Add("your");
        ignoring.Add("tell");
        ignoring.Add("me");
        ignoring.Add("about");
        ignoring.Add("please");
        ignoring.Add("can");
        ignoring.Add("i");
        ignoring.Add("the");
        ignoring.Add("a");
        ignoring.Add("an");
        ignoring.Add("and");
        ignoring.Add("or");
        ignoring.Add("to");
        ignoring.Add("for");
        ignoring.Add("of");
        ignoring.Add("on");
        ignoring.Add("in");
        ignoring.Add("at");
        ignoring.Add("by");
        ignoring.Add("with");
        ignoring.Add("from");
        ignoring.Add("that");
        ignoring.Add("this");
        ignoring.Add("are");
        ignoring.Add("am");
        ignoring.Add("be");
        ignoring.Add("was");
        ignoring.Add("were");
        ignoring.Add("have");
        ignoring.Add("has");
        ignoring.Add("do");
        ignoring.Add("does");
            ignoring.Add("did");
            ignoring.Add("will");

            //do while loop to chat with the user
            string asking = string.Empty; //variable to hold the user's input

        do
        {//start of do while.

            // ask using user's colour then read input
            asking = ReadUserInput(name);

        } while (end_chat(asking));

    }//end of method

    // small helper: print bot response in configured colour with consistent label
    private void WriteBot(string message)
    { //start of method

        var prev = Console.ForegroundColor;

        try
        {

            Console.ForegroundColor = BotColor;
            Console.Write(BOT_LABEL);
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(message);

        }
        finally
        {

            Console.ForegroundColor = prev;

        }

    }//end of method

    // small helper: prompt user in configured colour and read input (keeps prompt consistent)
    private string ReadUserInput(string name)
    {//start of method

        var prev = Console.ForegroundColor;

        try
        {

            Console.ForegroundColor = UserColor;
            Console.Write(name + ": ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string input = Console.ReadLine();
            return input;

        }
        finally
        {

            Console.ForegroundColor = prev;

        }

    }//end of method

    //method to check if user wants to exit or chat
    private Boolean end_chat(string question)
    {//start of method

        // Guard: protect against null or empty input (Console.ReadLine can return null)
        if (string.IsNullOrWhiteSpace(question))
        {//start of if statement

            WriteBot("I didn't get that. Could you rephrase?");
            return true;

        }//end of if statement

        // Normalize trimmed lower-case version of the full question for special-case checks
        string trimmedLower = question.Trim().ToLower();

        // Check for exit (case-insensitive)
        if (trimmedLower == "exit")
        {//start of if statement

            WriteBot("Goodbye!");
            return false;

        }//end of if statement

        /* Explicit checks for common full-phrase questions so the bot returns
          the expected general answers reliably (handles punctuation and casing).
         These do not change your structure; they simply return the appropriate
         stored answer by index in the ArrayList.*/

        // Special-case: "How are you" -> return the general "I am just a program..." answer.
        if (trimmedLower.StartsWith("how are you"))
        {//start of if statement

            WriteBot(answers[IDX_STATUS] as string);
            return true;

        }//end of if statement

        // Special-case: questions about purpose -> return the purpose answer.
        if (trimmedLower.StartsWith("what is your purpose") ||
            trimmedLower.StartsWith("what's your purpose") ||
            trimmedLower.StartsWith("whats your purpose") ||
            trimmedLower.Contains("purpose"))
        {//start of if statement

            WriteBot(answers[IDX_PURPOSE] as string);
            return true;

        }//end of if statement

        // Special-case: "What can I ask you about" -> list topics.
        if (trimmedLower.StartsWith("what can i ask") ||
            trimmedLower.Contains("what can i ask you") ||
            trimmedLower.Contains("what can i ask about"))
        {//start of if statement

            WriteBot(answers[IDX_TOPICS] as string);
            return true;

        }//end of if statement

        // Topic shortcuts: direct topic queries map to their specific answer entries
        if (trimmedLower.Contains("password"))
        {//start of if statement

            WriteBot(answers[IDX_PASSWORD] as string);
            return true;

        }//end of if statement

        if (trimmedLower.Contains("phish"))
        {//start of if statement // covers "phish" or "phishing"

            WriteBot(answers[IDX_PHISHING] as string);
            return true;

        }//end of if statement

        if (trimmedLower.Contains("safe browse") || trimmedLower.Contains("browsing") || trimmedLower.Contains("safe browsing"))
        {//start of if statement

            WriteBot(answers[IDX_SAFE_BROWSING] as string);

            return true;
        }//end of if statement

        /*TOKEN-BASED MATCHING (normalized
        Fall back to word-by-word matching but normalize tokens first:
         - remove punctuation (non-alphanumeric)
        - lowercase tokens
        - skip ignored filler words
         This preserves your existing loop structure and ArrayList usage,
         but fixes the case/punctuation issues that caused missed matches.*/

        //get the question word by word (remove empty entries)
        string[] find_words = question.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        //foreach to search the answer and ignore
        bool found = false;

        foreach (string words in find_words)
        {//start of outer foreach

            // Normalise token: remove non-alphanumeric characters and lower-case
            char[] buffer = new char[words.Length];
            int idx = 0;

            foreach (char c in words)
            {//start of inner foreach

                if (char.IsLetterOrDigit(c))
                {//start of if statement

                    // use ToLowerInvariant for consistent lowercase behaviour
                    buffer[idx++] = char.ToLowerInvariant(c);

                }//end of if statement

            }//end of inner foreach

            string token = idx > 0 ? new string(buffer, 0, idx) : string.Empty;// token is now cleaned of punctuation and lowercased for matching

            // skip empty tokens (e.g., tokens that were only punctuation)
            if (string.IsNullOrEmpty(token))
            {//start of if statement

                continue;

            }//end of if statement

            // skip ignored/common filler words (already stored in ignoring)
            if (ignoring.Contains(token))
            {//start of if statement

                continue;

            }//end of if statement

            // then check answers using case-insensitive search (IndexOf with StringComparison)
            foreach (object obj in answers)
            {//start of inner foreach

                string find_answer = obj as string;

                if (string.IsNullOrEmpty(find_answer))
                {//start of inner if statement

                    continue;

                }//end of inner if statement

                // Case-insensitive substring search without modifying stored answer text
                if (find_answer.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                {//start of inner inner if statement

                    // DISPLAY THE ANSWER
                    WriteBot(find_answer);

                    // THEN ASSIGN TO TRUE and exit inner loop
                    found = true;
                    break;

                }//end of inner inner if statement

            }//end of inner foreach

            // If an answer was found, break the outer loop as well so we respond only once
            if (found)
            {//start of if statement

                break;

            }//end of if statement

        }//end of outer foreach

        // Fallback when nothing matched: helpful default prompt (input validation requirement)
        if (!found)
        {//start of if statement

            WriteBot("I'm not sure I understand. You can ask about passwords, phishing, or safe browsing.");

        }//end of if statement

        return true;
    }//end of method
}//end of class
}//end of namespace