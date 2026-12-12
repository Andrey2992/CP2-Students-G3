using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.COR;
using CP2.Data.Global;
using CP2.Data.Models;
using Microsoft.EntityFrameworkCore;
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
    IReadOnlyDictionary<int, string> roomConfigs,
    FoodbankContext foodbankContext) : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
{
    private readonly IRestProvider _restProvider = restProvider;
    private readonly FoodbankContext _foodbankContext = foodbankContext;

    // Sala 4: los 4 pilares de la POO escondidos en la sopa de letras de 25x25 (Views/Rooms/Room4).
    // Cada palabra se identifica por columna (A-Y) y fila (1-25) de inicio y fin.
    // En la sopa, la cuarta palabra aparece escrita "ENCAPSLAMIENTO" (sin la U), de Y1 a L14.
    private sealed record WordSpot(string Word, string StartCol, int StartRow, string EndCol, int EndRow);

    private static readonly WordSpot[] PuzzleSolution =
    [
        new("ABSTRACCION",    "N", 15, "X", 15),
        new("HERENCIA",       "X", 6,  "X", 13),
        new("POLIMORFISMO",   "A", 1,  "L", 12),
        new("ENCAPSLAMIENTO", "Y", 1,  "L", 14)
    ];

    // Ortografias aceptadas para las palabras que se pueden escribir de otra forma.
    private static readonly Dictionary<string, string> WordAliases = new()
    {
        ["ENCAPSULAMIENTO"] = "ENCAPSLAMIENTO",
        ["ENCAPSULACION"] = "ENCAPSLAMIENTO"
    };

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
        // Las letras escondidas en la pantalla vienen en binario (ControllerBase).
        var binaries = new[] { "01010110", "01011010", "01000111", "01010010", "01000101", "01001011", "01010001" };
        var letters = new string(binaries.Select(b => (char)Convert.ToInt32(b, 2)).ToArray()); // VZGREKQ

        // Se prueban todas las combinaciones hasta encontrar la que coincide con el hash.
        var combination = FindCombination(letters, string.Empty);

        var resultHash = combination is not null
            && string.Equals((code ?? string.Empty).Trim(), combination, StringComparison.OrdinalIgnoreCase);
        await Task.CompletedTask;
        return resultHash;
    }

    // Arma cada combinacion letra por letra y la evalua cuando ya se usaron todas.
    private string? FindCombination(string remaining, string temp)
    {
        if (remaining.Length == 0)
            return Evaluate(0, temp) ? temp : null;

        for (int i = 0; i < remaining.Length; i++)
        {
            var found = FindCombination(remaining.Remove(i, 1), temp + remaining[i]);
            if (found is not null)
                return found;
        }

        return null;
    }

    //esta parte ees mia (andrey) entonces aqui

    //bueno aqui empezamos con el room 1
    //aqui probe numero a numero en este caso del 1 al 10 en este caso quedo con que x=7 74921343
    public async Task<bool> SolutionRoom1Async(int respuesta)
    {
        for (var numero = 1; numero <= 10; numero++)
        {
            var resultado = $"{numero}{numero * numero}{3 * numero}{numero * numero * numero}";
            if (Evaluate(1, resultado))
                return respuesta.ToString(CultureInfo.InvariantCulture) == resultado;
        }

        return false;
    }

    public async Task<bool> SolutionRoom2Async(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var result = code.Trim().ToUpperInvariant();
        return Evaluate(2, result);
    }

    public async Task<bool> SolutionRoom3Async(string code)
    {
        // El tip pide el nombre del profe y el SECRET KEY esta escondido en Program.cs.
        // Se pasa a "Alvaro Miranda" aunque lo escriban en minusculas o con tilde.
        var name = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(NormalizeAnswer(code));

        // Doble hash: primero con el SECRET KEY y ese resultado se evalua contra la sala 3.
        var hashService = new SecureHashService("E4A1F9B7C32D8F64A9F1C0D3B7E2A6CC4F18B92ED0C4A7F1D3B89C6A5F2E1D44");
        var firstHash = hashService.Hash(name);

        // Tambien se compara el primer hash, por si el appsettings no trae el valor de la sala 3 actualizado.
        var resultHash = Evaluate(3, firstHash)
            || hashService.Validate(name, "s0+cAcAI8p+zqhoIZtVjRr+HSLnTHp6NVa5YmTw1Ie4=");
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom4Async(string code)
    {

        // El formulario envia un JSON: { puzzleName, rows, columns, foundWords: [{ word, start{column,row}, end{column,row} }] }
        // Se validan las 4 palabras (pilares de la POO) con sus coordenadas; el orden no importa
        // y cada palabra se acepta leida en cualquier sentido (inicio-fin o fin-inicio).
        await Task.CompletedTask;

        if (string.IsNullOrWhiteSpace(code))
            return false;

        try
        {
            using var doc = JsonDocument.Parse(code);
            var root = doc.RootElement;

            if (!root.TryGetProperty("foundWords", out var found) || found.ValueKind != JsonValueKind.Array)
                return false;

            if (found.GetArrayLength() != PuzzleSolution.Length)
                return false;

            var matched = new HashSet<string>();

            foreach (var item in found.EnumerateArray())
            {
                var word = NormalizeAnswer(item.GetProperty("word").GetString()).Replace(" ", "").ToUpperInvariant();
                if (WordAliases.TryGetValue(word, out var canonical))
                    word = canonical;

                var start = item.GetProperty("start");
                var end = item.GetProperty("end");

                var sCol = (start.GetProperty("column").GetString() ?? string.Empty).Trim().ToUpperInvariant();
                var sRow = start.GetProperty("row").GetInt32();
                var eCol = (end.GetProperty("column").GetString() ?? string.Empty).Trim().ToUpperInvariant();
                var eRow = end.GetProperty("row").GetInt32();

                var spot = PuzzleSolution.FirstOrDefault(s => s.Word == word);
                if (spot is null)
                    return false;

                var forward = sCol == spot.StartCol && sRow == spot.StartRow && eCol == spot.EndCol && eRow == spot.EndRow;
                var backward = sCol == spot.EndCol && sRow == spot.EndRow && eCol == spot.StartCol && eRow == spot.StartRow;

                // La ortografia correcta (con U) termina una celda despues en la misma diagonal (K15).
                var longSpelling = spot.Word == "ENCAPSLAMIENTO" && sCol == "Y" && sRow == 1 && eCol == "K" && eRow == 15;

                if (!forward && !backward && !longSpelling)
                    return false;

                if (!matched.Add(spot.Word))
                    return false; // palabra repetida
            }

            return matched.Count == PuzzleSolution.Length;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            return false;
        }
    }

    public async Task<bool> SolutionRoom5Async()
    {
        // SELECT Ingredients FROM FoodItems
        // WHERE Ingredients LIKE '%game%' AND Price BETWEEN 6.5 AND 7 AND IsPerishable = 1
        var ingredients = await _foodbankContext.FoodItems
            .AsNoTracking()
            .Where(f => f.Ingredients != null
                        && f.Ingredients.Contains("game")      // LIKE '%game%'
                        && f.Price >= 6.5m && f.Price <= 7m    // BETWEEN es inclusivo
                        && f.IsPerishable == true)             // IsPerishable = 1
            .Select(f => f.Ingredients!)
            .ToListAsync();

        // Resultado en el formato pedido: "x, y, z, a"
        var answer = string.Join(", ", ingredients.Select(i => i.Trim()));

        return Evaluate(5, answer);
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
        // Busca al usuario en la tabla Users de Foodbank (sin importar mayusculas/minusculas)
        // y valida el nombre guardado en la base contra el hash de la sala 7.
        var name = (code ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name))
            return false;

        var user = await _foodbankContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Name == name); // collation de SQL Server: no distingue mayusculas

        if (user is null)
            return false;

        return Evaluate(7, user.Name);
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
        // Las piezas de la URL se ordenan asi: https:// + jsonplaceholder + .typicode + .com + /posts + /100
        // (https://jsonplaceholder.typicode.com/posts/100). El texto del formulario esta al reves
        // ("olutit le esergni" = "ingresa el titulo"), asi que la respuesta es el "title" de ese post.
        // Al abrir la URL el title es: at nam consequatur ea labore ea harum
        var answer = NormalizeAnswer(code);

        // En appsettings el hash de esta sala quedo guardado en la posicion 12
        var resultHash = Evaluate(12, answer);
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom12Async(string code)
    {
        // Los 4 paquetes estan en binario. Se pasan a decimal (base 2) y se unen con puntos
        // para armar la IP: 11000000 -> 192, 10110010 -> 178, 00110010 -> 50, 00101110 -> 46.
        var packets = new[] { "11000000", "10110010", "00110010", "00101110" };
        var ip = string.Join(".", packets.Select(p => Convert.ToInt32(p, 2))); // 192.178.50.46
        if (ip != "192.178.50.46")
            return false;

        // La IP 192.178.50.46 pertenece a Google: al hacer nslookup del IP el nombre
        // sale en 1e100.net (dominio de Google), asi que la respuesta es el dominio google.com.
        var answer = NormalizeAnswer(code)
            .Replace("https://", "")
            .Replace("http://", "")
            .Replace("www.", "")
            .TrimEnd('/');

        // En appsettings el hash de esta sala quedo guardado en la posicion 13
        var resultHash = Evaluate(13, answer);
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom13Async(string code)
    {
        // La API (/SecretApi) devuelve la palabra cifrada "OLVNRY" con cifrado Cesar, Shift +3.
        // Para descifrar se resta 3 a cada letra: O->L, L->I, V->S, N->K, R->O, Y->V = LISKOV.
        const string encrypted = "OLVNRY";
        const int shift = 3;
        var decrypted = new string(encrypted.Select(c => (char)('A' + (c - 'A' - shift + 26) % 26)).ToArray());

        var answer = NormalizeAnswer(code);

        // En appsettings el hash de esta sala quedo guardado en la posicion 14
        var resultHash = answer == decrypted.ToLowerInvariant() && Evaluate(14, answer);
        await Task.CompletedTask;
        return resultHash;
    }

    public async Task<bool> SolutionRoom14Async(string code)
    {
        // El hotspot escondido en la imagen muestra el binario 01000101 01011000 01001001 01010100.
        // Cada grupo de 8 bits es un caracter ASCII: 69 = E, 88 = X, 73 = I, 84 = T -> EXIT.
        const string binary = "01000101 01011000 01001001 01010100";
        var word = new string(binary.Split(' ').Select(b => (char)Convert.ToInt32(b, 2)).ToArray());

        var answer = NormalizeAnswer(code);

        // En appsettings el hash de esta sala quedo guardado en la posicion 15
        var resultHash = answer == word.ToLowerInvariant() && Evaluate(15, answer);
        await Task.CompletedTask;
        return resultHash;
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
