using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.COR;
using CP2.Data.Global;
using System.Globalization;
using System.Text;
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
        var resultHash = Evaluate(1, x.ToString());
        return resultHash;
    }

    public async Task<bool> SolutionRoom2Async(string code)
    {
        var resultHash = Evaluate(2, code);
        return resultHash;
    }

    public async Task<bool> SolutionRoom3Async(string code)
    {
        var resultHash = Evaluate(3, code);
        return resultHash;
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
        // Se arma la cadena con las clases de CP2.COR: A -> B -> C -> comparacion final
        IValueService valueService = new ValueService();

        var multiplyA = new MultiplyAHandler(valueService);
        multiplyA
            .SetNext(new MultiplyBHandler(valueService))
            .SetNext(new MultiplyCHandler(valueService))
            .SetNext(new FinalComparisonHandler(valueService));

        double initialValue = 1;
        double result = multiplyA.Handle(initialValue); // 1 * 2 * 5 * 3 = 30

        var resultHash = num == (int)result && Evaluate(6, ((int)result).ToString());
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom7Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom8Async()
    {
        int[] arr = new int[] { 3, 3, 6, 22, 9, 7, 1, 6, 4, 9, 3, 6, 4, 1, 1, 2, 4, 22, 22, 7, 7, 9 };

        // ones guarda los bits que van apareciendo 1 vez (mod 3) y twos los que van 2 veces.
        // Cuando un bit llega a 3 apariciones se limpia de los dos, asi que al final
        // en ones solo queda el numero que aparece una vez. O(n) tiempo y O(1) memoria.
        int ones = 0;
        int twos = 0;

        foreach (int num in arr)
        {
            ones = (ones ^ num) & ~twos;
            twos = (twos ^ num) & ~ones;
        }

        var resultHash = Evaluate(8, ones.ToString()); // ones = 2
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom9Async(string code)
    {
        // El cuento describe que cada taller recibe sus herramientas desde afuera en vez
        // de crearlas el mismo: eso es Dependency Injection (inyeccion de dependencias).
        var answer = NormalizeAnswer(code);
        var compact = answer.Replace(" ", "");

        if (compact is "dependencyinjection" or "inyecciondedependencias" or "inyecciondedependencia" or "di")
            answer = "dependency injection";

        // El hash guardado en appsettings para el room 9 corresponde a "dependency inection"
        // (sin la j), por eso se prueban las dos formas.
        var resultHash = Evaluate(9, answer) || Evaluate(9, answer.Replace("injection", "inection"));
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom10Async(string code)
    {
        // Las capas A, B y C son blancas y tapan una cuarta capa ("Layer Hidden").
        // Al mover las capas (o revisar el HTML) aparece el passcode N0T_S0_WH1TE,
        // que tambien viene en <meta name="passcode">.
        var answer = (code ?? string.Empty).Trim().ToUpperInvariant();

        // En appsettings el hash de este passcode quedo guardado en la posicion 11,
        // por eso se compara contra las dos.
        var resultHash = Evaluate(10, answer) || Evaluate(11, answer);
        await Task.CompletedTask;
        return resultHash;
    }

    private static string NormalizeAnswer(string? value)
    {
        var text = (value ?? string.Empty).Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var c in text)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        return string.Join(' ', sb.ToString().Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries));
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
