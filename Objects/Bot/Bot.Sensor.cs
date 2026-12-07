using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    private partial int[] Sensor()
    {
        int[] sensOutput = new int[g.thingCount * g.sensorCount];

        
            x = (x + Map.sizeX) % Map.sizeX;
            y = (y + Map.sizeY) % Map.sizeY;
        
        // первые 8 соседних клеток
        for (int i = 0; i < 8; i++)
        {
            var (cx, cy) = NormalizeXY(x + mvm[i, 0], y + mvm[i, 1]);

            int thingIdx = Map.ReturnObject(cx, cy) switch
            {
                Bot => 0,
                Food => 1,
                _ => -1
            };

            if (thingIdx >= 0 && thingIdx < g.thingCount)
            {
                sensOutput[i * g.thingCount + thingIdx] = 1;
            }
        }

        // следующие 4 сектора по 3 клетки 
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int mvmIdx = 8 + i * 3 + j;
                var (cx, cy) = NormalizeXY(x + mvm[mvmIdx, 0], y + mvm[mvmIdx, 1]);

                int thingIdx = Map.ReturnObject(cx, cy) switch
                {
                    Bot => 0,
                    Food => 1,
                    _ => -1
                };

                if (thingIdx >= 0 && thingIdx < g.thingCount)
                {
                    int index = 8 * g.thingCount + i * g.thingCount + thingIdx;
                    sensOutput[index] = 1;
                }
            }
        }

        return sensOutput;
    }
}
