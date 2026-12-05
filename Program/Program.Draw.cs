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
        FirstIteration();

        InitWindow(g.width, g.height, "pixel_life");
        SetTargetFPS(g.speed);

        while (WindowShouldClose() == false && g.Sflag == false)
        {

            if (g.Pflag == false)
            {
                if (Bot.countAlive <= 0)
                {
                    LastIteration();
                    if (a.Aflag == true) { a.end(); }
                }
                RegularIteration();
                if (a.Aflag == true) { a.timer++; }
            }

            //draw
            if (g.Dflag == true)
            {
                BeginDrawing();
                ClearBackground(Raylib_cs.Color.Black);
                if (!g.Pflag)
                {
                    if (g.FPSflag) { DrawFPS(10, 10); }
                    for (int i = 0; i < Map.sizeX; i++)
                    {
                        for (int j = 0; j < Map.sizeY; j++)
                        {
                            Object? obj = Map.ReturnObject(i, j);
                            if (obj != null)
                            {
                                DrawRectangle(i * g.size, j * g.size, g.size, g.size, obj.color);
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
