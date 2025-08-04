using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> attendees = new List<string>();
                string input;

                Console.WriteLine("Enter student names logging in (type 'done' to finish):");

                while (true)
                {
                    Console.Write("Name: ");
                    input = Console.ReadLine();

                    if (input.ToLower() == "done")
                        break;

                    if (!attendees.Contains(input, StringComparer.OrdinalIgnoreCase))
                    {
                        attendees.Add(input);
                    }
                    else
                    {
                        Console.WriteLine("Duplicate login detected. Name already recorded.");
                    }
                }

                attendees.Sort(StringComparer.OrdinalIgnoreCase);

                Console.WriteLine("\n Attendance Report ");
                Console.WriteLine($"Total unique attendees: {attendees.Count}");
                Console.WriteLine("List of attendees:");
                foreach (string name in attendees)
                {
                    Console.WriteLine(name);
                }
            
        }

    }
}

