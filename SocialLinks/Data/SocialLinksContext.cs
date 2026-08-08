using Microsoft.EntityFrameworkCore;
using SocialLinks.Models;

namespace SocialLinks.Data
{
    public class SocialLinksContext : DbContext
    {
        public SocialLinksContext(DbContextOptions<SocialLinksContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Platform> Platforms { get; set; }

        public DbSet<UserPlatform> UserPlatforms { get; set; }
        public DbSet<Post> Posts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //------------User Table-----------
            //Defult Profile Image
            modelBuilder.Entity<User>().Property(u => u.ProfileImagePath).HasDefaultValue("/profiles/default-profile.png");
            //Unique Email
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            //Unique UserName
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            //-------------------
            modelBuilder.Entity<UserPlatform>().HasIndex(up => new { up.UserId, up.PlatformId }).IsUnique();
            //---------Post Table--------
            modelBuilder.Entity<Post>().HasIndex(p => p.CreatedAt);
            modelBuilder.Entity<Post>().Property(p => p.IsActive).HasDefaultValue(true);



            //-------------------Inserting Platform Table Data---------
            modelBuilder.Entity<Platform>().HasData(

                    new Platform
                    {
                        Id = 1,
                        Name = "Facebook",
                        Domain = "facebook.com",
                        IconPath = "/images/platforms/facebook.ico"
                    },

                    new Platform
                    {
                        Id = 2,
                        Name = "GitHub",
                        Domain = "github.com",
                        IconPath = "/images/platforms/github.ico"
                    },

                    new Platform
                    {
                        Id = 3,
                        Name = "Instagram",
                        Domain = "instagram.com",
                        IconPath = "/images/platforms/instagram.ico"
                    },

                    new Platform
                    {
                        Id = 4,
                        Name = "LinkedIn",
                        Domain = "linkedin.com",
                        IconPath = "/images/platforms/linkedin.ico"
                    },

                    new Platform
                    {
                        Id = 5,
                        Name = "Reddit",
                        Domain = "reddit.com",
                        IconPath = "/images/platforms/reddit.ico"
                    },

                    new Platform
                    {
                        Id = 6,
                        Name = "Snapchat",
                        Domain = "snapchat.com",
                        IconPath = "/images/platforms/snapchat.ico"
                    },

                    new Platform
                    {
                        Id = 7,
                        Name = "Spotify",
                        Domain = "spotify.com",
                        IconPath = "/images/platforms/spotify.ico"
                    },

                    new Platform
                    {
                        Id = 8,
                        Name = "TikTok",
                        Domain = "tiktok.com",
                        IconPath = "/images/platforms/tiktok.ico"
                    },

                    new Platform
                    {
                        Id = 9,
                        Name = "WhatsApp",
                        Domain = "whatsapp.com",
                        IconPath = "/images/platforms/whatsapp.ico"
                    },

                    new Platform
                    {
                        Id = 10,
                        Name = "X",
                        Domain = "x.com",
                        IconPath = "/images/platforms/x.ico"
                    },

                    new Platform
                    {
                        Id = 11,
                        Name = "YouTube",
                        Domain = "youtube.com",
                        IconPath = "/images/platforms/youtube.ico"
                    }
                );


            


        }

















    }
}