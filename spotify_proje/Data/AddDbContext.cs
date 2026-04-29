using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using spotify_proje.Models;
using spotify_proje.Helpers;

namespace spotify_proje.Data

    // ...

{
    // Identity tabanlı veritabanı bağlamı
    public class AddDbContext : IdentityDbContext<User>
    {
        public AddDbContext(DbContextOptions<AddDbContext> options)
            : base(options) { }

        // Özel tabloların
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistSong> PlaylistSongs { get; set; }
        public DbSet<LikedSong> LikedSongs { get; set; }
        public DbSet<SongLike> SongLikes { get; set; }

        // ⚠️ IdentityUser tabanlı olduğundan DbSet<User> gerekmez!
        // Zaten IdentityDbContext bunu otomatik tanımlar (AspNetUsers)

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Birlikte anahtar tanımı
            modelBuilder.Entity<PlaylistSong>()
                .HasKey(ps => new { ps.PlaylistId, ps.SongId });

            base.OnModelCreating(modelBuilder);
            

            var passwordHash = PasswordHasher.Hash("2"); // 🔑 Şifremiz "2"

            modelBuilder.Entity<Admin>().HasData(new Admin
            {
                Id = 1,
                Username = "umut",
                PasswordHash = passwordHash
            });

        }
    }
}