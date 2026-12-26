// Completes Tiltify's published contracts before Kiota generates the clients.
//
// Tiltify's documents declare every list endpoint's 200 response as allOf: [PaginatedResponse], and
// PaginatedResponse.data as an array of bare objects. The item shape appears only in the response example, so no
// generator can type it. This matches each response's example item against the component schemas (the schema with
// the fewest properties that contains every field of the example) and gives the response a typed data array.
//
// Nothing tells the schemas of a union apart (an amount that is money or a measured unit, an event that is a campaign
// or a team campaign), so a union becomes one object with the properties of all of them. Kiota has no type for a map, so maps become free-form values, which keep what they hold.
// The OAuth endpoints are left out, since TiltifyOAuthClient has them, and so is the path that is declared twice, once
// with a typing error.
//
// Usage: dotnet run scripts/patch-openapi.cs -- <input.json> <output.json>

using System.Text.Json;
using System.Text.Json.Nodes;

if (args.Length != 2)
{
    Console.Error.WriteLine(
        "Usage: dotnet run scripts/patch-openapi.cs -- <input.json> <output.json>"
    );
    return 1;
}

JsonNode root = JsonNode.Parse(File.ReadAllText(args[0]))
    ?? throw new InvalidOperationException("Empty spec.");
JsonObject schemas = root["components"]!["schemas"]!.AsObject();
JsonObject paths = root["paths"]!.AsObject();
foreach (string path in paths.Select(static p => p.Key).ToArray())
{
    if (
        path.StartsWith("/oauth/", StringComparison.Ordinal)
        || path.Contains("/webhook_enpdoints/", StringComparison.Ordinal)
    )
    {
        _ = paths.Remove(path);
        Console.WriteLine($"Left out {path}");
    }
}

Correct(schemas);
Correct(paths);
Dictionary<string, HashSet<string>> properties = schemas
    .Where(static s => s.Value?["properties"] is JsonObject)
    .ToDictionary(
        static s => s.Key,
        static s =>
            s.Value!["properties"]!
                .AsObject()
                .Select(static p => p.Key)
                .ToHashSet(StringComparer.Ordinal)
    );

// The page cursor block, shared by every list response.
if (schemas["PaginatedResponse"]?["properties"]?["metadata"] is { } metadata)
{
    schemas["PaginationMetadata"] = metadata.DeepClone();
}

int typed = 0;
List<string> untyped = [];
foreach ((string path, JsonNode? operations) in paths)
{
    if (
        operations?["get"]?["responses"]?["200"]?["content"]?["application/json"]?["schema"]
            is not JsonObject schema
        || schema["allOf"] is not JsonArray allOf
        || !allOf.Any(static part =>
            part?["$ref"]?.GetValue<string>()
                .EndsWith("/PaginatedResponse", StringComparison.Ordinal) == true
        )
    )
    {
        continue;
    }

    if (
        schema["example"]?["data"] is not JsonArray { Count: > 0 } items
        || items[0] is not JsonObject first
    )
    {
        untyped.Add($"{path} (no example item)");
        continue;
    }

    HashSet<string> fields = [.. first.Select(static f => f.Key)];
    string? match = properties
        .Where(candidate => fields.IsSubsetOf(candidate.Value))
        .OrderBy(static candidate => candidate.Value.Count)
        .ThenBy(static candidate => candidate.Key, StringComparer.Ordinal)
        .Select(static candidate => candidate.Key)
        .FirstOrDefault();
    if (match is null)
    {
        untyped.Add(
            $"{path} (no schema has fields {string.Join(", ", fields.Order(StringComparer.Ordinal))})"
        );
        continue;
    }

    // Replace the allOf rather than extending it: Kiota models allOf as inheritance and keeps the base's untyped data.
    JsonNode? example = schema["example"]?.DeepClone();
    JsonObject replacement = new()
    {
        ["type"] = "object",
        ["required"] = new JsonArray("data"),
        ["properties"] = new JsonObject
        {
            ["data"] = new JsonObject
            {
                ["type"] = "array",
                ["items"] = new JsonObject { ["$ref"] = $"#/components/schemas/{match}" },
            },
            ["metadata"] = new JsonObject { ["$ref"] = "#/components/schemas/PaginationMetadata" },
        },
    };
    if (example is not null)
    {
        replacement["example"] = example;
    }

    operations["get"]!["responses"]!["200"]!["content"]!["application/json"]!["schema"] =
        replacement;
    typed++;
    Console.WriteLine($"{path} -> {match}");
}

File.WriteAllText(args[1], root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Typed {typed} list responses.");
foreach (string path in untyped)
{
    Console.WriteLine($"Left untyped: {path}");
}

return 0;

void Correct(JsonNode? node)
{
    if (node is JsonArray items)
    {
        foreach (JsonNode? item in items)
        {
            Correct(item);
        }
    }

    if (node is not JsonObject schema)
    {
        return;
    }

    foreach ((string key, JsonNode? value) in schema.ToArray())
    {
        if (key != "example")
        {
            Correct(value);
        }
    }

    // The media type is misspelled in places.
    if (schema["appliction/json"] is { } content)
    {
        _ = schema.Remove("appliction/json");
        schema["application/json"] = content;
    }

    if (schema["additionalProperties"] is JsonObject)
    {
        _ = schema.Remove("type");
        _ = schema.Remove("additionalProperties");
    }

    if (schema["oneOf"] is not JsonArray union)
    {
        return;
    }

    if (union.Any(static v => v?["type"]?.GetValue<string>() == "array"))
    {
        _ = schema.Remove("oneOf");
    }
    else if (union.Count > 1 && union.All(static v => v?["$ref"] is not null))
    {
        JsonObject all = [];
        foreach (JsonNode? variant in union)
        {
            string name = variant!["$ref"]!.GetValue<string>().Split('/')[^1];
            foreach ((string property, JsonNode? value) in schemas[name]!["properties"]!.AsObject())
            {
                _ = all.TryAdd(property, value?.DeepClone());
            }
        }

        _ = schema.Remove("oneOf");
        schema["type"] = "object";
        schema["properties"] = all;
    }
}
