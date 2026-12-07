using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Bot : Object
{
    private partial int Think()
    {
        Array.Clear(probs, 0, probs.Length);
        int result = 0;
        bool temp = false;

        float[] sensOutput = Sensor();

        for (int i = 0; i < g.eventsCount; i++)
        {
            for (int j = 0; j < g.thingCount * g.sensorCount; j++)
            {
                probs[i] += dna[i, j] * sensOutput[j];
                if (sensOutput[j] != 0) { temp = true; }
            }
            if (probs[result] < probs[i]) { result = i; }
        }

        if (temp != true) { return -1; }
        else { return result; }
    }
}
