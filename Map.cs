using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class Map
{
    public static int sizeX = g.width / g.size;
    public static int sizeY = g.height / g.size;
    private static int[,,] map = new int[sizeX, sizeY, 2];

    public static void Reset()
    {
        map = new int[sizeX, sizeY, 2];
    }
}

