<Query Kind="Statements">
  <Namespace>System.Globalization</Namespace>
</Query>

(
from formatString in new[] {"c", "g", "G", @"hh\:mm\:ss" }
from ci in CultureInfo.GetCultures(CultureTypes.AllCultures)
let value = TimeSpan.FromDays(0.9)
select new
{
	formatString,
	ci.DateTimeFormat,
	ToString = value.ToString(),	
	WithCurrentCultureDateTimeFormat = value.ToString(formatString, ci.DateTimeFormat)
})
.Dump();