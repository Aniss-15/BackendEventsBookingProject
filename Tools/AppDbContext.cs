using GestionEvents.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Tools
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Evenements> Events { get; set; }
        public DbSet<Lieu> Lieux { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Siege> Sieges { get; set; }
        public DbSet<Reservation> Reservations { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Evenements>().ToTable("Evenements");
            builder.Entity<Lieu>().ToTable("Lieux");
            builder.Entity<User>().ToTable("users");
            builder.Entity<Zone>().ToTable("Zones");
            builder.Entity<Siege>().ToTable("Sieges");
            builder.Entity<Lieu>()
                .HasOne(l => l.Evenement)
                .WithMany(e => e.Lieux)
                .HasForeignKey(l => l.EvenementId);

            builder.Entity<Zone>()
                .HasOne(l => l.Lieux)
                .WithMany(z => z.Zones)
                .HasForeignKey(l => l.Idlieu)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Siege>()
               .Ignore(s => s.numeroSiege)
               .HasOne(s => s.Zone)
               .WithMany(z => z.sieges)    // A Zone has many Sieges
               .HasForeignKey(s => s.IdZone)
              .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Reservation>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.id);

            builder.Entity<Reservation>()
                .HasOne(r => r.Zone)
                .WithMany()
                .HasForeignKey(r => r.ZoneID);

            builder.Entity<Reservation>()
                .HasOne(r => r.Siege)
                .WithMany()
                .HasForeignKey(r => r.SiegeID);
            builder.Entity<Reservation>()
                .HasOne(r => r.evenement)
                .WithMany()
                .HasForeignKey(r => r.EventID);



            base.OnModelCreating(builder);
        }

    }
}