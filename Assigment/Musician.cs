using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Musician
    {



        public int Id { get; set; }
        public string Name { get; set; }
        public string Ph_Number { get; set; }
        public string City { get; set; }
        public string Street { get; set; }

        public ICollection<Album> Albums { get; set; }
        public ICollection<MusicianSong> MusicianSongs { get; set; }
        public ICollection<MusicianInstrument> MusicianInstruments { get; set; }



    }
}
