
namespace Application.Abstractions.Behaviors;

using Application.Abstractions.Messaging;
using Application.Localization;
using Microsoft.Extensions.Logging;
using SharedKernel;

internal static class LoggingDecorator
{
    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> innerHandler,
        ILogger<CommandHandler<TCommand, TResponse>> logger)
        : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            string commandName = typeof(TCommand).Name;

            LocalizedLog.Write(logger, LogLevel.Information, 1000, "Logs.CommandProcessing", "Processing command {Command}", commandName);

            Result<TResponse> result = await innerHandler.Handle(command, cancellationToken);

            if (result.IsSuccess)
            {
                LocalizedLog.Write(logger, LogLevel.Information, 1001, "Logs.CommandCompleted", "Completed command {Command}", commandName);
            }
            else
            {
                var data = new Dictionary<string, object>
                {
                    ["Error"] = result.Error,
                    ["ErrorCode"] = result.Error.Code,
                    ["ErrorDescription"] = result.Error.Description
                };
                using (logger.BeginScope(data))
                {
                    LocalizedLog.Write(logger, LogLevel.Error, 1002, "Logs.CommandFailed", "Completed command {Command} with error", commandName);
                }
            }

            return result;
        }
    }

    internal sealed class CommandBaseHandler<TCommand>(
        ICommandHandler<TCommand> innerHandler,
        ILogger<CommandBaseHandler<TCommand>> logger)
        : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public async Task<Result> Handle(TCommand command, CancellationToken cancellationToken)
        {
            string commandName = typeof(TCommand).Name;

            LocalizedLog.Write(logger, LogLevel.Information, 1000, "Logs.CommandProcessing", "Processing command {Command}", commandName);

            Result result = await innerHandler.Handle(command, cancellationToken);

            if (result.IsSuccess)
            {
                LocalizedLog.Write(logger, LogLevel.Information, 1001, "Logs.CommandCompleted", "Completed command {Command}", commandName);
            }
            else
            {
                var data = new Dictionary<string, object>
                {
                    ["Error"] = result.Error,
                    ["ErrorCode"] = result.Error.Code,
                    ["ErrorDescription"] = result.Error.Description
                };
                using (logger.BeginScope(data))
                {
                    LocalizedLog.Write(logger, LogLevel.Error, 1002, "Logs.CommandFailed", "Completed command {Command} with error", commandName);
                }
            }

            return result;
        }
    }

    internal sealed class QueryHandler<TQuery, TResponse>(
        IQueryHandler<TQuery, TResponse> innerHandler,
        ILogger<QueryHandler<TQuery, TResponse>> logger)
        : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken)
        {
            string queryName = typeof(TQuery).Name;

            LocalizedLog.Write(logger, LogLevel.Information, 1010, "Logs.QueryProcessing", "Processing query {Query}", queryName);

            Result<TResponse> result = await innerHandler.Handle(query, cancellationToken);

            if (result.IsSuccess)
            {
                LocalizedLog.Write(logger, LogLevel.Information, 1011, "Logs.QueryCompleted", "Completed query {Query}", queryName);
            }
            else
            {
                var data = new Dictionary<string, object>
                {
                    ["Error"] = result.Error,
                    ["ErrorCode"] = result.Error.Code,
                    ["ErrorDescription"] = result.Error.Description
                };
                using (logger.BeginScope(data))
                {
                    LocalizedLog.Write(logger, LogLevel.Error, 1012, "Logs.QueryFailed", "Completed query {Query} with error", queryName);
                }
            }

            return result;
        }
    }
}

