<Query Kind="Statements">
  <NuGetReference>NCrontab</NuGetReference>
  <Namespace>NCrontab</Namespace>
</Query>

var currentDateTime = DateTime.Now;
var input = new
{
	expression = "0 */20 * * * *",
	startTime = DateTime.Now,
	endTime = currentDateTime.AddHours(2)
};

var result = GetSchedule(input.expression);
new
{
	Expression = input.expression,
	Schedule = result,
	GetNextOccurrences = result.GetNextOccurrences(input.startTime, input.endTime)
}.Dump();

CrontabSchedule GetSchedule(string value) =>
	NCrontab.CrontabSchedule.Parse(value, new CrontabSchedule.ParseOptions { IncludingSeconds = true });