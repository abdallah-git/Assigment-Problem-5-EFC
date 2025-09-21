using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Context
{
    internal class MusicianDbcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=MusicDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public MusicianDbcontext():base() 
        {
            
        }



        public DbSet<Musician> Musicians { get; set; }
        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Song> Songs { get; set; }

        public DbSet<AlbumSong> AlbumSongs { get; set; }
        public DbSet<MusicianSong> MusicianSongs { get; set; }
        public DbSet<MusicianInstrument> MusicianInstruments { get; set; }



    }
}
