<Query Kind="Statements">
  <NuGetReference>CsvHelper</NuGetReference>
  <Namespace>CsvHelper</Namespace>
  <Namespace>CsvHelper.Configuration</Namespace>
  <Namespace>System.Globalization</Namespace>
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

string filePath = Path.GetTempFileName();
new Hyperlinq(filePath).Dump();

System.Threading.Lock csvFileLock = new();



await using var writer = new StreamWriter(filePath, append: true);
await using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
{
	HasHeaderRecord = false,
});

var records = Enumerable.Range(1, 10).Select(n => new Record($"\"Main #{n}\"", Guid.NewGuid())).ToList();
$"Main Thread: I'm writing {records.LongCount()} records to {filePath}".Dump();
csv.WriteRecords(records);

var tasks = Enumerable.Range(1, 20).Select(n => Task.Run(async () =>
	{
		var threadName = $"Task {n}";
		var records = Enumerable.Range(1, 10).Select(n => new Record($"\"{threadName} #{n}\"", Guid.NewGuid())).ToList();
		$"{threadName}: I'm writing {records.LongCount()} records to {filePath}".Dump();
		try
		{
			lock (csvFileLock)
			{
				csv.WriteRecords(records);
			}
		}
		catch (Exception e)
		{
			e.Dump();
		}
	})).ToList();
	
await Task.WhenAll(tasks);
//File.ReadAllLinesAsync(filePath)
	//.Dump();

"Finished".Dump();

record Record(string name, Guid id);