// Added session statistics tracking in the main menu to count how many times each activity has been completed.
// Implemented non-repeating random question selection in ReflectingActivity so no question is repeated until all questions in the list have been used at least once.

using System;

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine($"  1. Start breathing activity (Completed: {breathingCount})");
            Console.WriteLine($"  2. Start reflecting activity (Completed: {reflectingCount})");
            Console.WriteLine($"  3. Start listing activity (Completed: {listingCount})");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                reflectingCount++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                listingCount++;
            }
            else if (choice == "4")
            {
                Console.WriteLine("\nThank you for using the Mindfulness Program. Goodbye!");
            }
            else
            {
                Console.WriteLine("\nInvalid option. Please choose 1-4.");
                System.Threading.Thread.Sleep(1500);
            }
        }
    }
}
