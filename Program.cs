using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ParkingLot.Data;
using ParkingLot.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<EntriesRepository>();
builder.Services.AddScoped<ExitsRepository>();

var app = builder.Build();

app.UseCors("AllowFrontend");
app.UseRouting();

app.MapGet("/get_all_users", ([FromServices] UserRepository repo) => Results.Ok(repo.GetAllUsers()));

app.MapGet("/users/{id}", ([FromServices] UserRepository repo, int id) =>
{
    var user = repo.GetById(id);
    return user is not null ? Results.Ok(user) : Results.NotFound();
});

app.MapPost("/users", ([FromBody] User user, [FromServices] UserRepository repo) =>
{
    bool created = repo.Create(user);

    Console.WriteLine("respuesta: " + created);

    if (created)
    {
        return Results.Created($"/users/{user.UserId}", new { created = true });
    }
    else
    {
        return Results.Created($"/users/{user.UserId}", new { created = false, message = "This email is already registered" });
    }
});

app.MapPut("/update_simple_user_info", ([FromServices] UserRepository repo, [FromBody] User user) =>
{
    repo.UpdateSimpleUserInfo(user);
    return Results.NoContent();
});

app.MapDelete("/users/{id}", ([FromServices] UserRepository repo, int id) =>
{
    repo.DeleteUsers(id);
    return Results.NoContent();
});

app.MapPost("/login", ([FromBody] LoginRequest creds, [FromServices] UserRepository repo) =>
{
    var user = repo.LoginByEmailAndPass(creds.Email, creds.Password);

    if (user is null)
        return Results.Unauthorized();

    return Results.Ok(user);
});

app.MapGet("/vehicles/{id}", ([FromServices] VehicleRepository repo, int id) =>
{
    return Results.Ok(repo.GetVehiclesByOwnerId(id));
});

app.MapGet("/vehicle_types", ([FromServices] VehicleRepository repo) => Results.Ok(repo.GetAllVehicleTypes()));

app.MapPost("/add_vehicle", ([FromBody] Vehicle creds, [FromServices] VehicleRepository repo) =>
{
    int? newVehicleId = repo.AddVehicle(creds.LicensePlate, creds.VehicleTypeId, creds.OwnerId);

    if (newVehicleId.HasValue)
    {
        return Results.Created($"/add_vehicle/{newVehicleId.Value}", new
        {
            created = true,
            vehicle_id = newVehicleId.Value
        });
    }
    else
    {
        return Results.BadRequest(new { created = false, message = "The vehicle wasn't created" });
    }
});

app.MapGet("/get_vehicles_by_user/{userId}", ([FromServices] VehicleRepository repo, int userId) =>
{
    var vehicles = repo.GetVehiclesByUser(userId);
    return Results.Ok(vehicles);
});

app.MapGet("/get_vehicle_by_id/{vehicleId}", ([FromServices] VehicleRepository repo, int vehicleId) =>
{
    var vehicle = repo.GetVehicleById(vehicleId);
    if (vehicle is null)
    {
        return Results.NoContent();
    }

    return Results.Ok(vehicle);
});

app.MapPost("/add_entry", ([FromBody] Entries creds, [FromServices] EntriesRepository repo) =>
{
    var entry = repo.AddEntry(creds.VehicleId, creds.UserId, creds.EntryGateNumber);

    if (entry is null)
    {
        return Results.NoContent();
    }

    return Results.Ok(entry);
});

app.MapGet("/get_last_entry_by_vehicle_id/{vehicle_id}", ([FromServices] EntriesRepository repo, int vehicle_id) =>
{
    var entry = repo.GetLastEntryByVehicleId(vehicle_id);

    if (entry is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(entry);
});

app.MapPost("/add_exit", ([FromBody] Exits creds, [FromServices] ExitsRepository repo) =>
{
    var exit = repo.AddExit(creds.VehicleId, creds.UserId, creds.ExitGateNumber, creds.Folio, creds.EntryDate);

    if (exit is null)
    {
        return Results.BadRequest();
    }

    return Results.Ok(exit);
});

app.MapGet("/spent_per_day_by_user_id/{user_id}/{startDate}/{endDate}", ([FromServices] ExitsRepository repo, int user_id, DateTime startDate, DateTime endDate) =>
{
    var exit = repo.SpentByUserAndPeriod(user_id, startDate, endDate);

    return Results.Ok(exit);
});

app.MapGet("/get_entries_per_day/{userID}/{startDate}/{endDate}", ([FromServices] EntriesRepository repo, int userID, DateTime startDate, DateTime endDate) =>
{
    var entries = repo.GetEntriesPerDay(userID, startDate, endDate);

    return Results.Ok(entries);
});

app.MapGet("/entries_by_vehicle_type/{userID}/{startDate}/{endDate}", ([FromServices] EntriesRepository repo, int userID, DateTime startDate, DateTime endDate) =>
{
    var entries = repo.GetEntriesByVehicleType(userID, startDate, endDate);

    return Results.Ok(entries);
});

app.MapPut("/update_user_photo", ([FromServices] UserRepository repo, [FromBody] User user) =>
{
    repo.UpdateUserPhoto(user.UserId, user.Photo);
    return Results.Ok();
});

app.MapPut("/update_user_password", ([FromServices] UserRepository repo, [FromBody] User user) =>
{
    repo.UpdateUserPassword(user.UserId, user.Password);
    return Results.Ok();
});

app.MapGet("/get_all_entries_per_day/{startDate}/{endDate}", ([FromServices] EntriesRepository repo, DateTime startDate, DateTime endDate) =>
{
    var entries = repo.GetAllEntriesPerDay(startDate, endDate);

    return Results.Ok(entries);
});

app.MapGet("/get_all_entries_by_vehicle_type/{startDate}/{endDate}", ([FromServices] EntriesRepository repo, DateTime startDate, DateTime endDate) =>
{
    var entries = repo.GetAllEntriesByVehicleType(startDate, endDate);

    return Results.Ok(entries);
});

app.MapGet("/spent_all_by_period/{startDate}/{endDate}", ([FromServices] ExitsRepository repo, DateTime startDate, DateTime endDate) =>
{
    var spents = repo.SpentAllByPeriod(startDate, endDate);

    return Results.Ok(spents);
});

app.MapGet("/get_all_vehicles", ([FromServices] VehicleRepository repo) =>
{
    var vehicles = repo.GetAllVehicles();

    return Results.Ok(vehicles);
});

app.MapDelete("/delete_vehicle/{vehicleId}", ([FromServices] VehicleRepository repo, int vehicleId) =>
{
    repo.DeleteVehicle(vehicleId);

    return Results.Ok();
});

app.MapPut("/change_main_role", ([FromServices] UserRepository repo, [FromBody] User user) =>
{
    repo.ChangeMainRole(user.UserId, user.MainRole);

    return Results.Ok();
});


app.Run();
