using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_7
{
   
   
namespace FitnessTracker
    {
        class UserFitness
        {
            public string Name { get; set; }
            public int[] DailySteps { get; set; }
            public int[] DailyCalories { get; set; }
            public int GoalSteps { get; set; }
            public int GoalCalories { get; set; }

            public UserFitness(string name, int[] steps, int[] calories, int goalSteps, int goalCalories)
            {
                Name = name;
                DailySteps = steps;
                DailyCalories = calories;
                GoalSteps = goalSteps;
                GoalCalories = goalCalories;
            }

            public double AverageSteps()
            {
                return DailySteps.Average();
            }

            public double AverageCalories()
            {
                return DailyCalories.Average();
            }

            public int BestDaySteps()
            {
                return DailySteps.Max();
            }

            public bool OnTrack()
            {
                int daysMeetingGoal = 0;
                for (int i = 0; i < 7; i++)
                {
                    if (DailySteps[i] >= GoalSteps && DailyCalories[i] <= GoalCalories)
                    {
                        daysMeetingGoal++;
                    }
                }
                return daysMeetingGoal >= 5;
            }
        }

        class Program
        {
            static int[] GetDailyArray(string label)
            {
                while (true)
                {
                    Console.Write($"Enter 7 daily {label} separated by spaces: ");
                    string[] parts = Console.ReadLine().Trim().Split(' ');
                    if (parts.Length != 7)
                    {
                        Console.WriteLine("Please enter exactly 7 numbers.");
                        continue;
                    }
                    int[] values = new int[7];
                    bool valid = true;
                    for (int i = 0; i < 7; i++)
                    {
                        if (!int.TryParse(parts[i], out values[i]) || values[i] < 0)
                        {
                            valid = false;
                            break;
                        }
                    }
                    if (valid) return values;
                    Console.WriteLine("Invalid numbers entered. Try again.");
                }
            }

            static void Main(string[] args)
            {
                Console.Write("Enter number of users: ");
                int userCount = int.Parse(Console.ReadLine());
                UserFitness[] users = new UserFitness[userCount];

                for (int i = 0; i < userCount; i++)
                {
                    Console.WriteLine($"User {i + 1}");
                    Console.Write("Enter name: ");
                    string name = Console.ReadLine();

                    int[] steps = GetDailyArray("steps");
                    int[] calories = GetDailyArray("calories");

                    Console.Write("Enter daily step goal: ");
                    int goalSteps = int.Parse(Console.ReadLine());
                    Console.Write("Enter daily calorie goal: ");
                    int goalCalories = int.Parse(Console.ReadLine());

                    users[i] = new UserFitness(name, steps, calories, goalSteps, goalCalories);
                }

                Console.Write("\nEnter name to view report: ");
                string searchName = Console.ReadLine();

                var userFound = users.FirstOrDefault(u => u.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase));
                if (userFound == null)
                {
                    Console.WriteLine("User not found.");
                    return;
                }

                Console.WriteLine($"Weekly Report for {userFound.Name}");
                Console.WriteLine($"Average Steps: {userFound.AverageSteps():F0}");
                Console.WriteLine($"Average Calories: {userFound.AverageCalories():F0}");
                Console.WriteLine($"Best Step Count in a Day: {userFound.BestDaySteps()}");
                Console.WriteLine($"On Track to meet goals? {(userFound.OnTrack() ? "Yes" : "No")}");
            }
        }
    }
}




