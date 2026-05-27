#:property PublishAot=False
#:package YamlDotNet@16.3.0

using System.Net.Http.Json;
using System.Text.Json;
using System.Collections.Concurrent;
using YamlDotNet.Serialization;

var yamlDeserializer = new DeserializerBuilder().Build();

var fileContents = await File.ReadAllTextAsync("mods.yml");
var yaml = yamlDeserializer.Deserialize<Dictionary<string, object>>(fileContents);
var modIds = ((string)yaml["MODRINTH_PROJECTS"]).Split('\n', '\r').Where(x => !string.IsNullOrWhiteSpace(x));
var gameVersion = (string)yaml["VERSION"];

var available = new ConcurrentDictionary<string, bool>();
using var http = new HttpClient();

await Task.WhenAll(modIds.Select(async modId => {
    var uri = $"https://api.modrinth.com/v2/project/{modId}";
    if (modId.Contains(':'))
    {
        var splitted = modId.Split(':');
        uri = $"https://api.modrinth.com/v2/project/{splitted[0]}/version/{splitted[1]}";
    }
    var res = await http.GetAsync(uri);
    if (!res.IsSuccessStatusCode) {
        available[modId] = false;
    }
    else {
        var project = await res.Content.ReadFromJsonAsync<JsonElement>()!;
        available[modId] = project.GetProperty("game_versions").Deserialize<string[]>().Contains(gameVersion);
    }
}));

if (available.Values.Contains(false)) {
    var badPackages = available.OrderBy(x => x.Key).Where(x => !x.Value).Select(x => x.Key);
    Console.WriteLine($"Some mods are not supported on {gameVersion}:\n{string.Join("\n* ", badPackages)}");
} else {
    Console.WriteLine("All mods are supported");
}
