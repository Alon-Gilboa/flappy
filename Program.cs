using System;
using System.Runtime.CompilerServices;
using System.Threading;
namespace flappy_bird
{
    class Program
    {
        static void Main(string[] args)
        {
            Game();
        }

        static void Game()
        {
            Console.CursorVisible = false;
            Random rnd = new Random();
            Console.SetWindowSize(120, 30);
            Console.Clear();
            int rnd1 = rnd.Next(5, 15), rnd2 = rnd.Next(5, 15), rnd3 = rnd.Next(5, 15), rnd4 = rnd.Next(5, 15);
            TRect rect = new TRect(114, 0, 5, 20 - rnd1 - 4, true, ConsoleColor.Green);
            TRect rect2 = new TRect(114, 29, 5, rnd1, true, ConsoleColor.Green);

            TRect rect3 = new TRect(114, 0, 5, 20 - rnd2 - 4, true, ConsoleColor.Green);
            TRect rect4 = new TRect(114, 29, 5, rnd2, true, ConsoleColor.Green);

            TRect rect5 = new TRect(114, 0, 5, 20 - rnd3 - 4, true, ConsoleColor.Green);
            TRect rect6 = new TRect(114, 29, 5, rnd3, true, ConsoleColor.Green);

            TRect rect7 = new TRect(114, 0, 5, 20 - rnd4 - 4, true, ConsoleColor.Green);
            TRect rect8 = new TRect(114, 29, 5, rnd4, true, ConsoleColor.Green);

            MTP point = new MTP(16, 15, '█', ConsoleColor.White, 0, ConsoleColor.Black, MTP.direction.up);
            Player flappy = new Player(point);

            Pipe pipe = new Pipe(rect, PipeKind.top);
            Pipe pipe2 = new Pipe(rect2, PipeKind.bottom);
            Pipe pipe3 = new Pipe(rect3, PipeKind.top);
            Pipe pipe4 = new Pipe(rect4, PipeKind.bottom);
            Pipe pipe5 = new Pipe(rect5, PipeKind.top);
            Pipe pipe6 = new Pipe(rect6, PipeKind.bottom);
            Pipe pipe7 = new Pipe(rect7, PipeKind.top);
            Pipe pipe8 = new Pipe(rect8, PipeKind.bottom);
            flappy.Draw();

            bool jumping = false, flopping = false;
            int cnt = 1, timer = 1, timeout = 8500, bestScore = int.MinValue;
            bool stop = false;
            while (!stop)
            {
                timer++;
                jumping = flappy.Input(jumping, timer, timeout, flappy);
                if (timer >= timeout)
                {
                    Pipe.DrawPipesCheck(cnt, pipe, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8);
                    Pipe.MovePipesCheck(cnt, pipe, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8);
                    Pipe.GoBackCheck(pipe, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8);
                    cnt += Pipe.SpawnPipes(pipe, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8);
                    flopping = flappy.Flop(flopping);
                    timer = 1;

                    if (flappy.GetScore() > bestScore)
                        bestScore = flappy.GetScore();

                    Console.SetCursorPosition(59, 0);
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    Console.Write("SCORE: " + flappy.GetScore());
                    Console.BackgroundColor = ConsoleColor.Black;
                    if (flappy.HitCheck(pipe8) || flappy.HitCheck(pipe7) || flappy.HitCheck(pipe6) || flappy.HitCheck(pipe5) || flappy.HitCheck(pipe4) || flappy.HitCheck(pipe3) || flappy.HitCheck(pipe2) || flappy.HitCheck(pipe))
                    {
                        stop = flappy.Lose(bestScore);
                        if (!stop)
                        {
                            bool restarted = Restart(flappy, pipe, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8);
                            if (restarted)
                            {
                                flappy.SetScore(0);
                                cnt = 1;
                            }
                        }
                    }
                    else
                    {
                        flappy.Score(pipe);
                        flappy.Score(pipe3);
                        flappy.Score(pipe5);
                        flappy.Score(pipe7);
                    }
                    if (flappy.GetScore() == 25)
                    {
                        bestScore = 25;
                        stop = flappy.Win(bestScore);
                        if (!stop)
                        {
                            bool restarted = Restart(flappy, pipe, pipe2, pipe3, pipe4, pipe5, pipe6, pipe7, pipe8);
                            if (restarted)
                            {
                                flappy.SetScore(0);
                                cnt = 1;
                            }
                        }
                    }
                }
            }
        }
        public static bool Restart(Player flappy, Pipe pipe, Pipe pipe2, Pipe pipe3, Pipe pipe4, Pipe pipe5, Pipe pipe6, Pipe pipe7, Pipe pipe8)
        {
            flappy.SetX(16);
            flappy.SetY(15);
            pipe.SetX(114);
            pipe2.SetX(114);
            pipe3.SetX(114);
            pipe4.SetX(114);
            pipe5.SetX(114);
            pipe6.SetX(114);
            pipe7.SetX(114);
            pipe8.SetX(114);
            return true;
        }

