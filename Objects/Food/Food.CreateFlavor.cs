using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

public partial class Food : Object
{
    private partial void CreateFlavor(int r)
    {
        Flavor flavor;
        int radius = r * r;
        int fx; int fy;

        for (int dx = -r; dx <= r; dx++)
        {
            for (int dy = -r; dy <= r; dy++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                if (dx * dx + dy * dy > radius)
                {
                    continue;
                }

                (fx, fy) = NormalizeXY(x + dx, y + dy);

                if (!Map.IsObject(fx, fy))
                {
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                    flavor = new Flavor
                    {
                        x = fx,
                        y = fy,
                        power = Math.Max(0f, 1f - (dist/r))
                    };
                    flavor.UpdateColor();
                    Map.AddFlavor(fx, fy, flavor);
                    flavorList.Add(flavor);
                }
            }
        }
    }
}