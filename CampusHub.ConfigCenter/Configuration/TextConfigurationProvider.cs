using Microsoft.Extensions.Configuration;

namespace CampusHub.ConfigCenter.Configuration;

public sealed class TextConfigurationProvider : ConfigurationProvider
{
    private readonly string _path;

    public TextConfigurationProvider(string path)
    {
        _path = path;
    }

    public override void Load()
    {
        var fullPath = Path.IsPathRooted(_path)
            ? _path
            : Path.Combine(Directory.GetCurrentDirectory(), _path);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("Text configuration file was not found.", fullPath);
        }

        var lines = File.ReadAllLines(fullPath);
        var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        for (var index = 0; index < lines.Length; index += 2)
        {
            var key = lines[index].Trim();

            if (string.IsNullOrWhiteSpace(key))
            {
                continue;
            }

            if (index + 1 >= lines.Length)
            {
                throw new FormatException($"Missing value for configuration key '{key}'.");
            }

            data[key] = lines[index + 1].Trim();
        }

        Data = data;
    }
}
