using Microsoft.Extensions.Configuration;

namespace CampusHub.ConfigCenter.Configuration;

public sealed class TextConfigurationSource : IConfigurationSource
{
    public required string Path { get; init; }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new TextConfigurationProvider(Path);
    }
}
