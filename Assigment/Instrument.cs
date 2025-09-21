using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment
{
    internal class Instrument
    {

        [Key]
        public string Name { get; set; }
        public string Key { get; set; }

        public ICollection<MusicianInstrument> MusicianInstruments { get; set; }
    }
}
