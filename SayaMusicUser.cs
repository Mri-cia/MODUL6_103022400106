using System;
using System.Collections.Generic;
using System.Text;

namespace Music
{
    public class SayaMusicUser
    {
        private int id;
        public string username;
        private List<SayaMusicTrack> uploadedTrack;

        public SayaMusicUser(string username)
        {
            this.username = username;
            this.uploadedTrack = new List<SayaMusicTrack>();
        }

        public int GetTotalPlayCount()
        {
            int totalPlayCount = 0;
            foreach (var track in uploadedTrack)
            {
                totalPlayCount += track.GetPlayCount();
            }
            return totalPlayCount;
        }

        public void AddTrack(SayaMusicTrack track)
        {
            track.IncreasePlayCount(new Random().Next(0, 1000));
            uploadedTrack.Add(track);

        }

        public void PrintAllTracks()
        {
            Console.WriteLine();
            Console.WriteLine($"User: {username}");
            for (int i = 0; i < uploadedTrack.Count; i++)
            {
                Console.WriteLine($"Track {i+1} judul: {uploadedTrack[i].title}");
            }
        }
    }
}
