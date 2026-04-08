using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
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
            if(string.IsNullOrEmpty(username) || username.Length > 100) throw new ArgumentException("Username invalid.");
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
            if(track == null) throw new ArgumentNullException("Track cannot be null.");
            if(track.GetPlayCount() > int.MaxValue) throw new ArgumentOutOfRangeException("Play count additon exceeds maximum limit.");
            track.IncreasePlayCount(new Random().Next(0, 1000));
            uploadedTrack.Add(track);

        }

        public void PrintAllTracks()
        {
            Console.WriteLine();
            Console.WriteLine($"User: {username}");
            for (int i = 0; i < 8; i++)
            {
                Console.WriteLine($"Track {i+1} judul: {uploadedTrack[i].title}");
                Contract.Ensures (i == 8, "User cannot have more than 100 tracks.");
            }

        }
    }
}
