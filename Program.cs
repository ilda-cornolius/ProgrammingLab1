using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LabAssignment1.Models;
using LabAssignment1.Extensions;

namespace LabAssignment1
{
    /// <summary>
    /// Main program - Lab Assignment 1: Generics & Linear Data Structure
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Lab Assignment 1 - Generics & Linear Data Structure");
            Console.WriteLine("==========================================\n");

            // Part 1: Test the Extension Methods for ObservableCollection<T>
            Console.WriteLine("=== Testing Extension Methods ===\n");
            TestExtensionMethods();

            // Part 2: Load medals from CSV and use both ObservableCollection (with extension methods) and SinglyLinkedList
            Console.WriteLine("\n=== Loading Medal Data and Using SinglyLinkedList ===\n");
            
            // Allow overriding the CSV file via first command-line argument
            string csvFilePath = args.Length > 0 ? args[0] : "Medals.csv";
            Console.WriteLine($"Using CSV file: {csvFilePath}\n");
            
            if (!File.Exists(csvFilePath))
            {
                Console.WriteLine($"Error: File '{csvFilePath}' not found!");
                Console.WriteLine("Please ensure Medals.csv is in the same directory as the executable.");
                return;
            }

            try
            {
                // Step 1: Load medals from CSV into a List
                var medalsList = LoadMedalsFromCsvToList(csvFilePath);
                Console.WriteLine($"Loaded {medalsList.Count} medals from CSV file.\n");

                // Step 2: Use AddAll extension method to add all medals to ObservableCollection
                var observableMedals = new ObservableCollection<Medal>();
                observableMedals.AddAll(medalsList); // Using AddAll extension method
                Console.WriteLine($"Added {observableMedals.Count} medals to ObservableCollection using AddAll extension method.\n");

                // Step 3: Store medals in SinglyLinkedList by inserting at the head (AddFirst)
                var medalLinkedList = new SinglyLinkedList<Medal>();
                foreach (var medal in medalsList)
                {
                    medalLinkedList.AddFirst(medal);
                }
                Console.WriteLine("Inserted medals at head of SinglyLinkedList (using AddFirst).\n");

                // Step 4: Print all medals from SinglyLinkedList - one line per medal
                PrintAllMedals(medalLinkedList);
                
                // Step 5: Calculate and display number of medals per medalist
                CalculateAndDisplayMedalCounts(medalLinkedList);

                // Step 6: Demonstrate RemoveAll extension method with medal data
                Console.WriteLine("\n=== Demonstrating RemoveAll Extension Method with Medal Data ===\n");
                DemonstrateRemoveAll(observableMedals, medalsList);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing CSV file: {ex.Message}");
            }

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Lab Assignment Complete");
            Console.WriteLine("==========================================");
            
