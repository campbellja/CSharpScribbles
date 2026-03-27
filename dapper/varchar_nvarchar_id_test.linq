<Query Kind="Program">
  <Connection>
    <ID>75347d87-0a60-40b5-a817-545f26e4ad3b</ID>
    <NamingServiceVersion>2</NamingServiceVersion>
    <Persist>true</Persist>
    <Server>localhost</Server>
    <AllowDateOnlyTimeOnly>true</AllowDateOnlyTimeOnly>
    <SqlSecurity>true</SqlSecurity>
    <UserName>sa</UserName>
    <Password>AQAAANCMnd8BFdERjHoAwE/Cl+sBAAAAS9jDMnyZ2UCgAJvlrvTpbAAAAAACAAAAAAADZgAAwAAAABAAAAB01EWiB0OHeT9l+3CL2I90AAAAAASAAACgAAAAEAAAAD3SzPuu21E7QtGBacwZx4YQAAAAlNUkmhfL8fJL0i2vRHq2khQAAAAxGzKMoBRPpt9aPP4xjB0MfxMWZQ==</Password>
    <Database>dapper</Database>
    <MapXmlToString>false</MapXmlToString>
    <DriverData>
      <LegacyMFA>false</LegacyMFA>
      <SkipCertificateCheck>false</SkipCertificateCheck>
    </DriverData>
  </Connection>
  <NuGetReference>Dapper</NuGetReference>
  <NuGetReference>Microsoft.Data.SqlClient</NuGetReference>
  <Namespace>Dapper</Namespace>
  <Namespace>Microsoft.AspNetCore.Builder</Namespace>
  <Namespace>Microsoft.Data.SqlClient</Namespace>
  <Namespace>SqlConnection = Microsoft.Data.SqlClient.SqlConnection</Namespace>
  <Namespace>System.Data.Common</Namespace>
  <IncludeAspNet>true</IncludeAspNet>
</Query>

bool populateDatabase = false;
const string dbConnectionString = "Data Source=localhost;User ID=sa;Password=P@ssw0rd#1234!;Encrypt=false;app=LINQPad;Initial Catalog=dapper";

void Main()
{	
	using var conn = new SqlConnection(dbConnectionString);

	if(populateDatabase){
		PopulateDatabase(conn);
	}

	var varcharTimes = new List<TimeSpan>();
	var nVarcharTimes = new List<TimeSpan>();

	foreach (var time in Enumerable.Range(1, 100))
	{
		const string oldId = "55006fe899e547ff91ff46d5416c8916";
		var (result, elapsed) = MeasureElapsedTime(() => conn.Query<Customer>("SELECT * FROM [dbo].[customers] WHERE [old_id] = @old_id", new { old_id = oldId }));
		nVarcharTimes.Add(elapsed);
		//$"oldId Query took: {elapsed}".Dump();

		const string id = "0bc0832c2b3a49778f0873251fe38c93";
		var (result2, elapsed2) = MeasureElapsedTime(() => conn.Query<Customer>("SELECT * FROM [dbo].[customers] WHERE [id] = @id", new { id = id }));
		varcharTimes.Add(elapsed2);
		//$"id Query took: {elapsed2}".Dump();
		//(result2.SingleOrDefault()?.Id ?? $"Unable to find matching record id = {id}").Dump();
	}

	new{
		varchar = ShowResult(varcharTimes),
		nVarchar = ShowResult(nVarcharTimes)
	}.Dump();
}



void PopulateDatabase(SqlConnection conn)
{
	const int maxRecords = 100_000;
	foreach (var n in Enumerable.Range(1, maxRecords))
	{
		static string BuildId() => Guid.NewGuid().ToString("N");
		string id = BuildId();
		string oldId = BuildId();
		var result = conn.Execute("INSERT INTO [dbo].[customers] Values (@id, @old_id);", new { id = id, old_id = oldId });
	}
	$"Inserted {maxRecords} records into [dbo].[customers] table.".Dump();
}

static object ShowResult(IEnumerable<TimeSpan> times)
{
	return new
	{
		Count = times.LongCount(),
		Average = times.Sum(t => t.TotalMilliseconds) / times.LongCount(),
		StdDev = StandardDeviation(times.Select(t => t.TotalMilliseconds).ToList())
	};
}

public static double StandardDeviation(IEnumerable<double> values)
{
	double avg = values.Average();
	return Math.Sqrt(values.Average(v => Math.Pow(v - avg, 2)));
}


static (T result, TimeSpan elapsed) MeasureElapsedTime<T>(Func<T> func)
{
	var stopWatch = Stopwatch.StartNew();
	var result = func();
	stopWatch.Stop();
	return (result, stopWatch.Elapsed);
}

record Customer
{
	public string Id { get; set; }
	public string Old_Id { get; set; }
}
