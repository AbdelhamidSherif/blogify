

using Blog.Infrastructure.Seed;
using Blog.Infrastructure.Persistence;
using System.Globalization;
using Microsoft.EntityFrameworkCore;


#region Seeding

Console.WriteLine("Try to seed.");
Console.WriteLine("Seeding started...");
await SeedData.SeedDb(new BlogDbContext());
Console.WriteLine("Seeding succeeded");

#endregion

const String CONNECTIONSTRING = " Server=(localdb)\\mssqllocaldb;Database=BlogDb;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<BlogDbContext>()
    .UseSqlServer(CONNECTIONSTRING)
    .Options;

await using (var context = CreateContext())
{
    await context.Database.EnsureCreatedAsync();
}





BlogDbContext CreateContext() => new();