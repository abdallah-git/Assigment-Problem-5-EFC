using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class AlbumSong
    {

        public int Album_Id { get; set; }
        public Album Album { get; set; }


        [Key]
        public string Song_Title { get; set; }
        public Song Song { get; set; }



    }
}
