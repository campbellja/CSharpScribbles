<Query Kind="Program">
  <NuGetReference>OpenTelemetry.Exporter.Console</NuGetReference>
  <NuGetReference>OpenTelemetry.Exporter.InMemory</NuGetReference>
  <Namespace>OpenTelemetry</Namespace>
  <Namespace>OpenTelemetry.Resources</Namespace>
  <Namespace>OpenTelemetry.Trace</Namespace>
  <Namespace>System.Threading.Tasks</Namespace>
</Query>


static async Task Main(string[] args)
{
	string activitySourceName = new StackFrame(1).GetMethod()?.Name ?? "Sample.DistributedTracing";
	using var activitySource = new ActivitySource(activitySourceName);
	var exportedActivities = new List<Activity>();
	using var tracerProvider = Sdk.CreateTracerProviderBuilder()
		.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("MySample"))
		.AddSource(activitySourceName)
		.AddConsoleExporter()
		.AddInMemoryExporter(exportedActivities)
		.Build();

	await DoSomeWork("banana", 8, activitySource);
	exportedActivities.Dump("Exported activities");
}

// All the functions below simulate doing some arbitrary work
static async Task DoSomeWork(string foo, int bar, ActivitySource activitySource)
{
	using var activity = activitySource.StartActivity("StepOne");
	await StepOne();
	await StepTwo(activitySource);
}

static async Task StepOne()
{
	await Task.Delay(500);
}

static async Task StepTwo(ActivitySource activitySource)
{
	using var activity = activitySource.StartActivity("StepTwo");
	await Task.Delay(1000);
}
