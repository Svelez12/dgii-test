
namespace Application.Localization;

using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.Extensions.Logging;
using SharedKernel.Localization;

public static class LocalizedLog
{
    private static readonly ConcurrentDictionary<(string Key, string Culture, LogLevel Level, int Id), Action<ILogger, string, Exception?>> Actions = new();

    public static void Write(ILogger logger, LogLevel level, int eventId, string key, string fallback, string operation)
    {
        Action<ILogger, string, Exception?> action = Actions.GetOrAdd(
            (key, CultureInfo.CurrentUICulture.Name, level, eventId),
            entry => LoggerMessage.Define<string>(entry.Level, new EventId(entry.Id, entry.Key), Messages.Get(entry.Key, fallback)));
        action(logger, operation, null);
    }
}
