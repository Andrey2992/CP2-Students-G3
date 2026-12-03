using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.Data.Global;
using System.Text.Json;

namespace CP2.Core;

public interface IRoomsBusiness
{
    Task<bool> SolutionIndexAsync(string code);
    Task<bool> SolutionRoom1Async(int num);
    Task<bool> SolutionRoom2Async(string code);
    Task<bool> SolutionRoom3Async(string code);
    Task<bool> SolutionRoom4Async(string code);
    Task<bool> SolutionRoom5Async();
    Task<bool> SolutionRoom6Async(int num);
    Task<bool> SolutionRoom7Async(string code);
    Task<bool> SolutionRoom8Async();
    Task<bool> SolutionRoom9Async(string code);
    Task<bool> SolutionRoom10Async(string code);
    Task<bool> SolutionRoom11Async(string code);
    Task<bool> SolutionRoom12Async(string code);
    Task<bool> SolutionRoom13Async(string code);
    Task<bool> SolutionRoom14Async(string code);
    Task<bool> CanExitTheRoomsAsync();
}

public class RoomsBusiness(
    IRestProvider restProvider,
    SecureHashService secureHashService,
    IReadOnlyDictionary<int, string> roomConfigs) : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
{
    private readonly IRestProvider _restProvider = restProvider;

    public async Task<bool> SolutionTestAsync(string code)
    {
        // solucion aqui
        code = "test";

        // Respuesta es, valor de code = TANTO
        // codiguito aqui
        // lalalala lalalala
        // code = resultado de lalalal

        for (int i = 0; i < 10000; i++)
        {
            for (int j = 0; j < 2000; j++)
            {
                if (i == j)
                {
                    code = $"{i == j}";
                    break;
                }
            }
        }

        var resultHash = Evaluate(0, code);
        //var resultApi = await CallApiAsync("test", code);
        return (resultHash); // && resultApi);
    }

    public async Task<bool> SolutionIndexAsync(string code)
    {
        // solucion aqui
        var resultHash = Evaluate(0, code);
        //var resultApi = await CallApiAsync("test", code);
        return (resultHash);// && resultApi);
    }

    public async Task<bool> SolutionRoom1Async(int x)
    {        
        // resuelven 
        //var resultHash = Evaluate(1, x);
        //var resultApi = await CallApiAsync("test", x);
        //return (resultHash && resultApi);
        return true;
    }

    public async Task<bool> SolutionRoom2Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom3Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom4Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom5Async()
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom6Async(int num)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom7Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom8Async()
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom9Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom10Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom11Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom12Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom13Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom14Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> CanExitTheRoomsAsync()
    {
        // Same 15-puzzle payload as Views/Rooms/Room15.cshtml (id + Caesar glyph + binary).
        var tiles = new (int Id, char Sig, string Enc)[]
        {
            (15, 'Z', "01011010"),
            (3,  'L', "01001100"),
            (8,  'R', "01010010"),
            (1,  'H', "01001000"),
            (12, 'S', "01010011"),
            (6,  'R', "01010010"),
            (10, 'Q', "01010001"),
            (4,  'W', "01010111"),
            (14, 'R', "01010010"),
            (7,  'H', "01001000"),
            (11, 'Q', "01010001"),
            (2,  '[', "01011011"),
            (13, 'R', "01010010"),
            (9,  'U', "01010101"),
            (5,  'G', "01000111")
        };

        const int secretApiShift = 3;

        var code = new string(
            tiles
                .OrderBy(tile => tile.Id)
                .Take(4)
                .Select(tile => (char)Convert.ToInt32(tile.Enc, 2))
                .Select(glyph => (char)(glyph - secretApiShift))
                .ToArray()
        ).ToLowerInvariant();

        var resultHash = Evaluate(15, code);
        await Task.CompletedTask;
        return resultHash;
    }
}
