using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


partial class Program
{
    public static partial void InitFood()
    {
        Random rnd = new Random();
        int i = 0;
        int tmpx, tmpy;

        while (i < g.foodCount)
        {
            tmpx = rnd.Next(g.width / g.size);
            tmpy = rnd.Next(g.height / g.size);

            if (mash[tmpx, tmpy, 0] == 0) { mash[tmpx, tmpy, 0] = 2; i++; }
        }
    }
}
