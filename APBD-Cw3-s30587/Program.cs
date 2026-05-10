using APBD_Cw3_s30587.Models;
using APBD_Cw3_s30587.Services;
using APBD_Cw3_s30587.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddTransient<IRoomService, RoomService>();
builder.Services.AddTransient<IReservationService, ReservationService>();

var app = builder.Build();


Room room1 = new Room(
    "Conference Alpha",
    "A1",
    1,
    20,
    true,
    true
);

Room room2 = new Room(
    "Meeting Beta",
    "B2",
    2,
    10,
    false,
    true
);

Room room3 = new Room(
    "Training Gamma",
    "C1",
    3,
    35,
    true,
    true
);

Room room4 = new Room(
    "Workshop Delta",
    "D4",
    4,
    50,
    true,
    true
);

Room room5 = new Room(
    "Boardroom Epsilon",
    "E3",
    5,
    15,
    false,
    false
);

Reservation reservation1 = new Reservation(
    room1,
    "Alice Johnson",
    "Project Kickoff Meeting",
    new DateTime(2026, 5, 12),
    new DateTime(2026, 5, 12, 9, 0, 0),
    new DateTime(2026, 5, 12, 10, 30, 0),
    ReservationStatus.CONFIRMED
);

Reservation reservation2 = new Reservation(
    room2,
    "Bob Smith",
    "Weekly Team Sync",
    new DateTime(2026, 5, 13),
    new DateTime(2026, 5, 13, 11, 0, 0),
    new DateTime(2026, 5, 13, 12, 0, 0),
    ReservationStatus.CANCELED
);

Reservation reservation3 = new Reservation(
    room3,
    "Charlie Brown",
    "Client Presentation",
    new DateTime(2026, 5, 14),
    new DateTime(2026, 5, 14, 14, 0, 0),
    new DateTime(2026, 5, 14, 15, 30, 0),
    ReservationStatus.PLANNED
);

Reservation reservation4 = new Reservation(
    room4,
    "Diana Wilson",
    "Workshop: Clean Architecture",
    new DateTime(2026, 5, 15),
    new DateTime(2026, 5, 15, 16, 0, 0),
    new DateTime(2026, 5, 15, 18, 0, 0),
    ReservationStatus.CONFIRMED
);
Console.WriteLine(Reservation.GetReservations().Count);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/openapi/v1.json", "v1");   
    });
}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();