using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace Kasiopea2024
{
    public class UlohaE
    {
        public void Run()
        {
            StreamReader r = new StreamReader("./E-tezky.txt");
            using (StreamWriter w = new StreamWriter("./outputE.txt", false))
            {

                int t = SafelyConvertToInt(r.ReadLine());
                for (int i = 0; i < t; i++)
                {
                    int n = SafelyConvertToInt(r.ReadLine());
                    string[] team = (r.ReadLine()).Split(" ");
                    List<int>[] pathOnPoint = new List<int>[n];

                    for (int j = 0; j < n; j++)
                    {
                        pathOnPoint[j] = new List<int>();
                    }

                    for (int j = 0; j < n - 1; j++)
                    {
                        string[] destination = (r.ReadLine()).Split(" ");

                        int a = SafelyConvertToInt(destination[0]);
                        int b = SafelyConvertToInt(destination[1]);

                        pathOnPoint[a - 1].Add(b - 1);
                        pathOnPoint[b - 1].Add(a - 1);
                    }

                    Node[] points = new Node[n];
                    bool[] connected = new bool[n];
                    connected[n - 1] = true;
                    Stack<int> nextNode = new Stack<int>();

                    List<int> starNodeDestinations = pathOnPoint[n - 1];
                    int[] distances = new int[n];
                    points[n - 1] = new Node(starNodeDestinations, -1);

                    foreach (int path in starNodeDestinations)
                    {
                        connected[path] = true;
                        nextNode.Push(path);
                        distances[path] = 1;
                    }

                    while (nextNode.Count > 0)
                    {
                        int nodeNumber = nextNode.Pop();
                        List<int> outwards = new List<int>();
                        List<int> destinations = pathOnPoint[nodeNumber];

                        foreach (int dest in destinations)
                        {
                            if (connected[dest] == false)
                            {
                                outwards.Add(dest);
                                nextNode.Push(dest);
                                connected[dest] = true;
                            }

                            points[nodeNumber] = new Node(outwards, SafelyConvertToInt(team[nodeNumber]));
                        }


                    }

                    int[] teamNum = new int[n-1];

                    for (int j = 0; j < n-1; j++)
                    {
                        teamNum[j] = SafelyConvertToInt(team[j]);
                    }

                    teamNum = teamNum.OrderBy(x => x).ToArray();

                    List<int> teams = new List<int>();

                    for (int j = 0; j < n - 2; j++)
                    {
                        if (teamNum[j] == teamNum[j + 1] && !(teams.Contains(teamNum[j])))
                        {
                            teams.Add(teamNum[j]);
                        }
                    }

                    int[] countTeams = new int[teams.Count];
                    int[] teamsArray = teams.ToArray();

                    for (int j = 0; j < teamNum.Length; j++)
                    {
                        int index = Array.IndexOf(teamsArray, teamNum[j]);
                        if (index != -1)
                        {
                            countTeams[index]++;
                        }
                    }

                    /*foreach (string teamS in team)
                    {
                        int teamNum = SafelyConvertToInt(teamS);
                        max = max >= teamNum ? max : teamNum;
                    }*/

                    Console.WriteLine($"Process {i}");
                    if (i != 5 && i!=6)
                    {
                        var app = new Results(n, teamsArray, countTeams);
                        int[] results = app.Process(points);
                        Console.WriteLine("Format");
                        for (int j = 0; j < results.Length - 1; j++)
                        {
                            if (j != results.Length - 2)
                            {
                                w.Write(results[j] + " ");
                            }
                            else
                            {
                                w.Write(results[j]);
                            }
                        }

                        if (i != 10)
                        {
                            w.WriteLine();
                        }
                    }
                    Console.WriteLine("Done");
                }
            }
        }

        public int SafelyConvertToInt(string s)
        {
            if (int.TryParse(s, out int n))
            {
                return n;
            }
            else return 0;
        }
    }
    public class Results
    {
        int[] distance;
        int[] teams;
        int[] counts;
        public Results(int n, int[] team, int[] count)
        {
            distance = new int[n];
            teams = team;
            counts = count;
        }
        public int[] Process(Node[] points)
        {
            int n = points.Length;

            Node endPoint = points[n-1];
            List<int> paths = endPoint.paths;
            foreach (int path in paths)
            {
                Search(points, new int[teams.Length], path, 1);
            }

            return this.distance;
        }

        public void Search(Node[] points, int[] teamDistance, int point, int k)
        {
            Node nodePoint = points[point];
            int team = Array.IndexOf(teams, nodePoint.team);

            if (team != -1)
            {
                distance[point] = k - teamDistance[team];
                counts[team]--;

                if (counts[team] == 0)
                {
                    List<int> removed = counts.ToList();
                    removed.Remove(team);
                    counts = removed.ToArray();

                    List<int> removedTeam = teams.ToList();
                    removedTeam.Remove(team);
                    teams = removed.ToArray();

                    List<int> removedDistances = teamDistance.ToList();
                    removedDistances.Remove(team);
                    teamDistance = removedDistances.ToArray();
                }
            }
            else
            {
                distance[point] = k;
            }
            List<int> paths = nodePoint.paths;
            if (paths.Count == 1)
            {
                if (team != -1)
                {
                    teamDistance[team] = k;
                }
                Search(points, teamDistance, paths[0], k + 1);
            }
            else
            {
                foreach (int path in paths)
                {
                    int[] newTeamDistance = new int[teamDistance.Length];
                    teamDistance.CopyTo(newTeamDistance, 0);

                    if (team != -1)
                    {
                        newTeamDistance[team] = k;
                    }

                    Search(points, newTeamDistance, path, k + 1);
                }
            }
        }
    }

    public class Node
    {
        public int team { get; set; } 
        public List<int> paths{ get; set; }

        public Node(List<int> paths, int team)
        {
            this.team = team;
            this.paths = paths;
        }
    }   
}
