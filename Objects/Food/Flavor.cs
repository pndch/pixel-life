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
        color = new Raylib_cs.Color(15, 200*power, 0, 255);
    }
}
