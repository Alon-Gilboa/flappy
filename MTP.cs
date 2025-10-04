using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace flappy_bird
{
    class MTP
    {
        private int x;
        private int y;
        private char chr;
        private ConsoleColor fColor;
        public enum direction { up, upRight, upLeft, right, downRight, downLeft, left, down }
        private direction direc;
        private int speed;
        private ConsoleColor bColor;
        private const int MAX_X = 119;
        private const int MAX_Y = 29;
        public MTP(int x, int y, char chr, ConsoleColor fColor, int speed, ConsoleColor bColor, direction direc)
        {
            this.x = x;
            this.y = y;
            this.chr = chr;
            this.fColor = fColor;
            this.speed = speed;
            this.bColor = bColor;
            this.direc = direc;
        }
        public int GetX()
        {
            return this.x;
        }
        public int GetY()
        {
            return this.y;
        }
        public void Draw()
        {
            Console.SetCursorPosition(this.x, this.y);
            Console.ForegroundColor = this.fColor;
            Console.BackgroundColor = this.bColor;
            Console.Write(this.chr);
        }
        
        public void SetChr(char chr)
        {
            this.chr = chr;
        }
        public void SetFColor(ConsoleColor fColor)
        {
            this.fColor = fColor;
        }
        public void SetBColor(ConsoleColor bColor)
        {
            this.bColor = bColor;
        }
        public void SetDirection(direction direc)
        {
            this.direc = direc;
        }
        public void SetSpeed(int speed)
        {
            this.speed = speed;
        }
        public char GetChr()
        {
            return this.chr;
        }
        public ConsoleColor GetFColor()
        {
            return this.fColor;
        }
        public ConsoleColor GetBColor()
        {
            return this.bColor;
        }
        public direction GetDirection()
        {
            return this.direc;
        }
        public int GetSpeed()
        {
            return this.speed;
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
        public void MoveUp()
        {
            if (this.y - this.speed >= 0)
            {
                this.UnDraw();
                this.y--;
                this.Draw();
            }
        }
        public void MoveDown()
        {
            if (this.y + this.speed <= MAX_Y)
            {
                this.UnDraw();
                this.y++;
                this.Draw();
            }
        }
        public void MoveRight()
        {
            if (this.x + this.speed <= MAX_X)
            {
                this.UnDraw();
                this.x++;
                this.Draw();
            }
        }
        public void MoveLeft()
        {
            if (this.x - this.speed >= 0)
            {
                this.UnDraw();
                this.x--;
                this.Draw();
            }
        }
        public void MoveUpRight()
        {
            this.MoveUp();
            this.MoveRight();
        }
        public void MoveUpLeft()
        {
            this.MoveUp();
            this.MoveLeft();
        }
        public void MoveDownRight()
        {
            this.MoveDown();
            this.MoveRight();
        }
        public void MoveDownLeft()
        {
            this.MoveDown();
            this.MoveLeft();
        }
        public void Move() // (MoveOneStep)
        {
            for (int i = 0; i < this.speed; i ++)
            {
                if (this.direc == (direction)0)
                    this.MoveUp();
                if (this.direc == (direction)1)
                    this.MoveUpRight();
                if (this.direc == (direction)2)
                    this.MoveUpLeft();
                if (this.direc == (direction)3)
                    this.MoveRight();
                if (this.direc == (direction)4)
                    this.MoveDownRight();
                if (this.direc == (direction)5)
                    this.MoveDownLeft();
                if (this.direc == (direction)6)
                    this.MoveLeft();
                if (this.direc == (direction)7)
                    this.MoveDown();
            }
            this.HitCheck();
            
        }
        public void HitCheck()
        {
            if (this.y == 0)
                this.Hit(0);
            else if (this.y == MAX_Y)
                this.Hit(2);
            if (this.x == MAX_X)
                this.Hit(1);
            if (this.x == 0)
                this.Hit(3);
        }
        public bool Touch(MTP p)
        {
            if (p.x == this.x && this.y == p.y)
                return true;
            return false;
        }
        public void Hit(int wall)
        {
            if (wall == 0)
            {
                this.direc += 3;
                return;
            }
            if (wall == 2)
            {

                this.direc -= 3;
                return;
            }
            if (wall == 1)
            {
                this.direc++;
                return;
            }
            if (wall == 3)
            {
                this.direc--;
                return;

            }

        }
    }
}