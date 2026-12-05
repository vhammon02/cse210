using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

       videos.Add(new Video(
            "Never Gonna Give You Up", 
            "Rick Astley", 
            213, 
            new List<Comment> {
                new Comment("Jon", "Rick rolled lol"), 
                new Comment("Bill", "What a classic"),
                new Comment("Suzie", "I've seen this like a billion times"),
                new Comment("Greg", "WOW, rickrolled in 2018!") }
        ));
        videos.Add(new Video(
            "Axel F", 
            "Crazy Frog", 
            171, 
            new List<Comment> {
                new Comment("Raven", "Who's watching in 2017"), 
                new Comment("Lloyd", "Can't believe my frog dude is still hearting comments"),
                new Comment("crazyfrog", "Back on track!!"),
                new Comment("Greg", "Ding Ding") }
        ));
        videos.Add(new Video(
            "Despacito", 
            "Luis Fonsi", 
            281, 
            new List<Comment> {
                new Comment("Jon", "Who just came to check the views?"), 
                new Comment("youtube", "who's here after 9 billion??"),
                new Comment("Danny", "Like if you listen morrning, afternoon, and night"),
                new Comment("Greg", "I don't speak spanish, listens anyway") }
        ));
        videos.Add(new Video(
            "Shape of You", 
            "Ed Sheeran", 
            263, 
            new List<Comment> {
                new Comment("Jon", "I'm watching it in 2/12/2026"), 
                new Comment("Phil", "Old but gold"),
                new Comment("Johnny", "Who is watching this while reading comments??"),
                new Comment("Greg", "Why Ed didn't have a girlfriend?        Because Sheeran") }
        ));
        

        //Displays the videos
        int index1 = 1;
        int index2 = 1;

        foreach (Video video in videos)
        {
            Console.WriteLine($"Displaying Video #{index1}");
            Console.WriteLine("-----------------------");
            index1++;
            Console.WriteLine($"Title: {video._title}");
            Console.WriteLine($"Author: {video._author}");
            Console.WriteLine($"Length: {video._length} seconds");
            Console.WriteLine($"Number of Comments: {video.CommentCount()}");
            Console.WriteLine(" ");
            
            foreach (Comment comment in video._comments)
            {
                Console.WriteLine($"Comment #{index2}: {comment._name} - {comment._text}");
                index2++;
            }
            index2 = 1;
            Console.WriteLine(" ");
            Console.WriteLine(" ");
        }
    }
}

