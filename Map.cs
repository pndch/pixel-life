using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

public static class Map
{
    public const int sizeX = g.width / g.size;
    public const int sizeY = g.height / g.size;
    private static Object?[,] map = new Object?[sizeX, sizeY];
    private static Flavor?[,] flavorMap = new Flavor?[sizeX, sizeY];
    private static int[,] flavorCountMap = new int[sizeX, sizeY];

    public static void Reset()
    {
        map = new Object?[sizeX, sizeY];
        flavorMap = new Flavor?[sizeX, sizeY];
        flavorCountMap = new int[sizeX, sizeY];
    }
    public static void DeleteObject(int x, int y)
    {
        map[x, y] = null;
    }
    public static void AddObject(int x, int y, Object obj)
    {
        if (!IsObject(x, y))
        {
            map[x, y] = obj;
            obj.x = x;
            obj.y = y;
        }
    }
    public static int GetFlavorCount(int x, int y)
    {
        return flavorCountMap[x, y];
    }
    public static void AddFlavor(int x, int y, Flavor obj)
    {
        flavorMap[x, y] = obj;
        obj.x = x;
        obj.y = y;
        flavorCountMap[x, y] += 1;
    }
    public static void DeleteFlavor(int x, int y)
    {
        if (flavorCountMap[x, y] == 1)
        {
            flavorMap[x, y] = null;
        }
        flavorCountMap[x, y] -= 1;
    }
    public static void MoveObject(int oldX, int oldY, int newX, int newY)
    {
        if (IsObject(oldX, oldY) && !IsObject(newX, newY))
        {
            map[newX, newY] = map[oldX, oldY];
            map[oldX, oldY] = null;
            map[newX, newY].x = newX;
            map[newX, newY].y = newY;
        }
    }
    public static Object? ReturnObject(int x, int y)
    {
        if (map[x, y] == null)
        {
            if (flavorMap[x, y] != null)
            {
                return flavorMap[x, y];
            }
        }
        return map[x, y];
    }
    public static bool IsObject(int x, int y, Object? obj = null)
    {
        if (obj == null)
        {
            if (map[x, y] != null)
            {
                return true;
            }
        }
        else
        {
            if (map[x, y] == obj)
            {
                return true;
            }
        }
        return false;
    }

}

