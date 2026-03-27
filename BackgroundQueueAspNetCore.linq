<Query Kind="Statements">
  <Namespace>Microsoft.AspNetCore.Builder</Namespace>
  <Namespace>Microsoft.AspNetCore.Http</Namespace>
  <Namespace>Microsoft.AspNetCore.Mvc</Namespace>
  <Namespace>Microsoft.Extensions.DependencyInjection</Namespace>
  <Namespace>Microsoft.Extensions.Hosting</Namespace>
  <Namespace>Microsoft.Extensions.Logging</Namespace>
  <Namespace>System.Threading.Channels</Namespace>
  <Namespace>System.Threading.Tasks</Namespace>
  <IncludeAspNet>true</IncludeAspNet>
</Query>

// See: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0&tabs=visual-studio#queued-background-tasks

var builder = WebApplication.CreateBuilder();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
var services = builder.Services;

services.AddHostedService<QueuedHostedService>();
services.AddSingleton<IBackgroundTaskQueue>(ctx =>
{
	if (!int.TryParse(builder.Configuration["QueueCapacity"], out var queueCapacity))
		queueCapacity = 100;
	return new BackgroundTaskQueue(queueCapacity);
});
var host = builder.Build();

async Task DoLongRunningTask(Guid id, ILogger log, CancellationToken cancellationToken)
{
	log.LogInformation("Started: work for Id: {Id}", id);
	var stopwatch = Stopwatch.StartNew();
	await Task.Delay(TimeSpan.FromSeconds(6));
	stopwatch.Stop();
	log.LogInformation("Task for Id: {Id} took {}", id, stopwatch.Elapsed);
	log.LogInformation("Finished: work for Id: {Id}", id);
}

host.Map("/", async (HttpContext context, [FromServices] IBackgroundTaskQueue taskQueue, ILogger<UserQuery> log) =>
{
	Guid id = Guid.NewGuid();
	log.LogInformation("Queuing background work for Id: {Id}", id);
	await taskQueue.QueueBackgroundWorkItemAsync(async cancel => await DoLongRunningTask(id, log, cancel));
	return TypedResults.Ok(Guid.NewGuid());
});


await host.RunAsync("https://localhost:5700");


#region Types

public interface IBackgroundTaskQueue
{
	ValueTask QueueBackgroundWorkItemAsync(Func<CancellationToken, ValueTask> workItem);

	ValueTask<Func<CancellationToken, ValueTask>> DequeueAsync(
		CancellationToken cancellationToken);
}

// From: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0&tabs=visual-studio#queued-background-tasks
public class BackgroundTaskQueue : IBackgroundTaskQueue
{
	private readonly Channel<Func<CancellationToken, ValueTask>> _queue;

	public BackgroundTaskQueue(int capacity)
	{
		// Capacity should be set based on the expected application load and
		// number of concurrent threads accessing the queue.
		// BoundedChannelFullMode.Wait will cause calls to WriteAsync() to return a task,
		// which completes only when space became available. This leads to backpressure,
		// in case too many publishers/calls start accumulating.
		var options = new BoundedChannelOptions(capacity)
		{
			FullMode = BoundedChannelFullMode.Wait
		};
		_queue = Channel.CreateBounded<Func<CancellationToken, ValueTask>>(options);
	}

	public async ValueTask QueueBackgroundWorkItemAsync(
		Func<CancellationToken, ValueTask> workItem)
	{
		if (workItem == null)
		{
			throw new ArgumentNullException(nameof(workItem));
		}

		await _queue.Writer.WriteAsync(workItem);
	}

	public async ValueTask<Func<CancellationToken, ValueTask>> DequeueAsync(
		CancellationToken cancellationToken)
	{
		var workItem = await _queue.Reader.ReadAsync(cancellationToken);

		return workItem;
	}
}

public class QueuedHostedService : BackgroundService
{
	private readonly ILogger<QueuedHostedService> _logger;

	public QueuedHostedService(IBackgroundTaskQueue taskQueue,
		ILogger<QueuedHostedService> logger)
	{
		TaskQueue = taskQueue;
		_logger = logger;
	}

	public IBackgroundTaskQueue TaskQueue { get; }

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation($"Queued Hosted Service is running.");

		await BackgroundProcessing(stoppingToken);
	}

	private async Task BackgroundProcessing(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			var workItem =
				await TaskQueue.DequeueAsync(stoppingToken);

			try
			{
				await workItem(stoppingToken);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex,
					"Error occurred executing {WorkItem}.", nameof(workItem));
			}
		}
	}

	public override async Task StopAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation("Queued Hosted Service is stopping.");

		await base.StopAsync(stoppingToken);
	}
}

#endregion