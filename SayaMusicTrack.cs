using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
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
            if(string.IsNullOrEmpty(title) || title.Length > 100)
            {
                throw new ArgumentException("Title invalid.");
            }
            this.id = new Random().Next(1, 99999); 
            this.title = title;
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            if(count > int.MaxValue) throw new ArgumentOutOfRangeException("Play count addition exceeds maximum limit.");
            if(count > 25000000) throw new ArgumentException("Play count cannot exceed 25,000,000.");
            if(count < 0) throw new ArgumentException("Play count cannot be negative.");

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
