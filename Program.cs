
using Music;

class Program
{
    static void Main(string[] args)
    {
        SayaMusicTrack track1 = new SayaMusicTrack("1000x1000");
        track1.IncreasePlayCount(100);
        track1.PrintTrackDetails();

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
    }
}