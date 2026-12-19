
namespace SharedKernel.Localization;

using System.Globalization;
using System.Resources;

public static class Messages
{
    private static readonly ResourceManager Resources = new("SharedKernel.Localization.Messages", typeof(Messages).Assembly);

    public static string Get(string key, string fallback) =>
        Resources.GetString(key, CultureInfo.CurrentUICulture) ?? fallback;
}
