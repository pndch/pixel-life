using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;
using static Raylib_cs.Raylib;

partial class Program
{
    public static partial void Draw()
    {
        mash = new int[g.width / g.size, g.height / g.size, 2];

        Bot.Init(0);
        InitFood();
        a.restart();

        InitWindow(g.width, g.height, "pixel_life");
        SetTargetFPS(g.speed);

        while (WindowShouldClose() == false && g.Sflag == false)
        {

            if (g.Pflag == false)
            {
                if (Bot.countAlive <= 0)
                {
                    mash = new int[g.width / g.size, g.height / g.size, 2];
                    Bot.Init(1);
                    InitFood();
                    if (a.Aflag == true) { a.end(); }
                }

                for (int i = 0; i < Bot.countAll; i++)
                {
                    if (Bot.bots[i].alive) { Bot.bots[i].Move(); }
                }

                if (a.Aflag == true) { a.timer++; }
            }

            //draw
            if (g.Dflag == true)
            {
                BeginDrawing();
                ClearBackground(Raylib_cs.Color.Black);
                if (g.Pflag == false)
                {
                    if (g.Pflag == false && g.FPSflag == true) { DrawFPS(10, 10); }
                    for (int i = 0; i < g.width / g.size; i++)
                    {
                        for (int j = 0; j < g.height / g.size; j++)
                        {
                            switch (mash[i, j, 0])
                            {
                                case 1:
                                    DrawRectangle(Bot.bots[mash[i, j, 1]].x * g.size, Bot.bots[mash[i, j, 1]].y * g.size, g.size, g.size, Bot.bots[mash[i, j, 1]].clr);
                                    break;
                                case 2:
                                    DrawRectangle(i * g.size, j * g.size, g.size, g.size, new Raylib_cs.Color(15, 200, 0, 120));
                                    break;
                            }
                        }
                    }
                }
                EndDrawing();
            }
        }
        if (WindowShouldClose() == true) { endflag = true; }
        CloseWindow();
    }

}
