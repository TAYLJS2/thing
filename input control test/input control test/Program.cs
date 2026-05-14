using System.Runtime.InteropServices.Marshalling;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;
using static System.Math;
using static System.ConsoleKey;
using static input_control_test.Globals;
using static input_control_test.Character;
using static input_control_test.Menu;

namespace input_control_test
{

    public static class Globals
    {
        public static int bottomRow = WindowHeight - 1, farRow = WindowWidth - 1, playerX = 0, playerY = bottomRow - 1;
        public static ConsoleKey key;
        public static bool start = false, menuStart = true;
    }

    internal class Program
    {
        static void Main()
        {
            CursorVisible = false;
            startMenu();

            
            while (start == true)
            {
                limits();
                move();


                if (key == Escape)
                {
                    start = false;
                    menuStart = true;
                    startMenu();
                }

            }
        }
        
        
    }

    
}
