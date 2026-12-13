using Airline.Data;
using Airline.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDefaultIdentity<IdentityUser>(o=>{o.SignIn.RequireConfirmedAccount=false;o.Password.RequiredLength=8;}).AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddScoped<IFlightService,FlightService>();
builder.Services.AddRazorPages(o=>{foreach(var folder in new[]{"/Flights","/Airports"}) foreach(var page in new[]{"Create","Edit","Delete"}) o.Conventions.AuthorizePage(folder+"/"+page,"AdminOnly");o.Conventions.AuthorizePage("/Bookings");});
builder.Services.AddAuthorization(o=>o.AddPolicy("AdminOnly",p=>p.RequireRole("Admin")));
builder.Services.ConfigureApplicationCookie(o=>{o.LoginPath="/Account/Login";o.AccessDeniedPath="/Account/Denied";});
var app=builder.Build();
app.UseExceptionHandler("/Error");
app.UseStatusCodePagesWithReExecute("/StatusCode","?code={0}");
app.UseStaticFiles();app.UseRouting();app.UseAuthentication();app.UseAuthorization();app.MapRazorPages();
using(var scope=app.Services.CreateScope()){
 var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); await db.Database.EnsureCreatedAsync();
 var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
 foreach(var role in new[]{"Admin","User"}) if(!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
 var email=builder.Configuration["Seed:AdminEmail"];var password=builder.Configuration["Seed:AdminPassword"];
 if(!string.IsNullOrEmpty(email)&&!string.IsNullOrEmpty(password)){var u=await users.FindByEmailAsync(email);if(u==null){u=new IdentityUser{UserName=email,Email=email,EmailConfirmed=true};var result=await users.CreateAsync(u,password);if(!result.Succeeded) throw new InvalidOperationException(string.Join("; ",result.Errors.Select(e=>e.Description)));}await users.AddToRoleAsync(u,"Admin");}
}
app.Run();