            // Wait for key press if running interactively
            if (Environment.UserInteractive)
            {
                Console.WriteLine("\nPress any key to exit...");
                try
                {
                    Console.ReadKey(true);
                }
                catch
                {
                    // Ignore if console input is not available
                }
            }
        }

        /// <summary>
        /// Tests the extension methods (AddAll and RemoveAll) for ObservableCollection<T>
        /// </summary>
        private static void TestExtensionMethods()
        {
            // Test AddAll extension method
            Console.WriteLine("--- Test 1: AddAll Extension Method ---");
            
            var observableCollection = new ObservableCollection<int>();
            var listToAdd = new List<int> { 1, 2, 3, 4, 5 };

            Console.WriteLine($"Initial ObservableCollection: Count = {observableCollection.Count}");
            Console.WriteLine($"List to add: [{string.Join(", ", listToAdd)}]");

            observableCollection.AddAll(listToAdd);

            Console.WriteLine($"After AddAll: Count = {observableCollection.Count}");
            Console.WriteLine($"ObservableCollection contents: [{string.Join(", ", observableCollection)}]");
            Console.WriteLine();

            // Test RemoveAll extension method
            Console.WriteLine("--- Test 2: RemoveAll Extension Method ---");
            
            var observableCollection2 = new ObservableCollection<string>();
            observableCollection2.Add("Apple");
            observableCollection2.Add("Banana");
            observableCollection2.Add("Apple");
            observableCollection2.Add("Cherry");
            observableCollection2.Add("Banana");
            observableCollection2.Add("Date");
            observableCollection2.Add("Apple");

            var itemsToRemove = new List<string> { "Apple", "Banana" };

            Console.WriteLine($"Initial ObservableCollection: Count = {observableCollection2.Count}");
            Console.WriteLine($"ObservableCollection contents: [{string.Join(", ", observableCollection2)}]");
            Console.WriteLine($"Items to remove: [{string.Join(", ", itemsToRemove)}]");

            observableCollection2.RemoveAll(itemsToRemove);

            Console.WriteLine($"After RemoveAll: Count = {observableCollection2.Count}");
            Console.WriteLine($"ObservableCollection contents: [{string.Join(", ", observableCollection2)}]");
        }

        /// <summary>
        /// Loads medal data from CSV file into a List
        /// </summary>
        /// <param name="filePath">Path to the CSV file</param>
        /// <returns>List of Medal objects</returns>
        private static List<Medal> LoadMedalsFromCsvToList(string filePath)
        {
            var medalsList = new List<Medal>();
            var lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
            {
                return medalsList;
            }

            // Detect format by header
            var header = lines[0].Trim();

            bool isCountsFormat = header.StartsWith("Athlete", StringComparison.OrdinalIgnoreCase)
                && header.IndexOf("Gold", StringComparison.OrdinalIgnoreCase) >= 0
                && header.IndexOf("Silver", StringComparison.OrdinalIgnoreCase) >= 0
                && header.IndexOf("Bronze", StringComparison.OrdinalIgnoreCase) >= 0;

            // Skip the header line (first line)
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var parts = line.Split(',');

                if (isCountsFormat)
                {
                    // Expected: Athlete,Year,Gold Medals,Silver Medals,Bronze Medals
                    if (parts.Length < 5)
                    {
                        continue;
                    }

                    string name = parts[0].Trim();
                    if (!int.TryParse(parts[1].Trim(), out int year))
                    {
                        continue;
                    }

                    int gold = ParseIntSafe(parts[2]);
                    int silver = ParseIntSafe(parts[3]);
                    int bronze = ParseIntSafe(parts[4]);

                    // Expand counts into individual medal records (no event available in this format)
                    for (int g = 0; g < gold; g++)
                    {
                        medalsList.Add(new Medal(name, "Gold", "-", year));
                    }
                    for (int s = 0; s < silver; s++)
                    {
                        medalsList.Add(new Medal(name, "Silver", "-", year));
                    }
                    for (int b = 0; b < bronze; b++)
                    {
                        medalsList.Add(new Medal(name, "Bronze", "-", year));
                    }
                }
                else
                {
                    // Expected: Name,MedalType,Event,Year
                    if (parts.Length < 4)
                    {
                        continue;
                    }

                    string name = parts[0].Trim();
                    string medalType = parts[1].Trim();
                    string eventName = parts[2].Trim();
                    if (int.TryParse(parts[3].Trim(), out int year))
                    {
                        medalsList.Add(new Medal(name, medalType, eventName, year));
                    }
                }
            }

            return medalsList;
        }

        private static int ParseIntSafe(string? s)
        {
            if (s == null)
            {
                return 0;
            }
            if (int.TryParse(s.Trim(), out int v))
            {
                return v;
            }
            return 0;
        }

        /// <summary>
        /// Prints all medals in the linked list in a formatted way - one line per medal
        /// </summary>
        /// <param name="medalList">The linked list containing medals</param>
        private static void PrintAllMedals(SinglyLinkedList<Medal> medalList)
        {
            Console.WriteLine("=== All Medals in the Singly Linked List ===\n");
            
            // Print each medal on one line
            foreach (var medal in medalList)
            {
                Console.WriteLine($"{medal.Year} - {medal.MedalType} - {medal.MedalistName} - {medal.Event}");
            }

            Console.WriteLine($"\nTotal medals: {medalList.Count}\n");
        }

        /// <summary>
        /// Calculates and displays the number of medals each medalist has gotten
        /// This demonstrates that each medalist can be handled separately
        /// </summary>
        /// <param name="medalList">The linked list containing medals</param>
        private static void CalculateAndDisplayMedalCounts(SinglyLinkedList<Medal> medalList)
        {
            Console.WriteLine("=== Number of Medals per Medalist ===\n");

            // Count medals per medalist using LINQ for grouping
            var medalGroups = medalList
                .GroupBy(m => m.MedalistName)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);

            foreach (var group in medalGroups)
            {
                Console.WriteLine($"{group.Name}: {group.Count} medal(s)");
            }
        }

        /// <summary>
        /// Demonstrates the RemoveAll extension method by filtering out specific medals
        /// </summary>
        /// <param name="observableMedals">The ObservableCollection to demonstrate on</param>
        /// <param name="allMedals">List of all medals</param>
        private static void DemonstrateRemoveAll(ObservableCollection<Medal> observableMedals, List<Medal> allMedals)
        {
            Console.WriteLine($"Initial ObservableCollection count: {observableMedals.Count}");

            // Create a list of medals to remove (e.g., remove all Silver medals)
            var medalsToRemove = allMedals.Where(m => m.MedalType == "Silver").ToList();
            
            if (medalsToRemove.Count > 0)
            {
                Console.WriteLine($"Removing {medalsToRemove.Count} Silver medal(s) using RemoveAll extension method...");
                observableMedals.RemoveAll(medalsToRemove); // Using RemoveAll extension method
                Console.WriteLine($"After RemoveAll: ObservableCollection count: {observableMedals.Count}\n");
            }
            else
            {
                Console.WriteLine("No Silver medals to remove.\n");
            }
        }
    }
}
