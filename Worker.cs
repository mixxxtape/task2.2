abstract class Worker
{
    public string Name;
    public string Position;
    public string WorkDay;
    public Worker(string name)
    {
        Name = name;
    }
    public void Call()
    {
        WorkDay += ($"{Name} is currently on call; ");
    }
    public void WriteCode()
    {
        WorkDay += ($"{Name} is coding rn; ");
    }
    public void Relax()
    {
        WorkDay += ($"{Name} is having a coffee break; ");
    }
    public abstract void FillWorkDay();
}