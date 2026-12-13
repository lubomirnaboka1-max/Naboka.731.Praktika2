using System.ComponentModel.DataAnnotations;
namespace Airline.Models;
public class Airport {
 public int Id {get;set;}
 [Required, StringLength(100), Display(Name="Аеропорт")] public string Name {get;set;}="";
 [Required, StringLength(3, MinimumLength=3)] public string Code {get;set;}="";
}
public class Flight {
 public int Id {get;set;}
 [Required, StringLength(20), Display(Name="Номер рейсу")] public string Number {get;set;}="";
 [Required, StringLength(100), Display(Name="Напрямок")] public string Destination {get;set;}="";
 [Display(Name="Виліт")] public DateTime Departure {get;set;}=DateTime.Now.AddDays(1);
 [Range(1,100000), Display(Name="Ціна")] public decimal Price {get;set;}
 [Range(0,500), Display(Name="Вільні місця")] public int Seats {get;set;}
 [Range(1,int.MaxValue)] public int AirportId {get;set;}
 public Airport? Airport {get;set;}
}
public class Booking { public int Id {get;set;} public int FlightId {get;set;} public Flight? Flight {get;set;} public string UserId {get;set;}=""; }
