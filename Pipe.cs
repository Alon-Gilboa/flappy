using System;

namespace flappy_bird
{
    enum PipeKind { top,bottom}
    class Pipe
    {
        private int x;
        private int y;
        private int width;
        private int height;
        private ConsoleColor fColor;
        private PipeKind kind;
        public Pipe(TRect rect, PipeKind kind)
        {
            this.y = rect.GetY();
            this.x = rect.GetX();
            this.width = rect.GetWidth();
            this.height = rect.GetHeight();
            this.fColor = rect.GetFColor();
            this.kind = kind;
        }


        public  PipeKind Kind
        {   
            get { return this.kind; }
            set { this.kind = value; }
        }


        public void DrawHorizLine(int x, int y, ConsoleColor color, int len)
        {
            Console.ForegroundColor = color;
            for (int i = 0; i < len; i++)
            {
                Console.SetCursorPosition(x, y);
                Console.Write('█');
                x++;
            }
        }
        public void DrawVertLine(int x, int y, ConsoleColor color, int len)
        {
            Console.ForegroundColor = color;
            for (int i = 0; i < len; i++)
            {
                Console.SetCursorPosition(x, y);
                Console.Write('█');
                y++;
            }
        }
        public void DrawPipe()
        {
            if(this.kind == PipeKind.top)
            {
                for (int i = 0; i < this.height; i++)
                {
                    DrawHorizLine(this.x, this.y + i, this.fColor, this.width);
                }
            }
            else
            {
                for (int i = 0; i < this.height; i++)
                {
                    DrawHorizLine(this.x, this.y - i, this.fColor, this.width);
                }
            }
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Black;
        }
        public void UnDraw()
        {            
            ConsoleColor save = this.fColor;
            this.fColor = ConsoleColor.Black;
            this.DrawPipe();
            this.fColor = save;
        }
        public int GetX() { return this.x; }
        public void SetX(int x) { this.x = x; }
        public int GetY() { return this.y; }
        public void SetHeight(int height) { this.height = height; }
        public int GetHeight() { return this.height; }
        public int GetWidth() { return this.width; }
        public void SetWidth(int width) { this.width = width; }



        public void MovePipes(Pipe pipe)
        {
            this.UnDraw();
            pipe.UnDraw();
            this.SetX(this.GetX() - 4);
            pipe.SetX(pipe.GetX() - 4);

            this.DrawPipe();

            pipe.DrawPipe();

        }
        public bool GoBack()
        {
            if (this.x == 6)
            {
                this.UnDraw();
                this.x = 114;
                return true;
            }
            return false;
        }
        public bool IsSpawn()
        {
            return this.GetX() == 86;
        }

        public void ChangeSize(Pipe pipe)
        {
            Random rnd2 = new Random();
            int num = rnd2.Next(1, 15);
            this.SetHeight(20 - num - 4);
            pipe.SetHeight(num);
        }

        public static void DrawPipesCheck(int cnt, Pipe pipe, Pipe pipe2, Pipe pipe3, Pipe pipe4, Pipe pipe5, Pipe pipe6, Pipe pipe7, Pipe pipe8)
        {
            if (cnt == 1)
            {
                pipe.DrawPipe();
                pipe2.DrawPipe();
            }
            if (cnt == 2)
            {
                pipe3.DrawPipe();
                pipe4.DrawPipe();
            }
            if (cnt == 3)
            {
                pipe5.DrawPipe();
                pipe6.DrawPipe();
            }
            if (cnt == 4)
            {
                pipe7.DrawPipe();
                pipe8.DrawPipe();
            }
        }
        public static void MovePipesCheck(int cnt, Pipe pipe, Pipe pipe2, Pipe pipe3, Pipe pipe4, Pipe pipe5, Pipe pipe6, Pipe pipe7, Pipe pipe8)
        {
            if (cnt == 1)
            {
                pipe.MovePipes(pipe2);
            }
            if (cnt == 2)
            {
                pipe.MovePipes(pipe2);
                pipe3.MovePipes(pipe4);
            }
            if (cnt == 3)
            {
                pipe.MovePipes(pipe2);
                pipe3.MovePipes(pipe4);
                pipe5.MovePipes(pipe6);
            }
            if (cnt >= 4)
            {
                pipe.MovePipes(pipe2);
                pipe3.MovePipes(pipe4);
                pipe5.MovePipes(pipe6);
                pipe7.MovePipes(pipe8);
            }
        }

        public static void GoBackCheck(Pipe pipe, Pipe pipe2, Pipe pipe3, Pipe pipe4, Pipe pipe5, Pipe pipe6, Pipe pipe7, Pipe pipe8)
        {
            if (pipe.GoBack())
            {
                pipe2.GoBack();
                pipe.ChangeSize(pipe2);

            }
            if (pipe3.GoBack())
            {
                pipe4.GoBack();
                pipe3.ChangeSize(pipe4);

            }
            if (pipe5.GoBack())
            {
                pipe6.GoBack();
                pipe5.ChangeSize(pipe6);

            }
            if (pipe7.GoBack())
            {
                pipe8.GoBack();
                pipe7.ChangeSize(pipe8);
            }
        }
        public static int SpawnPipes(Pipe pipe, Pipe pipe2, Pipe pipe3, Pipe pipe4, Pipe pipe5, Pipe pipe6, Pipe pipe7, Pipe pipe8)
        {
            if (pipe.IsSpawn() || pipe2.IsSpawn() || pipe3.IsSpawn() || pipe4.IsSpawn() || pipe5.IsSpawn() || pipe6.IsSpawn() || pipe7.IsSpawn() || pipe8.IsSpawn())
            {
                return 1;
            }
            return 0;
        }
    }
}
