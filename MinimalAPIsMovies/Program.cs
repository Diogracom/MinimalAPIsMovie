using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.OutputCaching;
using MinimalAPIsMovies.Entities;
using MinimalAPIsMovies.Repositories;

var builder = WebApplication.CreateBuilder(args);

//Services Zone - BEGIN

builder.Services.AddCors( options => 
{
    options.AddDefaultPolicy(configuration =>
    {
        configuration.WithOrigins(builder.Configuration["allowedOrigins"]!).AllowAnyMethod().AllowAnyHeader();
    });

    options.AddPolicy("free", configuration =>
    {
        configuration.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddOutputCache();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IGenresRepository, GenresRepository>();
var lastName = builder.Configuration.GetValue<string>("lastName");

//Services Zone - END
var app = builder.Build();


//Middleware Zone - BEGIN

app.UseCors();

app.UseOutputCache();

if (builder.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("/", () => "Hello World!" + lastName);

app.MapGet("/genres", async (IGenresRepository genresRepository) =>
{
      return await genresRepository.GetAll();
}).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("genre-get"));

app.MapGet("/genres/{id:int}", async (int id, IGenresRepository genresRepository) =>
{
    var genres = await genresRepository.GetById(id);
    
    if(genres == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(genres);
});

app.MapPost("/genres", async (Genre genre, IGenresRepository genresRepository, IOutputCacheStore outputCacheStore) =>
{
    await genresRepository.Create(genre);
    await outputCacheStore.EvictByTagAsync("genre-get", default);
    return TypedResults.Created($"/genres/{genre.Id}", genre);
});

app.MapPut("/genres/{id:int}", async (int id, Genre genre, IGenresRepository repository, IOutputCacheStore outputCacheStore) =>
{
    var exist = await repository.Exists(id);

    if (!exist)
    {
        return Results.NotFound();
    }

    await repository.Update(genre);
    await outputCacheStore.EvictByTagAsync("genre-get", default);
    return Results.NoContent();
});

//Middleware Zone - END 
app.Run();
