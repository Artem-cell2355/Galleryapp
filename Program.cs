using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
class Program
{
    static void Main()
    {
        using var db = new GalleryContext();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        if (!db.Artists.AnyAsync().Result)
        {
            SeedData(db);
            Console.WriteLine("бвза даних створена і заповнена.");
        }

        Console.WriteLine($"митців: {db.Artists.CountAsync().Result}");
        Console.WriteLine($"деталей митців: {db.ArtistDetails.CountAsync().Result}");
        Console.WriteLine($"картин: {db.Paintings.CountAsync().Result}");
        Console.WriteLine($"виставок: {db.Exhibitions.CountAsync().Result}");
    }
    static void SeedData(GalleryContext db)
    {
        var artists = new List<Artist>();
        for (int i = 1; i <= 15; i++)
        {
            artists.Add(new Artist
            {
                Name = $"митець #{i}",
                Country = i % 2 == 0 ? "Франція" : "Німеччина",
                Details = new ArtistDetail
                {
                    Style = i % 3 == 0 ? "Імпресіонізм" : "Абмтракціонізм",
                    Biography = $"коротка біографія митця #{i}."
                }
            });
        }
        var paintings = new List<Painting>();
        var rnd = new Random();
        foreach (var artist in artists)
        {
            for (int i = 1; i <= 2; i++) 
            {
                paintings.Add(new Painting
                {
                    Title = $"Картина {artist.Name}-{i}",
                    Year = 1900 + rnd.Next(0, 120),
                    Price = rnd.Next(10_000, 200_000),
                    Artist = artist
                });
            }
        }

        var exhibitions = new List<Exhibition>();
        for (int i = 1; i <= 15; i++)
            exhibitions.Add(new Exhibition { Name = $"Виставка #{i}", Location = i % 2 == 0 ? "Париж" : "Берлін" });

        foreach (var p in paintings)
        {
            p.Exhibitions = exhibitions.OrderBy(_ => rnd.Next()).Take(rnd.Next(1, 4)).ToList();
        }

        db.AddRange(artists);
        db.AddRange(paintings);
        db.AddRange(exhibitions);
        db.SaveChanges();
    }
}
class GalleryContext : DbContext
{
    public DbSet<Artist> Artists { get; set; }
    public DbSet<ArtistDetail> ArtistDetails { get; set; }
    public DbSet<Painting> Paintings { get; set; }
    public DbSet<Exhibition> Exhibitions { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=gallery.db");
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artist>()
            .HasOne(a => a.Details)
            .WithOne(d => d.Artist)
            .HasForeignKey<ArtistDetail>(d => d.ArtistId);

        //1:n
        modelBuilder.Entity<Painting>()
            .HasOne(p => p.Artist)
            .WithMany(a => a.Paintings)
            .HasForeignKey(p => p.ArtistId);

        //n:n
        modelBuilder.Entity<Painting>()
            .HasMany(p => p.Exhibitions)
            .WithMany(e => e.Paintings);
    }
}
class Artist
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public ArtistDetail Details { get; set; }
    public List<Painting> Paintings { get; set; }
}
class ArtistDetail
{
    public int Id { get; set; }
    public string Biography { get; set; }
    public string Style { get; set; }
    public int ArtistId { get; set; }
    public Artist Artist { get; set; }
}
class Painting
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public decimal Price { get; set; }
    public int ArtistId { get; set; }
    public Artist Artist { get; set; }
    public List<Exhibition> Exhibitions { get; set; }
}
class Exhibition
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public List<Painting> Paintings { get; set; }
}
