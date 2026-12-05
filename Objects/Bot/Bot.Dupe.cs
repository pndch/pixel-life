using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    public partial void Dupe(int parentX, int parentY)
    {
        int id = countAll;      //id нового бота

        bots[id] = new Bot      //создаем нового бота
        {
            hp = g.dupeHP,
            x = parentX,
            y = parentY,
        };

        bool placeFound = false;
        for (int i = 0; i<8; i++)
        {
            if (!Map.IsObject(bots[id].x, bots[id].y)) { placeFound = true; break; } //if (Program.mash[bots[id].x, bots[id].y, 0] != 1) { placeFound = true; break; }
            else
            {
                switch (rnd.Next(4))
                {
                    case 0:
                        bots[id].x = x + 1;
                        bots[id].y = y + 1;
                        break;
                    case 1:
                        bots[id].x = x + 1;
                        bots[id].y = y - 1;
                        break;
                    case 2:
                        bots[id].x = x - 1;
                        bots[id].y = y + 1;
                        break;
                    case 3:
                        bots[id].x = x - 1;
                        bots[id].y = y - 1;
                        break;
                }

                bots[id].x = (bots[id].x + g.maxX) % g.maxX;
                bots[id].y = (bots[id].y + g.maxY) % g.maxY;
            }
        }

        if (!placeFound) { return; } // если не получится найти место рядом с родителем просто удалим ребенка

        if (Map.ReturnObject(bots[id].x, bots[id].y) is Food) { bots[id].hp += 30; }

        Map.AddObject(bots[id].x, bots[id].y, bots[id]); //Program.mash[bots[id].x, bots[id].y, 1] = id;

        int mutationCount = 0;
        int temp;

        for (int i = 0; i < g.eventsCount; i++)
        {
            for (int j = 0; j < g.thingCount * g.sensorCount; j++)
            {
                temp = rnd.Next(g.mutationFactor);
                if (temp == 0)
                {
                    mutationCount++;
                    temp = rnd.Next(2) * 2 - 1;
                    bots[id].dna[i, j] = dna[i, j] * (float)0.98 + (float)(g.mutationStep * temp);
                }
                else { bots[id].dna[i, j] = dna[i, j]; }
            }
        }
        for (int i = 0; i < 3; i++)
        {
            temp = rnd.Next(2) * 2 - 1;
            bots[id].rgb[i] = (byte)(Math.Abs(rgb[i] + temp * mutationCount) % 256);
        }

        bots[id].color = new Raylib_cs.Color(bots[id].rgb[0], bots[id].rgb[1], bots[id].rgb[2]);


        countAll += 1;
        countAlive += 1;
        hp -= g.dupeHP;

    }
}
