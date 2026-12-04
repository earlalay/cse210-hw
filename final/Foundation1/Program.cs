using System;

class Program
{
    static void Main(string[] args)
    {
        // comments 3-11 were generated with ChatGPT
        Comment comment1 = new Comment("JadeRabbit", "first!");
        Comment comment2 = new Comment("OwlBear", "who comes up wth this stuff");
        Comment comment3 = new Comment("PixelPanda", "I can't stop watching this");
        Comment comment4 = new Comment("StarGazer", "this is actually hilarious");
        Comment comment5 = new Comment("NachoKing", "what did I just witness");
        Comment comment6 = new Comment("Blueberry42", "the ending caught me off guard");
        Comment comment7 = new Comment("CodeNinja", "10/10 would watch again");
        Comment comment8 = new Comment("SleepyFox", "why am I still awake watching these");
        Comment comment9 = new Comment("CloudChaser", "I need an explanation");
        Comment comment10 = new Comment("WaffleWizard", "this deserves more views");
        Comment comment11 = new Comment("MangoTango", "the internet never disappoints");
        Comment comment12 = new Comment("Minecwaft", "needed this, thanks");

        Video video1 = new Video("Playing Fortnite for the First Time", "GameMaster", 2532);
        Video video2 = new Video("GRWM to go to Prom", "TwinkleStar", 742);
        Video video3 = new Video("Reading Spooky Reddit Stories", "OnlineTales", 1392);
        Video video4 = new Video("Snake in my Backyard", "GarbageFrog", 78);

        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);

        video2.AddComment(comment4);
        video2.AddComment(comment5);
        video2.AddComment(comment6);

        video3.AddComment(comment7);
        video3.AddComment(comment8);
        video3.AddComment(comment9);

        video4.AddComment(comment1);
        video4.AddComment(comment10);
        video4.AddComment(comment11);
        video4.AddComment(comment12);

        List<Video> videos = new List<Video>{video1, video2, video3, video4};

        foreach (Video video in videos) {
            video.DisplayVideoInfo();
        }
    }
}