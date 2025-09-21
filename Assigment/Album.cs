using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Album
    {


        public int Id { get; set; }
        public string Tittle { get; set; }
        public DateTime Date { get; set; }

        public int Mus_Id { get; set; }
        public Musician Musician { get; set; }

        public ICollection<AlbumSong> AlbumSongs { get; set; }
    }
}
