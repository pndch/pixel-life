public partial class Bot : Object
{
    private static Random rnd = new Random();
    public static Bot[] bots = new Bot[g.maximumBotCount];
    public static int countAlive = 0;
    public static int countAll = 0;
    public static int mvmCount = 20;
    public float[] probs = new float[g.eventsCount];
    public static int[,] mvm =
        {
            {  0, -1},  {  0,  1},  { -1,  0}, 
            {  1,  0},  { -1, -1},  {  1, -1}, 
            { -1,  1},  {  1,  1},

            {  0, -2},  {  1, -2},  { -1, -2},
            {  0,  2},  {  1,  2},  { -1,  2},
            { -2,  0},  { -2,  1},  { -2, -1},
            {  2,  0},  {  2,  1},  {  2, -1},
        };

    public double hp;
    public bool alive = true;
    public float[,] dna;
    public static float[,,] savedDna = new float[g.botTransferCount, g.eventsCount, g.thingCount * g.sensorCount];
    public static byte[,] savedRgb = new byte[g.botTransferCount, 3];
    public byte[] rgb = new byte[3];
    public Bot()
    {
        dna = new float[g.eventsCount, g.thingCount * g.sensorCount];

        rnd.NextBytes(rgb);
        color = new Raylib_cs.Color(rgb[0], rgb[1], rgb[2]);

        for (int i = 0; i < g.eventsCount; i++)
        {
            for (int j = 0; j < g.thingCount * g.sensorCount; j++)
            {
                dna[i, j] = (float)(rnd.NextDouble() * 2 - 1);
            }
        }

        hp = g.startHP;

        x = rnd.Next(Map.sizeX); 
        y = rnd.Next(Map.sizeX);
    }

    private partial void Dupe(int parentX, int parentY);
    public static partial void Init(int x);
    public partial void Move();
    private partial void UnzipDNA(int x);
    private partial int[] Sensor();
    private partial int Think();
    private static (int, int) NormalizeXY(int x, int y)
    {
        x = (x + Map.sizeX) % Map.sizeX;
        y = (y + Map.sizeY) % Map.sizeY;
        return (x, y);
    }
}