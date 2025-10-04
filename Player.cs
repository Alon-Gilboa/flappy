using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace flappy_bird
{
    class Player
    {


        private int x;
        private int y;
        private char chr;
        private ConsoleColor fColor;
        private ConsoleColor bColor;
        private int score;


        public Player(MTP p)
        {
            this.x = p.GetX();
            this.y = p.GetY();
            this.chr = p.GetChr();
            this.fColor = p.GetFColor();
            this.bColor = p.GetBColor();
        }

        public int GetX()
        {
            return this.x;
        }
        public void SetX(int x) { this.x = x; }
        public void SetY(int y) { this.y = y; }
        public int GetY() {return this.y;}
        public int GetScore() { return this.score;}
        public void SetScore(int score) { this.score = score; }


        public void Draw()
        {
            Console.ForegroundColor = this.fColor;
            Console.BackgroundColor = this.bColor;
            for(int i =0; i< 4; i++)
            {
                Console.SetCursorPosition(this.x + i, this.y);
                Console.Write(this.chr);
            }
            Console.SetCursorPosition(this.x + 4, this.y);
            Console.Write('>');
            Console.SetCursorPosition(this.x + 2, this.y - 1);
            Console.Write('\\');
        }
        public bool Flop(bool flopping)
        {
            Console.SetCursorPosition(this.x + 2, this.y - 1);
            Console.ForegroundColor = this.fColor;
            Console.BackgroundColor = this.bColor;
            if (!flopping)
            {
                Console.Write("\\");
                return true;
            }
            else
            {
                Console.Write("_");
                return false;
            }
        }
        public void UnDraw()
        {
            ConsoleColor saveColor = this.fColor;
            ConsoleColor saveBColor = this.bColor;
            char saveChr = chr;
            this.fColor = 0;
            this.chr = ' ';
            this.bColor = ConsoleColor.Black;
            this.Draw();
            this.fColor = saveColor;
            this.chr = saveChr;
            this.bColor = saveBColor;
        }
        public void Jump()
        {
            if (this.y >= 3)
                for (int i = 0; i < 2; i++)
                {
                    this.UnDraw();
                    this.y--;
                    this.Draw();
                }
        }
        public void Fall()
        {
            this.UnDraw();
            this.y++;
            this.Draw();
        }


        public bool Input(bool jumping, int timer, int timeout, Player flappy)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey().Key;
                if (key == ConsoleKey.Spacebar && !jumping)
                {
                    flappy.Jump();
                    return true;
                }
            }
            else if (timer >= timeout)
            {
                flappy.Fall();
                return false;
            }
            else if (timer >= timeout / 1.1)
                return false;
            return jumping;
        }

        public bool HitCheck(Pipe pipe)
        {
            for (int i = 0; i < 5; i++)
                if (this.x + i >= pipe.GetX() && this.x + i <= pipe.GetX() + pipe.GetWidth() && this.y >= pipe.GetY() && this.y <= pipe.GetHeight() && pipe.Kind == PipeKind.top)
                    return true;
                else if (pipe.Kind == PipeKind.bottom && this.x + i >= pipe.GetX() && this.x + i <= pipe.GetX() + pipe.GetWidth() && this.y <= pipe.GetY() && this.y >= pipe.GetY() - pipe.GetHeight())
                    return true;
            if (this.x + 2 >= pipe.GetX() && this.x + 2 <= pipe.GetX() + pipe.GetWidth() && this.y - 1 >= pipe.GetY() && this.y - 1 <= pipe.GetHeight() && pipe.Kind == PipeKind.top)
                return true;
            else if (pipe.Kind == PipeKind.bottom && this.x + 2 >= pipe.GetX() && this.x + 2 <= pipe.GetX() + pipe.GetWidth() && this.y - 1 <= pipe.GetY() && this.y - 1 >= pipe.GetY() - pipe.GetHeight())
                return true;

            if (this.y == 29)
                return true;

            
            return false;
        }
        public void Score(Pipe pipe)
        {
            if ((pipe.Kind == PipeKind.bottom && this.x + 4 >= pipe.GetX() && this.x + 4 <= pipe.GetX() + pipe.GetWidth()) || (this.x + 4 >= pipe.GetX() && this.x + 4 <= pipe.GetX() + pipe.GetWidth() && pipe.Kind == PipeKind.top))
                this.score++;
        }
        
        public bool Win(int bestScore)
        {
            TRect WinRect = new TRect(0, 0, 119, 29, true, ConsoleColor.Green);
            WinRect.DrawRect();
            Console.SetCursorPosition(54, 14);
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.Write("YOU WON");
            Console.SetCursorPosition(57 - (13 - this.score.ToString().Length) / 2, 15);
            Console.Write("Final Score: {0}", this.score);
            Console.SetCursorPosition(57 - (15 - bestScore.ToString().Length) / 2, 16);
            Console.Write("Highest Score: {0}", bestScore);
            Console.SetCursorPosition(49, 18);
            Console.Write("Press R to restart", this.score);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Green;

            return this.RestartCheck(WinRect);
        }
        public bool Lose(int bestScore)
        {
            TRect LoseRect = new TRect(0, 0, 119, 29, true, ConsoleColor.Red);
            LoseRect.DrawRect();
            Console.SetCursorPosition(54, 14);
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.Write("YOU LOST");
            Console.SetCursorPosition(57 - (13 - this.score.ToString().Length) / 2, 15);
            Console.Write("Final Score: {0}", this.score);
            Console.SetCursorPosition(57 - (15 - bestScore.ToString().Length) / 2, 16);
            Console.Write("Highest Score: {0}", bestScore);
            Console.SetCursorPosition(49, 18);
            Console.Write("Press R to restart", this.score);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Red;

            return this.RestartCheck(LoseRect);
        }
        private bool RestartCheck(TRect rect)
        {
                ConsoleKey key = ConsoleKey.Spacebar;
                while (key == ConsoleKey.Spacebar)
                {
                    key = Console.ReadKey().Key;
                    if (key == ConsoleKey.R)
                    {
                        rect.SetFColor(ConsoleColor.Black);
                        rect.DrawRect();

                        return false;
                    }
                }
                return true;


            }
        }
    }

