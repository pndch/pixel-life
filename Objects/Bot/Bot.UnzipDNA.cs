using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    private partial void UnzipDNA(int x)
    {
        for (int i = 0; i < g.eventsCount; i++)
        {
            for (int j = 0; j < g.thingCount * g.sensorCount; j++)
            {
                savedDna[x, i, j] = dna[i, j];
            }
        }
        for (int i = 0; i < 3; i++) { savedRgb[x, i] = rgb[i]; }
    }
}
