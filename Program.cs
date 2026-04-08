
using Music;

class Program
{
    static void Main(string[] args)
    {
        string testString = "";
        for (int i = 0; i <= 100; i++)
        {
            testString = testString + "a";
        }
        try
        {
            SayaMusicTrack track2 = new SayaMusicTrack("1000x1000");
            //SayaMusicTrack track2 = new SayaMusicTrack("");
            //SayaMusicTrack track2 = new SayaMusicTrack(testString);

            try
            {
                //track2.IncreasePlayCount(-1);
                //track2.IncreasePlayCount(new Random().Next(25000000, 99999999));
                track2.IncreasePlayCount(9);

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            track2.PrintTrackDetails();

        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        SayaMusicUser user1 = new SayaMusicUser("Rawikara");

        user1.AddTrack(new SayaMusicTrack("1000x1000"));
        user1.AddTrack(new SayaMusicTrack("Camelia"));
        user1.AddTrack(new SayaMusicTrack("Iron Lotus"));
        user1.AddTrack(new SayaMusicTrack("Gone Angels"));
        user1.AddTrack(new SayaMusicTrack("Wait for It"));
        user1.AddTrack(new SayaMusicTrack("The Room Where It Happens"));
        user1.AddTrack(new SayaMusicTrack("Hero"));
        user1.AddTrack(new SayaMusicTrack("Tian Tian"));
        user1.AddTrack(new SayaMusicTrack("Victim"));
        user1.AddTrack(new SayaMusicTrack("Quiet Uptown"));


        user1.PrintAllTracks();

        Console.WriteLine();

        try
        {
            SayaMusicUser user2 = new SayaMusicUser("");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        try
        {
            SayaMusicUser user3 = new SayaMusicUser(testString);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine();

        SayaMusicUser user4 = new SayaMusicUser("Rawr");

        int testCount = int.MaxValue;
        try
        {
            checked
            {
                testCount += int.Parse(Console.ReadLine() ?? "0");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}