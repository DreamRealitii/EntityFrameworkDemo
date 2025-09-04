using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkDemo {
    internal class VideoGameContext : DbContext {
        public DbSet<VideoGame> VideoGames { get; set; }

        public VideoGameContext(DbContextOptions contextOptions) : base(contextOptions) {
        
        }
    }

    public class VideoGame {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Console { get; set; }
        public int ReleaseYear { get; set; }

        public override string ToString() {
            return "{ " + string.Format("ID: {0,-2} | Title: {1,-25} | Console: {2,-6} | Release Year: {3}", Id, Title, Console, ReleaseYear) + " }";
        }
    }
}
