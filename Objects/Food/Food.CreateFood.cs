using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Food : Object
{
    public static partial void CreateFood(int count)
    {        
        int x, y;
        Food food;

        for (int i = 0; i < count; i++)
        {
            while (true)
            {
                (int dx, int dy) = RandomXY();

                food = new Food
                {
                    x = dx,
                    y = dy
                };

                if (!Map.IsObject(food.x, food.y))
                {
                    Map.AddObject(food.x, food.y, food);
                    food.CreateFlavor(flavorRange);
                    break;
                }
            }
        }
    }
}