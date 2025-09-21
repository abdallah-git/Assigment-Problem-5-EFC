using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    [PrimaryKey(nameof(Mus_Id), nameof(Song_Tittle))]
    internal class MusicianSong
    {


        public int Mus_Id { get; set; }
        public Musician Musician { get; set; }

        public string Song_Tittle { get; set; }
        public Song Song { get; set; }


    }
}
