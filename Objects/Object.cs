using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Object
{
    protected static Random rnd = new Random();
    public int x;
    public int y;
    public Raylib_cs.Color color;
    protected static (int, int) NormalizeXY(int x, int y)
    {
        x = (x + Map.sizeX) % Map.sizeX;
        y = (y + Map.sizeY) % Map.sizeY;
        return (x, y);
    }
    protected static (int, int) RandomXY()
    {
        int x = rnd.Next(Map.sizeX);
        int y = rnd.Next(Map.sizeY);
        return (x, y);
    }
}

