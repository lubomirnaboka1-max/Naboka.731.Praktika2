using Airline.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Airline.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options):IdentityDbContext(options) {
 public DbSet<Airport> Airports => Set<Airport>(); public DbSet<Flight> Flights => Set<Flight>(); public DbSet<Booking> Bookings => Set<Booking>();
 protected override void OnModelCreating(ModelBuilder b){ base.OnModelCreating(b); b.Entity<Flight>().Property(x=>x.Price).HasPrecision(12,2); b.Entity<Flight>().HasOne(x=>x.Airport).WithMany().HasForeignKey(x=>x.AirportId).OnDelete(DeleteBehavior.Restrict); b.Entity<Booking>().HasIndex(x=>new{x.UserId,x.FlightId}).IsUnique(); b.Entity<Booking>().HasOne<Microsoft.AspNetCore.Identity.IdentityUser>().WithMany().HasForeignKey(x=>x.UserId); b.Entity<Airport>().HasData(new Airport{Id=1,Name="Варшава",Code="WAW"},new Airport{Id=2,Name="Краків",Code="KRK"}); b.Entity<Flight>().HasData(Enumerable.Range(1,15).Select(i=>new Flight{Id=i,AirportId=i%2+1,Number=$"AV{i:000}",Destination=new[]{"Прага","Рим","Париж"}[i%3],Departure=new DateTime(2027,1,10).AddDays(i),Price=1000+i*100,Seats=20}).ToArray()); }
}
