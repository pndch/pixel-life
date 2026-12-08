using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class Flavor : Object
{
    public float power = 1;
    public Flavor()
    {
        color = new Raylib_cs.Color(0, (int)(150f*power), 0, 255);
    }
    public void UpdateColor()
    {
        color = new Raylib_cs.Color(0, (int)(150f * power), 0, 255);
    }
}
