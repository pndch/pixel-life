using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
     public partial void Move()
    {
        if (alive == true)
        {
            if ((g.dupe == true) && (hp >= g.dupeHP * 2) && (countAll < g.maximumBotCount)) { Dupe(this.x, this.y); return; }

            // ---next iteration preparetion---
            int tmpid = Program.mash[x, y, 1]; int tmpx = x; int tmpy = y;
            Program.mash[x, y, 0] = 0; Program.mash[x, y, 1] = 0;
            hp--;

            // ---dead check---
            if (hp <= 0)
            {
                alive = false;
                countAlive -= 1;
                if (countAlive < g.botTransferCount) { Save(countAlive); }
                Program.mash[x, y, 0] = 0; Program.mash[x, y, 1] = 0;
                return;
            }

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

            switch (Program.mash[x, y, 0])
            {
                case 1:
                    x = tmpx; y = tmpy;
                    break;
                case 2:
                    while (true)
                    {
                        int tmpfx = rnd.Next(g.maxX);
                        int tmpfy = rnd.Next(g.maxY);

                        if (Program.mash[tmpfx, tmpfy, 0] == 0) { Program.mash[tmpfx, tmpfy, 0] = 2; break; }
                    }
                    hp += g.foodEff;
                    break;
            }
            Program.mash[x, y, 0] = 1; Program.mash[x, y, 1] = tmpid;
        }
    }
}

