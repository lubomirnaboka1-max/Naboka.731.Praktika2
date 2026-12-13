using Airline.Data;using Airline.Models;using Microsoft.EntityFrameworkCore;
namespace Airline.Services;
public interface IFlightService { Task<List<Flight>> List(string? search,int? airport,string? sort,int page); Task<int> Count(string? search,int? airport); Task<Flight?> Get(int id); Task Save(Flight flight); Task Delete(int id); }
public class FlightService(AppDbContext db,ILogger<FlightService> log,IConfiguration config):IFlightService {
 IQueryable<Flight> Query(string? search,int? airport){var q=db.Flights.Include(x=>x.Airport).AsNoTracking().AsQueryable();if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.Number.Contains(search)||x.Destination.Contains(search));if(airport.HasValue)q=q.Where(x=>x.AirportId==airport);return q;}
 public Task<int> Count(string? search,int? airport)=>Query(search,airport).CountAsync();
 public Task<List<Flight>> List(string? search,int? airport,string? sort,int page){var q=Query(search,airport);return (sort=="price"?q.OrderBy(x=>(double)x.Price):q.OrderBy(x=>x.Departure)).ThenBy(x=>x.Id).Skip((Math.Max(1,page)-1)*config.GetValue("Paging:PageSize",10)).Take(config.GetValue("Paging:PageSize",10)).ToListAsync();}
 public async Task<Flight?> Get(int id){var f=await Query(null,null).FirstOrDefaultAsync(x=>x.Id==id);if(f==null)log.LogWarning("Рейс {Id} не знайдено",id);return f;}
 public async Task Save(Flight f){if(f.Id==0)db.Add(f);else db.Update(f);await db.SaveChangesAsync();log.LogInformation("Збережено рейс {Id}",f.Id);}
 public async Task Delete(int id){var f=await db.Flights.FindAsync(id);if(f==null){log.LogWarning("Рейс {Id} не знайдено",id);return;}db.Remove(f);await db.SaveChangesAsync();log.LogInformation("Видалено рейс {Id}",id);}
}