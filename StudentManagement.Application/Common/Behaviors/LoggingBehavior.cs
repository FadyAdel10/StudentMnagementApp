using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Behaviors
{
    public sealed class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(
            ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Handling {RequestName}",
                typeof(TRequest).Name);

            try
            {
                var response = await next(cancellationToken);

                _logger.LogInformation(
                    "Handled {RequestName}",
                    typeof(TRequest).Name);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error handling {RequestName}",
                    typeof(TRequest).Name);

                throw;
            }
        }
    }
}
