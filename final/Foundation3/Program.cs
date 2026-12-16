
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Lecture lecture = new Lecture(
            "C# Fundamentals", "An introduction to object-oriented programming.",
            new DateOnly(2026, 10, 20), new TimeOnly(18, 30),
            new Address("123 Main Street", "Provo", "Utah", "USA"),
            "John Doe", 120);

        Reception reception = new Reception(
            "Community Networking Night", "Meet local technology professionals.",
            new DateOnly(2026, 10, 22), new TimeOnly(19, 0),
            new Address("45 Center Street", "Orem", "Utah", "USA"),
            "rsvp@example.com");

        Outdoor outdoor = new Outdoor(
            "Autumn Park Gathering", "An evening gathering in the park.",
            new DateOnly(2026, 10, 24), new TimeOnly(16, 0),
            new Address("900 Canyon Road", "Provo", "Utah", "USA"),
            "Clear skies, around 68°F.");

        List<Event> events = new() { lecture, reception, outdoor };

        foreach (Event eventItem in events)
        {
            Console.WriteLine("Standard details: ");
            Console.WriteLine(" ----------------- ");
            Console.WriteLine(eventItem.GetStandardDetails());
            Console.WriteLine("\nFull details: ");
            Console.WriteLine(" ----------------- ");
            Console.WriteLine(eventItem.GetFullDetails());
            Console.WriteLine("\nShort description: ");
            Console.WriteLine(" ----------------- ");
            Console.WriteLine(eventItem.GetShortDescription());
            Console.WriteLine();
        }
    }
}
