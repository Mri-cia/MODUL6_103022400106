using System;
using System.Collections.Generic;
using System.Text;

namespace Music
{
    public class SayaMusicTrack
    {
        private int id;
        public string title;
        public int playCount;

        public SayaMusicTrack(string title)
        {
            this.id = new Random().Next(1, 99999); 
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            playCount += count;
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine($"Review Lagu {title}");
        }

        public int GetPlayCount()
        {
            return playCount;
        }
    }
}
