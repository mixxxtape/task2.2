class Team
{
    public string Name;
    public Team(string name)
    {
        Name = name;
    }
    public List<Worker> members = new List<Worker>();

    public void AddMember(Worker worker)
    {
        members.Add(worker);
    }
    public void TeamInfo()
    {
        Console.WriteLine($"Team name: {Name}");
        foreach (Worker worker in members)
        {
            Console.WriteLine(worker.Name);
        }
    }
    public void DetailedInfo()
    {
        Console.WriteLine($"Team name: {Name}");
        foreach (Worker worker in members)
        {
            Console.WriteLine($"{worker.Name} - {worker.Position} - {worker.WorkDay}");
        }
    }
}