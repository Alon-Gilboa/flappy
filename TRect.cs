using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace flappy_bird
{
    class TRect
    {
        private int x;
        private int y;
        private int width;
        private int height;
        private ConsoleColor fColor;
        private bool isFull;

        public TRect(int x, int y, int width, int height, bool isFull = true, ConsoleColor fColor = ConsoleColor.White)
        {
            this.y = y;
            this.x = x;
            this.width = width;
            this.height = height;
            this.isFull = isFull;
            this.fColor = fColor;
        }
        
        private void DrawHorizLine(int x, int y, ConsoleColor color, int len)
        {
            Console.ForegroundColor = color;
            for (int i = 0; i < len; i++)
            {
                Console.SetCursorPosition(x, y);
                Console.Write('█');
                x++;
            }
        }
        private void DrawVertLine(int x, int y, ConsoleColor color, int len)
        {
            Console.ForegroundColor = color;
            for (int i = 0; i < len; i++)
            {
                Console.SetCursorPosition(x, y);
                Console.Write('█');
                y++;
            }
        }
        public void DrawRect()
        {
            DrawHorizLine(this.x, this.y, this.fColor, this.width);
            DrawVertLine(this.x, this.y, this.fColor, this.height);

            DrawHorizLine(this.x, this.y + this.height, this.fColor, this.width + 1);

            DrawVertLine(this.x + this.width, this.y, this.fColor, this.height);
            if (this.isFull)
            {
                for (int i = 1; i < this.height; i++)
                {
                    DrawHorizLine(this.x, this.y+ i, this.fColor, this.width);
                }
                
            }
            
                

            
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Black;
        }
        public void DrawRectU()
        {
           
            if (this.isFull)
            {
                for (int i = 1; i < this.height; i++)
                {
                    DrawHorizLine(this.x, this.y - i, this.fColor, this.width);
                }

            }
            
            
                DrawHorizLine(this.x, this.y, this.fColor, this.width);
                DrawVertLine(this.x, this.y-this.height, this.fColor, this.height);

                DrawHorizLine(this.x, this.y - this.height, this.fColor, this.width + 1);

                DrawVertLine(this.x + this.width, this.y-this.height, this.fColor, this.height);
            
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Black;
        }
        public void UnDraw()
        {
            ConsoleColor save = this.fColor;
            this.fColor = ConsoleColor.Black;
            this.DrawRect();
            this.fColor = save;
        }
        public void UnDrawU()
        {
            ConsoleColor save = this.fColor;
            this.fColor = ConsoleColor.Black;
            this.DrawRectU();
            this.fColor = save;
        }

        public int GetX() { return this.x; }
        public int GetY() { return this.y; }
        public int GetWidth() { return this.width; }
        public int GetHeight() { return this.height; }
        public bool GetIsFull() { return this.isFull; }
        public void SetIsFull(bool isFull) { this.isFull = isFull; }
        public void SetWidth(int width) { this.width = width; }
        public void SetHeight(int height) { this.height = height; }
        public ConsoleColor GetFColor() { return this.fColor; }
        public void SetFColor(ConsoleColor fColor) { this.fColor = fColor; }
        public void SetX(int x) { this.x = x; }
        public void SetY(int y) { this.y = y; }
        public int GetArea() { return this.width * this.height; }
        public int GetParimeter() { return this.width * 2 + this.height * 2; }
        public double GetDiagonal() { return (Math.Sqrt((Math.Pow(this.width, 2) + Math.Pow(this.height, 2)))); }
        public override string ToString()
        {
            return "X: " + this.x + " Y: " + this.y + " Width: " + this.width + " Height: " + this.height + " Color: " + this.fColor + " Full: " + this.isFull;
        }
    }
}
