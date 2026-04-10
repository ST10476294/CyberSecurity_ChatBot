using System;
using System.Drawing;
using System.IO;

namespace Cybersecurity_Chatbot
{
    
        public class logo
        { //start of class

            //get the path of where the project is and logo image
            string path_logo = AppDomain.CurrentDomain.BaseDirectory;

            public logo()
            {//start of constructor

                asci();

            }//end of constructor

            //ascii method
            private void asci()
            {//start of method

                //replace bin and debug -> bin/Debug
                string full_path = path_logo.Replace(@"\bin\Debug\", @"\logo.png");

                //path of the logo [ where the logo is ]
                string path = full_path;

                Bitmap image = new Bitmap(path);

                // Resize for better console fit
                int width = 150;
                int height = 70; //(image.Height * width) / image.Width;
                Bitmap resized = new Bitmap(image, new Size(width, height));

                // Default color , you can set yours before this line
                string asciiChars = "@#S%?*+;:,. ";

                //start by the height
                for (int y = 0; y < resized.Height; y++)
                {//start of for loop
                 //then width
                    for (int x = 0; x < resized.Width; x++)
                    {//start of for loop
                     //color the pixel on x and y
                        Color pixel = resized.GetPixel(x, y);

                        // Convert to grayscale
                        int gray = (pixel.R + pixel.G + pixel.B) / 3;

                        // Map grayscale to ASCII
                        int index = (gray * (asciiChars.Length - 1)) / 255;

                        Console.Write(asciiChars[index]);
                    }//
                    Console.WriteLine();
                }//end of for loop
            }//end of method


        }//end of class
    }//end of namespace
