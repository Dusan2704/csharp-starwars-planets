using System.Numerics;
using System.Text.Json;

using StarWarsPlanetsStats.NewFolder;
using StarWarsPlanetStats.DTOs;
using StarWarsPlanetStats.NewFolder;

try
{
    await new StarWarsPlanetsStatsApp(
        new ApiDataReader(),
        new MockStarWarsApiDataReader()).Run();
}

catch(Exception ex)
{
    Console.WriteLine("An error occured. " +
        "Exception message: " + ex.Message);
}
Console.WriteLine("press any key for exit");
Console.ReadKey();



public class StarWarsPlanetsStatsApp
{
    private readonly IApiDataReader _apiDataReader;

    public StarWarsPlanetsStatsApp(IApiDataReader apiDataReader, IApiDataReader secondaryapiDataReader)
    {
        _apiDataReader = apiDataReader;
        _secondaryapiDataReader = secondaryapiDataReader;
    }

    private readonly IApiDataReader _secondaryapiDataReader;
    public async Task Run()
    {
        string? json = null;
        try
        {
            
            json = await _apiDataReader.Read("https://swapi.info/api/", "planets/");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine("API request was unsuccessful." +
                 "Switching to mock data." +
                 "Exceotion message: " + ex.Message);
        }
        if (json != null)
        {
           
            json = await _secondaryapiDataReader.Read("https://swapi.info/api/", "planets/");
        }
        var root = JsonSerializer.Deserialize<Root>(json);

        var planets= ToPlanets(root);

        foreach(var planet in planets)
        {
            Console.WriteLine(planet);
        }

        var propertyNamesToSelectorsMapping=
            new Dictionary<string, Func<Planet, int?>>
            {
                ["population"]=planet=>planet.Population,
                ["diameter"] = planet => planet.Diameter,
                ["surface water"] = planet => planet.SurfaceWater

            };
        Console.WriteLine();
        Console.WriteLine("The statistic of which property would you " +
            "like to see?");
        Console.WriteLine(string.Join(Environment.NewLine,propertyNamesToSelectorsMapping.Keys));

        var userChoice=Console.ReadLine();
        if (userChoice is null || !propertyNamesToSelectorsMapping.ContainsKey(userChoice))
        {
              
            
                Console.WriteLine("Invalid choice.");
            
        }

        else
        {
            ShowStatisc(planets,
                userChoice,
                propertyNamesToSelectorsMapping[userChoice]);
        }
        

    }

    private static void ShowStatisc(
        IEnumerable<Planet>planets,
        string propertyName,
        Func<Planet, int?> propertySelector)
    {
        ShowStatisc(
            "Max",
            planets.MaxBy(propertySelector),
            propertySelector, propertyName);

        ShowStatisc(
            "Min",
            planets.MinBy(propertySelector),
            propertySelector, propertyName);

    
    }

    private static void ShowStatisc(string descriptor, 
        Planet selectedPlanet,
        Func<Planet, int?> propertySelector, 
        string propertyName)
    {
       
        Console.WriteLine($"{descriptor}{propertyName} is: " +
            $"{propertySelector(selectedPlanet)}" +
            $"(planet: {selectedPlanet.Name})");

    }

    private static IEnumerable<Planet> ToPlanets(Root? root)
    {
        if(root == null)
        {
            throw new ArgumentNullException(nameof(root));  
        }
        var planets= new List<Planet>();
        foreach (var planetDto in root.Results)
        {
            Planet planet =(Planet)planetDto;
            planets.Add(planet);
        }
        
            
        
        return planets;
    }
}
public readonly record struct Planet
{
    public string Name { get; }
    public int Diameter { get; }

    public int? SurfaceWater {  get; }
    public int? Population {  get; }

    public Planet(
        string name,
        int diameter,
        int? surfaceWater,
        int? population)
    {
        if(name is null)
        {
            throw new ArgumentNullException(nameof(name));
        }
        Name = name;
        Diameter = diameter;
        SurfaceWater = surfaceWater;
        Population = population;
    }
    public static explicit operator Planet(Result planetDto)
    {
        var name = planetDto.Name;
        var diameter = int.Parse(planetDto.Diameter);

        int? population = planetDto.Population.ToIntOrNull();
        int? surfaceWater = planetDto.SurfaceWater.ToIntOrNull();

        return new Planet (name, diameter, surfaceWater, population);
    }
}

public static class StringExtension
{


    public static int? ToIntOrNull(this string? input)
    {

        int? result = null;
        if (int.TryParse(input, out int resultParsed))
        {
            result = resultParsed;
        }
        return result;
}
}