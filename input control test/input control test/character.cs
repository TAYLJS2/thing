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
    internal class Character
    {
        public static void limits()
        {
            bottomRow = WindowHeight - 1;
            farRow = WindowWidth - 1;
            playerX = Clamp(playerX, 0, farRow);
            playerY = Clamp(playerY, 0, bottomRow - 1);
        }

        public static void move()
        {
            SetCursorPosition(playerX, playerY);
            Write(new string('\u25A0', 1));
            if (KeyAvailable)
            {
                bool moved = false;

                while (KeyAvailable)
                {
                    key = ReadKey(true).Key;
                }

                if ((key == RightArrow || key == D) && (playerX < farRow))
                {
                    playerX++;
                    moved = true;
                }
                else if ((key == LeftArrow || key == A) && (playerX > 0))
                {
                    playerX--;
                    moved = true;
                }
                else if ((key == UpArrow || key == W) && (playerY > 0))
                {
                    playerY--;
                    moved = true;
                }
                else if ((key == DownArrow || key == S) && (playerY < bottomRow - 1))
                {
                    playerY++;
                    moved = true;
                }
                
                if (moved)
                {
                    Clear();
                    SetCursorPosition(playerX, playerY);
                    Write(new string('\u25A0', 1));
                }
            }
        }
    }
}