        public static void MoveMTP(MTP mtp)
        {
            Random rnd = new Random();
            mtp.UnDraw();
            RndMove(mtp, rnd.Next(1, 11), rnd.Next(0, 8));
            mtp.Draw();
        }
        public static void RndMove(MTP p, int num, int num2)
        {
            
            if (num == 2)
            {
                p.SetDirection((MTP.direction)num2);
                p.Move();
            }   
        }

        public static void ClassMTP()
        {
            Random rnd = new Random();
            MTP mtp1 = new MTP(1, 1, '?', ConsoleColor.DarkMagenta, 1, ConsoleColor.Gray, MTP.direction.up);
            MTP mtp2 = new MTP(10, 10, '!', ConsoleColor.Yellow, 2, ConsoleColor.Red, MTP.direction.downRight);
            MTP mtp3 = new MTP(40, 12, '*', ConsoleColor.DarkRed, 3, ConsoleColor.Cyan, MTP.direction.upLeft);
            MTP mtp4 = new MTP(50, 2, 'A', ConsoleColor.Red, 4, ConsoleColor.Yellow, MTP.direction.downLeft);
            MTP mtp5 = new MTP(30, 12, '/', ConsoleColor.White, 5, ConsoleColor.Blue, MTP.direction.left);
            bool cont = true;
            while (cont)
            {
                mtp1.Move();
                mtp2.Move();
                mtp5.Move();
                mtp4.Move();
                RndMove(mtp1, rnd.Next(1,11),rnd.Next(0,8));
                RndMove(mtp2, rnd.Next(1, 11), rnd.Next(0, 8));
                RndMove(mtp4, rnd.Next(1, 11), rnd.Next(0, 8));
                RndMove(mtp5, rnd.Next(1, 11), rnd.Next(0, 8));
                if (Console.KeyAvailable)
                {
                    //// check if keyboard hitted
                    mtp3.UnDraw();
                    ConsoleKeyInfo k = Console.ReadKey();
                    if (k.Key == ConsoleKey.UpArrow)
                        mtp3.MoveUp();
                    else if (k.Key == ConsoleKey.DownArrow)
                        mtp3.MoveDown();
                    else if (k.Key == ConsoleKey.LeftArrow)
                        mtp3.MoveLeft();
                    else if (k.Key == ConsoleKey.RightArrow)
                        mtp3.MoveRight();
                    else if (k.Key == ConsoleKey.Escape)
                        cont = false;
                    mtp3.Draw();
                }
                Beep(mtp3, mtp2);
                Beep(mtp3, mtp1);
                Beep(mtp3, mtp4);
                Beep(mtp3, mtp5);
                Thread.Sleep(50);   //need to add using System.Threading.Tasks;

            }
        }
        static void DVD()
        {
            MTP p = new MTP(1, 1,'█', ConsoleColor.Red, 1, ConsoleColor.Black, MTP.direction.downRight);
            while (true)
            {
                p.Move();
                Thread.Sleep(100);
            }
        }
        public static void Beep(MTP mtp3, MTP mtp)
        {
            if (mtp3.Touch(mtp))
                Console.Beep();
        }
    }
}

