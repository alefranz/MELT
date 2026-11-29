using MELT;
using Microsoft.Extensions.Logging;

using var factory = TestLoggerFactory.Create();
var logger = factory.CreateLogger("Consumer.Core.Net11");

using (logger.BeginScope("CoreScope"))
{
    logger.LogInformation("A packaged MELT consumer is running.");
}

var entry = factory.Sink.LogEntries.Single();
if (entry.Message != "A packaged MELT consumer is running." || entry.Scopes.Single().Message != "CoreScope")
{
    throw new InvalidOperationException("The packaged MELT logger did not capture the expected message and scope.");
}
