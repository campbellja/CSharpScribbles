<Query Kind="Statements">
  <NuGetReference>Dapper</NuGetReference>
  <NuGetReference>Microsoft.Data.SqlClient</NuGetReference>
  <Namespace>Dapper</Namespace>
  <Namespace>Microsoft.AspNetCore.Builder</Namespace>
  <Namespace>Microsoft.Data.SqlClient</Namespace>
  <Namespace>System.Data.Common</Namespace>
  <IncludeAspNet>true</IncludeAspNet>
</Query>

const string dbConnectionString = "Data Source=localhost;User ID=sa;Password=P@ssw0rd#1234!;Encrypt=false;app=LINQPad;Initial Catalog=dapper";
using var conn = new SqlConnection(dbConnectionString);

var builder = WebApplication.CreateBuilder();
var app = builder.Build();
app.Map("/", () =>
{

	{
		const string oldId = "55006fe899e547ff91ff46d5416c8916";
		var (result, elapsed) = MeasureElapsedTime(() => conn.Query<Customer>("SELECT * FROM [dbo].[customers] WHERE [old_id] = @old_id", new { old_id = oldId }));
		$"oldId Query took: {elapsed}".Dump();
	}

	{
		const string id = "0bc0832c2b3a49778f0873251fe38c93";
		var (result, elapsed) = MeasureElapsedTime(() => conn.Query<Customer>("SELECT * FROM [dbo].[customers] WHERE [id] = @id", new { id = id }));
		$"id Query took: {elapsed}".Dump();
		return result.SingleOrDefault()?.Id ?? $"Unable to find matching record id = {id}";
	}
	//return result.ToList().OrderBy(_=>Guid.NewGuid()).First()?.Id ?? "no id; no records found";
});


PopulateDatabase(conn);

await app.RunAsync();


static (T result, TimeSpan elapsed) MeasureElapsedTime<T>(Func<T> func){
	var stopWatch = Stopwatch.StartNew();
	var result = func();
	stopWatch.Stop();
	return (result, stopWatch.Elapsed);
}

void PopulateDatabase(SqlConnection conn)
{
	static string BuildId() => Guid.NewGuid().ToString("N");
	string id = BuildId();
	string oldId = BuildId();
	var result = conn.Execute("INSERT INTO [dbo].[customers] Values (@id, @old_id);", new {id = id, old_id = oldId });
	$"Inserted record into [dbo].[customers] table: {result}".Dump();
}

record Customer
{
	public string Id{get;set;}
	public string Old_Id{get;set;}	
}