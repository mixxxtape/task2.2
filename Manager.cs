class Manager : Worker
{
    public Manager(string name) : base(name)
    {
        Position = "Manager";
    }
    private Random rnd = new Random();
    public override void FillWorkDay()
    {
        int callNum1 = rnd.Next(1, 11);
        for (int i = 0; i < callNum1; i++)
        {
            Call();
        }
        Relax();
        int callNum2 = rnd.Next(1, 6);
        for (int i = 0; i < callNum2; i++)
        {
            Call();
        }
    }
}