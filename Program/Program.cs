using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;

using System.Threading;

using pixellife;

partial class Program
{
    static public int[,,] mash = new int[g.maxX, g.maxY, 2];
    static public bool endflag = false;
    
    static void Main()
    {

        Thread setting = new Thread(() =>
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new pixellife.Form1());
        });
        setting.SetApartmentState(ApartmentState.STA);
        setting.Start();

        while (endflag == false) { g.Sflag = false; Draw();}
    }

    public static partial void Draw();
    public static partial void InitFood();
}