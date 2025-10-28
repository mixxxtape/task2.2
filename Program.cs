  class Program
    {
        static void Main()
         
       {
           List<Team> teams = new List<Team>();
            Console.WriteLine("1 - Create new team\n2 - Add worker\n3 - Team info\n4 - Detailed team info\n");
            while (true)
            {
                Console.Write("Make a choice: ");
                string choice = Console.ReadLine();

            switch (choice)
            { 
                case "1":
                    Console.Write("Enter team name: ");
                    string teamName = Console.ReadLine();
                    teams.Add(new Team(teamName));
                    break;
               
                
                case "2":
                    if (teams.Count == 0)
                    {
                        Console.WriteLine("There are no team yet");
                        break;
                    }
                    Console.WriteLine("Choose team: ");
                    for (int i = 0; i < teams.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {teams[i].Name}");
                    }
                    string input = Console.ReadLine();
                    int teamIndex = Convert.ToInt32(input);
                    if (teamIndex > 0 && teamIndex <= teams.Count)
                    {
                        Team chosenTeam = teams[teamIndex - 1];
                        Console.WriteLine($"You selected: {chosenTeam.Name}");
                        Console.Write("Choose who you want to add: 1 - Manager, 2 - Developer: ");
                        string choiceInput = Console.ReadLine();
                        Console.Write("Enter name: ");
                        string workerName = Console.ReadLine();
                        Worker worker = null;
                        if (choiceInput == "1")
                        {
                            worker = new Manager(workerName);
                        }
                        else if (choiceInput == "2")
                        {
                            worker = new Developer(workerName);
                        }
                        else
                        {
                            Console.WriteLine("Wrong option");
                            return;
                        }
                        chosenTeam.AddMember(worker);
                        Console.WriteLine($"{worker.Name} is added to {chosenTeam.Name} as {worker}");

                    }
                    else
                    {
                        Console.WriteLine("Wrong team");
                        return;
                    }

                    break;
                
               
                case "3":
                    if (teams.Count == 0)
                    {
                        Console.WriteLine("There are no team yet");
                        break;
                    }
                     Console.WriteLine("Select Team: ");
                    for (int i = 0; i < teams.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {teams[i].Name}");
                    }
                    
                    input = Console.ReadLine();
                    teamIndex = Convert.ToInt32(input);
                    if (teamIndex > 0 && teamIndex <= teams.Count)
                    {
                        Team chosenTeam = teams[teamIndex - 1];
                        chosenTeam.TeamInfo();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Wrong team");
                        break;
                    }


                case "4":
                    if (teams.Count == 0)
                    {
                        Console.WriteLine("There are no team yet");
                        break;
                    }
                    Console.WriteLine("Select Team: ");
                    for (int i = 0; i < teams.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {teams[i].Name}");
                    }

                    input = Console.ReadLine();
                    teamIndex = Convert.ToInt32(input);
                    if (teamIndex > 0 && teamIndex <= teams.Count)
                    {
                        Team chosenTeam = teams[teamIndex - 1];
                        foreach (Worker worker in chosenTeam.members)
                        {
                            worker.FillWorkDay();
                        }
                        chosenTeam.DetailedInfo();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Wrong team");
                        break;
                    }


                default:
                        Console.WriteLine("Wrong option");
                        break;

                }
            } 
        }
    }