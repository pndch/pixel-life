using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    private partial float[] Sensor()
    {
        float[] sensOutput = new float[g.thingCount * g.sensorCount];

        (x, y) = NormalizeXY(x, y);

        // первые 8 соседних клеток
        for (int i = 0; i < 8; i++)
        {
            var (cx, cy) = NormalizeXY(x + mvm[i, 0], y + mvm[i, 1]);

            switch (Map.ReturnObject(cx, cy))
            {
                case Bot:
                    sensOutput[i * g.thingCount + 0] = 1f;
                    break;
                case Food:
                    sensOutput[i * g.thingCount + 1] = 1f;
                    break;
                case Flavor fl:
                    if (fl.power > sensOutput[i * g.thingCount + 2])
                    {
                        sensOutput[i * g.thingCount + 2] = fl.power;
                    }
                    break;
            }
        }

        // следующие 4 сектора по 3 клетки 
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int mvmIdx = 8 + i * 3 + j;
                var (cx, cy) = NormalizeXY(x + mvm[mvmIdx, 0], y + mvm[mvmIdx, 1]);

                int index = 8 * g.thingCount + i * g.thingCount;

                switch (Map.ReturnObject(cx, cy))
                {
                    case Bot:
                        sensOutput[index + 0] = 1f;
                        break;
                    case Food:
                        sensOutput[index + 1] = 1f;
                        break;
                    case Flavor fl:
                        if (fl.power > sensOutput[index + 2])
                        {
                            sensOutput[index + 2] = fl.power;
                        }
                        break;
                }
            }
        }

        return sensOutput;
    }
}