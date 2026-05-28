using CirkusLuna.Models;
using CirkusLuna.Repositories;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;
using CirkusLuna.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
//  kode test
// 1. Customer && Artist: Person test
Customer customer1 = new Customer(
    1,
    "Ali",
    "ali@email.com",
    "12345678"
);

Console.WriteLine(customer1.GetInfo());
//  forventede output: 1 - ALi -ali@email.com - animal specialist

Artist artist1 = new Artist(
    1,
    "Mike",
    "mike@email.com",
    "animal specialist"
);
// 2 show.cs test
Show show1 = new Show(
    1,
    "Roskilde",
    DateTime.Now.AddDays(10)    
);


show1.AddArtist(artist1);

Console.WriteLine(show1.GetShowInfo());
// forventede output:  Roskilde - [dato 10 dage fra nu]
Console.WriteLine(artist1.GetInfo());
// forventede output: 1 - Mike - mike@email.com - animal specialist

// 3. Billettype.cs && Reservation.cs test
Reservation reservation1 = new Reservation(
    1,
    customer1,
    show1,
    3,  // eller 151 for at se exception 
    BilletType.Deluxe
);
// 4. Reservation.cs && ReservationRepository.cs : IRepository.cs test
Console.WriteLine(reservation1.GetReservationInfo());
// forventede output: Ali reserved 3 tickets for Roskilde

ReservationRepository reservationRepository =
    new ReservationRepository();

reservationRepository.Add(reservation1);

Reservation foundReservation =
    reservationRepository.GetById(1);

Console.WriteLine(foundReservation.GetReservationInfo());
// forventede output Ali reserved 3 tickets for roskilde den henter en reservetation udefra Id 1
// som også er key=1 fra dictionary hvilket er anderledes fordi vi gør brug af GetbyId metoden selvom output er det samme som 
// med Console.WriteLine(reservation1.GetReservationInfo()); da de bruger samme informationer men metoden er anderledes
// 5. ReservationService :Reservation test
ReservationService reservationService =
    new ReservationService();

try
{
    reservationService.ValidateReservation(reservation1);

    Console.WriteLine("Reservation is valid");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);

}
// forventede output enten "Reservation is valid" eller "Too many tickets. Maximum is 150.")|| "Cannot reserve tickets for past shows."
// for at teste exception skift reservation1 tickets til 151 istedet for 3 begge virker

// 6. ShowRepository:Show.cs  Test
ShowRepository showRepository =
    new ShowRepository();

showRepository.Add(show1);

Show show2 = new Show(
    2,
    "Odense",
    DateTime.Now.AddDays(5)
);

showRepository.Add(show2);

List<Show> foundShows =
    showRepository.SearchByCity("Roskilde");

foreach (Show show in foundShows)
{
    Console.WriteLine(show.GetShowInfo());
}
// forventede output: Roskilde - [dato 10 dage fra nu] Fordi metoden kun finder show1 som er i Roskilde også giver den info for hvonår showet er

// 7. ShowRepository: SortShowsBycity

List<Show> sortedShows =
    showRepository.SortShowsByCity();

foreach (Show show in sortedShows)
{
    Console.WriteLine(show.City);
}
// forvente output   Odense Roskilde

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
