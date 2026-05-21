using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace FilmArsivSistemi
{
    public class UygulamaDbContext:DbContext
    {
        public DbSet<Film> Filmler {  get; set;}


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            string klasorYolu = AppContext.BaseDirectory;
            string veritabaniYolu = Path.Combine(klasorYolu, "film_arsivi.db");
            optionsBuilder.UseSqlite("Data Source=film_Arsivi.db");
        }
    }
}
