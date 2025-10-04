using System;

namespace flappy_bird
{
    class Moves
    {
        public static void Fall(MTP p)
        {
            p.MoveDown();
        }
        public static void Jump(MTP p)
        {

            for (int i = 0; i < 2; i++)
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.Black;
                p.MoveUp();
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.Black;

            }

        }
        public static void MoveCnt(TRect rect, TRect rect1)
        {
            rect.UnDraw();
            rect1.UnDrawU();
            rect.SetX(rect.GetX() - 4);
            rect1.SetX(rect1.GetX() - 4);

            rect.DrawRect();

            rect1.DrawRectU();

        }
        public static bool GoBack(TRect rect)
        {
            if (rect.GetX() == 6)
            {
                rect.UnDraw();
                rect.SetX(114);
                return true;
            }
            return false;
        }
        public static int GoBackU(int num, TRect rect)
        {
            Random rnd = new Random();
            if (rect.GetX() == 6)
            {
                rect.UnDrawU();
                rect.SetX(114);
            }
            num = rnd.Next(5, 30);
            return num;
        }
        public static bool IsHalf(TRect rect)
        {
            return rect.GetX() == 86;
        }

        public static int WallLogic(int cnt, TRect rect, TRect rect2, TRect rect3, TRect rect4, TRect rect5, TRect rect6, TRect rect7, TRect rect8, int rnd1, int rnd2, int rnd3, int rnd4, MTP flappy)
        {
            if (cnt == 1)
            {
                rect.DrawRect();
                rect2.DrawRectU();
            }
            if (cnt == 2)
            {
                rect3.DrawRect();
                rect4.DrawRectU();
            }
            if (cnt == 3)
            {
                rect5.DrawRect();
                rect6.DrawRectU();
            }
            if (cnt == 4)
            {
                rect7.DrawRect();
                rect8.DrawRectU();
            }

            if (cnt == 1)
            {
                Moves.MoveCnt(rect, rect2);
            }
            if (cnt == 2)
            {
                Moves.MoveCnt(rect, rect2);
                Moves.MoveCnt(rect3, rect4);
            }
            if (cnt == 3)
            {
                Moves.MoveCnt(rect, rect2);
                Moves.MoveCnt(rect3, rect4);
                Moves.MoveCnt(rect5, rect6);
            }
            if (cnt >= 4)
            {
                Moves.MoveCnt(rect, rect2);
                Moves.MoveCnt(rect3, rect4);
                Moves.MoveCnt(rect5, rect6);
                Moves.MoveCnt(rect7, rect8);
            }

            if (Moves.GoBack(rect))
            {
                Moves.GoBack(rect);
                rnd1 = Moves.GoBackU(rnd1, rect2);
                rect.SetHeight(35 - rnd1 - 4);
                rect2.SetHeight(rnd1);
            }
            if (Moves.GoBack(rect3))
            {
                Moves.GoBack(rect3);
                rnd2 = Moves.GoBackU(rnd2, rect4);
                rect3.SetHeight(35 - rnd2 - 4);
                rect4.SetHeight(rnd2);
            }
            if (Moves.GoBack(rect5))
            {
                Moves.GoBack(rect5);
                rnd3 = Moves.GoBackU(rnd3, rect6);
                rect5.SetHeight(35 - rnd3 - 4);
                rect6.SetHeight(rnd3);
            }
            if (Moves.GoBack(rect7))
            {
                Moves.GoBack(rect7);
                rnd4 = Moves.GoBackU(rnd4, rect8);
                rect7.SetHeight(35 - rnd4 - 4);
                rect8.SetHeight(rnd4);
            }
            if (Moves.IsHalf(rect) || Moves.IsHalf(rect2) || Moves.IsHalf(rect3) || Moves.IsHalf(rect4) || Moves.IsHalf(rect5) || Moves.IsHalf(rect6) || Moves.IsHalf(rect7) || Moves.IsHalf(rect8))
            {
                return 1;
            }
            return 0;
        }
        public static bool FlappyLogic(bool jumping, int timer, int timeout, MTP flappy)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey().Key;


                if (key == ConsoleKey.Spacebar && !jumping)
                {
                    Moves.Jump(flappy);
                    return true;
                }
            }
            else if (timer >= timeout)
            {
                Moves.Fall(flappy);
                return false;
            }
            else if (timer >= timeout / 1.1)
                return false;
            return jumping;
        }

        public static bool HitCheck(MTP flappy, TRect rect, int rectKind)
        {
            if (flappy.GetX() >= rect.GetX() && flappy.GetX() <= rect.GetX() + rect.GetWidth() && flappy.GetY() >= rect.GetY() && flappy.GetY() <= rect.GetHeight() && rectKind == 0)
                return true;
            else if (rectKind == 1 && flappy.GetX() >= rect.GetX() && flappy.GetX() <= rect.GetX() + rect.GetWidth() && flappy.GetY() <= rect.GetY() && flappy.GetY() >= rect.GetY() - rect.GetHeight())
                return true;
            return false;
        }
        public static bool Lose()
        {
            TRect LoseRect = new TRect(0, 0, 119, 29, true, ConsoleColor.Red);
            LoseRect.DrawRect();
            return false;
        }
    }

}
