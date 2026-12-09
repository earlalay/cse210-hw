using System;

class Program
{
    static void Main(string[] args)
    {
        Lecture lecture = new Lecture("How to Learn", "Unlock the power of your brain.", "7/18/24", "7 pm", "123 Place Way, Forrest, Idaho", "Dr. Knowledge", 62);

        Reception reception = new Reception("Jack and Jane's Wedding Reception", "Join us to celebrate the happy couple!", "2/14/31", "5 pm", "1872 Happiness Drive, Riverdale, Oregon", "ajkdasjf@gmail.com");

        Outdoor outdoor = new Outdoor("Kindergarden End-of-Year Party", "Come participate in many outdoor activities with your kindergardener to celebrate a great year!", "6/13/28", "11 am","213 Learning Avenue, Mountains, Montana", "Slightly Cloudy");

        Console.WriteLine(lecture.StandardMessage());
        Console.WriteLine();
        Console.WriteLine(lecture.FullMessage());
        Console.WriteLine();
        Console.WriteLine(lecture.ShortMessage());

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine(reception.StandardMessage());
        Console.WriteLine();
        Console.WriteLine(reception.FullMessage());
        Console.WriteLine();
        Console.WriteLine(reception.ShortMessage());

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine(outdoor.StandardMessage());
        Console.WriteLine();
        Console.WriteLine(outdoor.FullMessage());
        Console.WriteLine();
        Console.WriteLine(outdoor.ShortMessage());
    }
}