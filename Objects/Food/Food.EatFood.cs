using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

public partial class Food : Object
{
    public partial void EatFood()
    {
        foreach (var flavor in flavorList)
        {
            Map.DeleteFlavor(flavor.x, flavor.y);
        }
        Map.DeleteObject(x, y);
    }
}