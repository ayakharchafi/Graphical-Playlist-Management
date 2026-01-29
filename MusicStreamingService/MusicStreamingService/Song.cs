using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStreamingService
{
    internal class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public int Year { get; set; }
        public string FilePath { get; set; }
        public Song(string title, string artist, int year, string filePath)
        {
            Title = title;
            Artist = artist;
            Year = year;
            FilePath = filePath;
        }
    }
}
