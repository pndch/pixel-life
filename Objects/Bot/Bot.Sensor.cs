using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    public partial void Sensor()
    {
        sensOutput = new int[g.thingCount * g.sensorCount];

        for (int i = 0; i < 8; i++) //заполнение первых 16 sensOutput тк там не может быть 2 вещи в одной клетке
        {
            if (Program.mash[(x + mvm[i, 0] + g.maxX) % g.maxX, (y + mvm[i, 1] + g.maxY) % g.maxY, 0] != 0)
            {
                sensOutput[i * g.thingCount - 1 + Program.mash[(x + mvm[i, 0] + g.maxX) % g.maxX, (y + mvm[i, 1] + g.maxY) % g.maxY, 0]] = 1;
            }
        }
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (Program.mash[(x + mvm[8 + i * 3 + j, 0] + g.maxX) % g.maxX, (y + mvm[8 + i * 3 + j, 1] + g.maxY) % g.maxY, 0] != 0)
                {
                    sensOutput[8 * g.thingCount + i * g.thingCount - 1 + Program.mash[(x + mvm[8 + i * 3 + j, 0] + g.maxX) % g.maxX, (y + mvm[8 + i * 3 + j, 1] + g.maxY) % g.maxY, 0]] = 1;
                }
            }
        }
    }
}
