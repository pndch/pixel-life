using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

partial class Program
{ 
    public static partial void FirstIteration()
    {
        Map.Reset(); //mash = new int[g.width / g.size, g.height / g.size, 2];
        Bot.Init(0);
        Food.CreateFood(g.foodCount);
        a.restart();
    }
    public static partial void RegularIteration()
    {
        for (int i = 0; i < Bot.countAll; i++)
        {
            if (Bot.bots[i].alive) { Bot.bots[i].Move(); }
        }
    }
    public static partial void LastIteration() //when all bots died
    {
        Map.Reset();
        Bot.Init(1);
        Food.CreateFood(g.foodCount);
    }
}
