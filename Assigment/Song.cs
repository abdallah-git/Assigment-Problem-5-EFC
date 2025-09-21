using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Song
    {
        [Key]
        public string Tittle { get; set; }
        public string Author { get; set; }

        public ICollection<AlbumSong> AlbumSongs { get; set; }
        public ICollection<MusicianSong> MusicianSongs { get; set; }


    }
}
