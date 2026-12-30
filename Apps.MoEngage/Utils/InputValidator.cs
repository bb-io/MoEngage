using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.MoEngage.Utils;

public static class InputValidator
{
    public static void Require(string? value, string inputName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new PluginMisconfigurationException($"Please fill in '{inputName}'.");
    }
}
