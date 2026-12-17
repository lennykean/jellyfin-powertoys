using JellyfinPowertoys.Jellywrap.Configuration;

namespace JellyfinPowertoys.Jellywrap.Context;

/// <summary>
/// The names a wrap shows: the server software (Name, "Jellyfin") and the video series (Wrap, "Jellywrap").
/// </summary>
internal sealed record Brand(string Name, string Wrap)
{
    public static Brand Default { get; } = new("Jellyfin", "Jellywrap");

    public static Brand From(PluginConfiguration? configuration)
    {
        return new Brand(
            string.IsNullOrWhiteSpace(configuration?.BrandName) ? Default.Name : configuration.BrandName.Trim(),
            string.IsNullOrWhiteSpace(configuration?.WrapName) ? Default.Wrap : configuration.WrapName.Trim());
    }
}
