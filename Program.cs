// See https://aka.ms/new-console-template for more information


using System;

class CharacterInfo
{
    public string Name { get; set; }

    // Backing field + custom set validation for Age
    private int _age;
    public int Age
    {
        get { return _age; }
        set
        {
            if (value > 0) _age = value;
            else Console.WriteLine("Invalid age. Age must be a positive number.");
        }
    }

    public double Height { get; set; } // in feet
    public string Job { get; set; }
    public string[] Hobbies { get; set; } = Array.Empty<string>();
}

class StoryTeller
{
    static void Main(string[] args)
    {
        while (true) // loop to allow multiple runs
        {
            var character = new CharacterInfo();
            CreateCharacterMenu(character);   // menu to fill the object
            TellStory(character);             // prints the story

            Console.Write("\nDo you want to create another character? (y/n): ");
            string again = Console.ReadLine().Trim().ToLower();
            if (again != "y" && again != "yes")
            {
                Console.WriteLine("\nGoodbye!");
                break; // exit program
            }

            Console.Clear(); // clears the console for a clean start
        }
    }

    // === MENU: handle user input and assign values ===
    static void CreateCharacterMenu(CharacterInfo c)
    {
        while (true)
        {
            Console.WriteLine("\n=== Character Menu ===");
            Console.WriteLine("\n1) Enter Name");
            Console.WriteLine("\n2) Enter Age");
            Console.WriteLine("\n3) Enter Height (feet)");
            Console.WriteLine("\n4) Enter Job");
            Console.WriteLine("\n5) Enter Hobbies");
            Console.WriteLine("\n6) Done (finish character)");
            Console.WriteLine("\n7) Exit Program");
            Console.WriteLine("\n8) Preview Current Values");
            Console.Write("\n\nChoose (1-8): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Name: ");
                    c.Name = Console.ReadLine();
                    break;

                case "2":
                    while (true)
                    {
                        Console.Write("Age (positive integer): ");
                        if (int.TryParse(Console.ReadLine(), out int age) && age > 0)
                        {
                            c.Age = age;
                            if (c.Age > 0) break;
                        }
                        Console.WriteLine("Not a valid number. Try again.");
                    }
                    break;

                case "3":
                    while (true)
                    {
                        Console.Write("Height (in feet, e.g., 6 or 5.9): ");
                        if (double.TryParse(Console.ReadLine(), out double h) && h > 0)
                        {
                            c.Height = h;
                            break;
                        }
                        Console.WriteLine("Not a valid number. Try again.");
                    }
                    break;

                case "4":
                    Console.Write("Job: ");
                    c.Job = Console.ReadLine();
                    break;

                case "5":
                    int n;
                    while (true)
                    {
                        Console.Write("How many hobbies? (0–5): ");
                        if (int.TryParse(Console.ReadLine(), out n) && n >= 0 && n <= 5)
                            break;
                        Console.WriteLine("Not a valid number. Try again.");
                    }

                    c.Hobbies = new string[n];
                    for (int i = 0; i < n; i++)
                    {
                        Console.Write($"Hobby {i + 1}: ");
                        c.Hobbies[i] = Console.ReadLine();
                    }
                    break;

                case "6":
                    if (string.IsNullOrWhiteSpace(c.Name) || c.Age <= 0)
                        Console.WriteLine("You must enter at least Name and Age before finishing.");
                    else
                        return; // exit the menu and continue to story
                    break;

                case "7":
                    Console.WriteLine("Exiting program...");
                    Environment.Exit(0);
                    break;

                case "8":
                    Preview(c);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    // === PREVIEW: show current values without finishing ===
    static void Preview(CharacterInfo c)
    {
        Console.WriteLine("\n--- Current Values ---");
        Console.WriteLine($"Name   : {(string.IsNullOrWhiteSpace(c.Name) ? "(not set)" : c.Name)}");
        Console.WriteLine($"Age    : {(c.Age > 0 ? c.Age.ToString() : "(not set)")}");
        Console.WriteLine($"Height : {(c.Height > 0 ? $"{c.Height} ft" : "(not set)")}");
        Console.WriteLine($"Job    : {(string.IsNullOrWhiteSpace(c.Job) ? "(not set)" : c.Job)}");

        if (c.Hobbies.Length > 0)
        {
            Console.WriteLine("Hobbies:");
            for (int i = 0; i < c.Hobbies.Length; i++)
                Console.WriteLine($"  {i + 1}. {c.Hobbies[i]}");
        }
        else
        {
            Console.WriteLine("Hobbies: (none)");
        }
    }

    // === STORY: interpolation + loop over array ===
    static void TellStory(CharacterInfo c)
    {
        Console.WriteLine($"\nMeet {c.Name}, a {c.Age}-year-old {c.Job} who stands {c.Height} feet tall.");
        Console.WriteLine($"{c.Name} loves doing these hobbies:");

        if (c.Hobbies.Length > 0)
        {
            foreach (var hobby in c.Hobbies)
                Console.WriteLine($"- {hobby}");
        }
        else
        {
            Console.WriteLine("- (no hobbies provided)");
        }

        Console.WriteLine($"{c.Name} always finds a way to turn challenges into adventures.");
    }
}
