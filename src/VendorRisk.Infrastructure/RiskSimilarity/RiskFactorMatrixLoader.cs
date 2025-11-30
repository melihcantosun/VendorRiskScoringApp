using System.Collections.Frozen;
using System.Text.Json;

namespace VendorRisk.Infrastructure.RiskSimilarity;

public static class RiskFactorMatrixLoader
{
    public sealed record MatrixRoot(
        Dictionary<string, Dictionary<string, Dictionary<string, double>>> Categories
    );

    public static FrozenDictionary<string, FrozenSet<string>> LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Matrix file not found at: {path}");

        var json = File.ReadAllText(path);

        var root = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, double>>>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (root is null)
            throw new InvalidOperationException("Matrix JSON empty or invalid.");

        Dictionary<string, HashSet<string>> flat = new();

        foreach (var category in root)
        {
            foreach (var riskItem in category.Value)
            {
                var key = riskItem.Key;

                if (!flat.ContainsKey(key))
                    flat[key] = new HashSet<string>();

                foreach (var similar in riskItem.Value)
                {
                    flat[key].Add(similar.Key);
                }
            }
        }

        return flat.ToFrozenDictionary(
            k => k.Key,
            v => v.Value.ToFrozenSet()
        );
    }
}
