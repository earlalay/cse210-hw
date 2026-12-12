using System;

class Program
{
    static void Main(string[] args)
    {
        Lecture lecture = new Lecture("How to Learn", "Unlock the power of your brain.", "7/18/24", "7 pm", "123 Place Way, Forrest, Idaho", "Dr. Knowledge", 62);

        Reception reception = new Reception("Jack and Jane's Wedding Reception", "Join us to celebrate the happy couple!", "2/14/31", "5 pm", "1872 Happiness Drive, Riverdale, Oregon", "ajkdasjf@gmail.com");

        Outdoor outdoor = new Outdoor("Kindergarden End-of-Year Party", "Come participate in many outdoor activities with your kindergardener to celebrate a great year!", "6/13/28", "11 am","213 Learning Avenue, Mountains, Montana", "Slightly Cloudy");

        List<Event> events = new List<Event>{lecture, reception, outdoor};

        // I think event is a keyword. It was getting mad at me for using
        // 'event' in the foreach loop. So I went with singleEvent.
        foreach (Event singleEvent in events)
        {
            Console.WriteLine();
            Console.WriteLine(singleEvent.StandardMessage());
            Console.WriteLine();
            Console.WriteLine(singleEvent.FullMessage());
            Console.WriteLine();
            Console.WriteLine(singleEvent.ShortMessage());
            Console.WriteLine();
        }
    }
}