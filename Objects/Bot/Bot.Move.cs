using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

public partial class Bot : Object
{
     public partial void Move()
    {
        if (!alive)
        {
            return;   
        }
        if (g.dupe && (hp >= g.dupeHP * 2) && (countAll < g.maximumBotCount))
        {
            Dupe(this.x, this.y);
            return;
        }

        // ---next iteration preparetion---
        int tmpx = x;
        int tmpy = y;
        hp--;

        // ---dead check---
        if (hp <= 0)
        {
            alive = false;
            countAlive -= 1;
            if (countAlive < g.botTransferCount)
            {
                Save(countAlive);
            }
            Map.DeleteObject(tmpx, tmpy);
            return;
        }

        Map.DeleteObject(tmpx, tmpy);

        switch (Think())
        {
            case -1:
                x = x + rnd.Next(3) - 1;
                y = y + rnd.Next(3) - 1;
                //y--;
                break;
            case 0:
                y--;
                break;
            case 1:
                y++;
                break;
            case 2:
                x--;
                break;
            case 3:
                x++;
                break;
            case 4:
                x--;
                y--;
                break;
            case 5:
                x++;
                y--;
                break;
            case 6:
                x--;
                y++;
                break;
            case 7:
                x++;
                y++;
                break;
        }

        // ---invalid position check---
        x = (x + g.maxX) % g.maxX;
        y = (y + g.maxY) % g.maxY;

        switch (Map.ReturnObject(x, y))
        {
            case Bot:
                x = tmpx; y = tmpy;
                break;
            case Food:
                while (true)
                {
                    int tmpfx = rnd.Next(g.maxX);
                    int tmpfy = rnd.Next(g.maxY);

                    if (Map.ReturnObject(tmpfx, tmpfy) == null)
                    {
                        Map.AddObject(tmpfx, tmpfy, new Food());
                        break;
                    }
                }
                hp += g.foodEff;
                break;

        }
        Map.AddObject(x, y, this);
    }
}

