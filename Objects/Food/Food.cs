using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public partial class Food : Object
{
    private static int flavorRange = 5;
    private List<Flavor> flavorList = new();
    
    public Food()
    {
        color = new Raylib_cs.Color(15, 200, 0, 255);
    }

    public static partial void CreateFood(int count);
    private partial void CreateFlavor(int r);
    public partial void EatFood();

}

