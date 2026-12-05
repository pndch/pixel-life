using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    public static partial void Init(int x)
    {
        countAlive = 0;
        countAll = 0;

        if (x == 0) // first iteration only
        {
            for (int i = 0; i < g.botCount * 10; i++)
            {
                countAll += 1;
                countAlive += 1;

                while (true)
                {
                    bots[i] = new Bot();
                    if ( !Map.IsObject(bots[i].x, bots[i].y) )
                    {
                        Map.AddObject(bots[i].x, bots[i].y, bots[i]);
                        break;
                    }
                }
            }
        }
        else if (x == 1)
        {
            int temp;
            int mutationCount;
            int gnrSize = g.botCount / g.botTransferCount;
            for (int b = 0; b < g.botCount; b++)
            {
                byte gnr = (byte)(b / gnrSize);

                mutationCount = 0;
                countAll += 1;
                countAlive += 1;

                while (true)
                {
                    bots[b] = new Bot();
                    if ( !Map.IsObject(bots[b].x, bots[b].y) ) 
                    {
                        Map.AddObject(bots[b].x, bots[b].y, bots[b]);
                        break; 
                    }
                }

                for (int i = 0; i < g.eventsCount; i++)
                {
                    for (int j = 0; j < g.thingCount * g.sensorCount; j++)
                    {
                        temp = rnd.Next(g.mutationFactor);
                        if (temp == 0)
                        {
                            mutationCount++;
                            temp = rnd.Next(2) * 2 - 1;
                            bots[b].dna[i, j] = savedDna[gnr, i, j] * (float)0.98 + (float)(g.mutationStep * temp);
                        }
                        else { bots[b].dna[i, j] = savedDna[gnr, i, j]; }
                    }
                }

                for (int i = 0; i < 3; i++)
                {
                    temp = rnd.Next(2) * 2 - 1;
                    bots[b].rgb[i] = (byte)(Math.Abs(savedRgb[gnr, i] + temp * mutationCount) % 256);
                }

                bots[b].color = new Raylib_cs.Color(bots[b].rgb[0], bots[b].rgb[1], bots[b].rgb[2]);
            }
        }
    }

}
