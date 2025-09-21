using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    [PrimaryKey(nameof(Mus_Id),nameof(Inst_Name))]
    internal class MusicianInstrument
    {
        public int Mus_Id { get; set; }
        public Musician Musician { get; set; }

        public string Inst_Name { get; set; }
        public Instrument Instrument { get; set; }




    }
}
