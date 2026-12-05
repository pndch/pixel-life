using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Food : Object
{
    public Food()
    {
        color = new Raylib_cs.Color(15, 200, 0, 255);
    }
    public static void CreateFood(int count)
    {
        Random rnd = new Random();
        int x, y;

        for (int i = 0; i<count; i++)
        {
            x = rnd.Next(Map.sizeX);
            y = rnd.Next(Map.sizeY);
            Map.AddObject(x, y, new Food());
        }
    }
}

