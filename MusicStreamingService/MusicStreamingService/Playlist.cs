using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStreamingService
{
    internal class Playlist
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public List<Song> Songs { get; set; }


        public Playlist(string name, string description = "", string imagePath = "")
        {
            Name = name;
            Description = description;
            ImagePath = imagePath;
            Songs = new List<Song>();
        }
    }
}
