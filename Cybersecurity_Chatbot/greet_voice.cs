using System;
using System.Media;

namespace Cybersecurity_Chatbot
{
    public class greet_voice
    {
         //auto path
        string path = AppDomain.CurrentDomain.BaseDirectory;

        public greet_voice()
        {//start of constructor

            //anything you call in the constructor will be executed immediately when you create an instance of the class
            //call the voice method
            voice();

        }//end of constructor

        //method to voice greet the user
        private void voice()
        { //start of method

            //get full path replace of Debug/Bin/
            string fullpath = path.Replace(@"bin\Debug\", "");

            //play the sound
            string joined_path = fullpath + "greet.wav";

            //create an instance of the sound player class
            SoundPlayer voice_play = new SoundPlayer(joined_path);

            //load the audio to the memory. makes sure it doesnt buffer and play immediately
            voice_play.Load();

            //play till the end of the audio
            voice_play.PlaySync();


        }//end of method
    }//end of class
}//end of namespace