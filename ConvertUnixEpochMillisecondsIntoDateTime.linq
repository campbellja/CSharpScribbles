<Query Kind="Statements" />

const double value = 1661954400000;
var input = await Util.ReadLineAsync("Enter milliseconds since Unix epoch:");

if(String.IsNullOrWhiteSpace(input) || !Double.TryParse(input, out var milliseconds))
{
	milliseconds = value;
}


var utcTime = new DateTime(1970, 1, 1).Add(TimeSpan.FromMilliseconds(milliseconds));
milliseconds.Dump();
utcTime.Dump("UTC");

if(TimeZoneInfo.Local.IsDaylightSavingTime(utcTime)){
	new{
		DaylightName = TimeZoneInfo.Local.DaylightName,
	}.Dump("Daylight savings time");
}
utcTime.AddHours(10).Dump("Add 10 hours");
utcTime.ToLocalTime().Dump("Local");
utcTime.ToLocalTime().Subtract(DateTime.Now).Dump("Subtract(DateTime.Now)");


var offset = TimeSpan.FromHours(11);
var localDateTimeOffsets = new[] {	
//18/12/2022 9:18:00 PM +11:00
	new DateTimeOffset(2022, 12, 18, 21, 18, 0, 0, offset),
	new DateTimeOffset(2022, 4, 1, 0, 0, 0, 0, offset),
	new DateTimeOffset(2022, 4, 30, 23, 59, 59, 999, offset),
	new DateTimeOffset(2022, 10, 1, 0, 0, 0, 0, offset),
	new DateTimeOffset(2022, 10, 31, 23, 59, 59, 999, offset),
	new DateTimeOffset(2022, 11, 1, 0, 0, 0, 0, offset),
	new DateTimeOffset(2022, 11, 11, 4, 0, 0, 0, offset),
	new DateTimeOffset(2022, 11, 30, 8, 0, 0, 0, offset),
	new DateTimeOffset(2022, 11, 30, 23, 59, 59, 999, offset)
};

localDateTimeOffsets.Select(local =>
{
	var unixEpochInMilliseconds = ToUnixTimeMilliseconds(local);
	var utcDate = DateTimeOffset.FromUnixTimeMilliseconds(unixEpochInMilliseconds);
	var localDate = utcDate.ToOffset(offset);
	return new
	{
		local,
		unixEpochInMilliseconds,
		UtcFromUnixTimeMilliseconds = utcDate,
		LocalOffsetFromUnixTimeMilliseconds = utcDate.ToOffset(offset),
		utcDate_equals_localDate = localDate == utcDate		
	};}).Dump("ToUnixTimeMilliseconds");

static long ToUnixTimeMilliseconds(DateTimeOffset dateTime) => (dateTime).ToUnixTimeMilliseconds();

//
//
//var unixEpochValue = ToUnixTimeMilliseconds(utcTime);
//unixEpochValue.Dump("Back to Unix Epoch");
//System.Diagnostics.Debug.Assert(value.Equals(unixEpochValue), $"{value} != {unixEpochValue}");