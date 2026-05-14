using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using static System.Math;
using static System.ConsoleKey;
using static input_control_test.Globals;
using static input_control_test.Program;


namespace input_control_test
{
    internal class Menu
    {
        static int option = 1;

        public static void startMenu()
        {
            while ( menuStart == true)
            {

                Clear();

                if (option == 1)
                {
                    BackgroundColor = ConsoleColor.White;
                    ForegroundColor = ConsoleColor.Black;
                    WriteLine("> PLAY    ");
                    ResetColor();
                    WriteLine("  CONTROLS");
                    WriteLine("  EXIT    ");
                }
                else if (option == 2)
                {
                    WriteLine("  PLAY    ");
                    BackgroundColor = ConsoleColor.White;
                    ForegroundColor = ConsoleColor.Black;
                    WriteLine("> CONTROLS");
                    ResetColor();
                    WriteLine("  EXIT    ");
                }
                else if (option == 3)
                {
                    WriteLine("  PLAY    ");
                    WriteLine("  CONTROLS");
                    BackgroundColor = ConsoleColor.White;
                    ForegroundColor = ConsoleColor.Black;
                    WriteLine("> EXIT    ");
                    ResetColor();
                }

                key = ReadKey(true).Key;
                menuControl();
                menuOpperation();
            }
        }

        static void menuOpperation()
        {

            if ((key == Spacebar || key == Enter) && (option == 1))
            {
                start = true;
                menuStart = false;
                Clear();
            }   
            else if ((key == Spacebar || key == Enter) && (option == 2))
            {
                
                menuStart = false;
                Clear();
                WriteLine("MOVEMENT:                    ARROW KEYS");
                WriteLine("OR:                                WASD");
                WriteLine("\nWHILE PLAYING PRESS ESCAPE TO OPEN MENU");
                BackgroundColor = ConsoleColor.White;
                ForegroundColor= ConsoleColor.Black;
                WriteLine("\n\n\n> RETURN  ");
                ResetColor();

                bool inControls = true;
                while (inControls)
                {
                    ConsoleKey controlKey = ReadKey(true).Key;
                    if (controlKey == Spacebar || controlKey == Enter)
                    {
                        inControls = false;
                        menuStart = true;
                    }
                }


            }
            else if ((key == Spacebar || key == Enter) && (option == 3))
            {
                
                menuStart = false;
            }


        }

        static void menuControl()
        {
           
            if ((key == DownArrow || key == S) && (option < 3))
            {
                option++;
            }
            else if ((key == UpArrow || key == W) && (option > 1))
            {
                option--;
            
            }
        }
    }
}
