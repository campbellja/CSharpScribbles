<Query Kind="Program">
  <NuGetReference>Humanizer</NuGetReference>
  <Namespace>Humanizer</Namespace>
  <Namespace>System.Globalization</Namespace>
</Query>

const double MinimumWorkingHours = 7.6D;
const string ArrivedTime = "08:00:00"; // 24 hr HH:mm:ss
const string LeftTime = "17:51:00"; // 24 hr HH:mm:ss
const int LunchBreakMinutes = 30;

#region
void Main()
{
	_RunCalculations(ArrivedTime, LeftTime, LunchBreakMinutes, MinimumWorkingHours, DateTime.Today.Date);
}


private void _RunCalculations(string arrivedTime, string departedTime, int lunchBreakMinutes, double minimumWorkingHours, DateTime currentDate)
{
	var arrived = ParseTimeExactly(arrivedTime);
	var departed = ParseTimeExactly(departedTime);
	var lunchDuration = TimeSpan.FromMinutes(lunchBreakMinutes);

	$"{currentDate.DayOfWeek} {currentDate.ToOrdinalWords()}".Dump("Today is");

	DoCustomCalc(currentDate, arrived, departed, lunchDuration);

	var totalTime = TimeSpan.FromHours(minimumWorkingHours).Add(TimeSpan.FromMinutes(lunchBreakMinutes));
	totalTime.Dump($"Settings: You need to do ({minimumWorkingHours}) working hours + minimum ({lunchBreakMinutes} minutes) lunch break");

	"######## Standard working day ########".Dump();

	var currentTime = DateTime.Now;

	var leave = arrived.AddHours(minimumWorkingHours).AddMinutes(lunchBreakMinutes);
	arrived.Dump("If you arrived at");
	leave.Dump("You should leave at ");

	var totalTimeTaken = arrived
	.Subtract(currentTime)	
	.Humanize();

	totalTimeTaken.Dump($"So far, you've done {totalTimeTaken} since {arrived.TimeOfDay}");

	leave.Subtract(currentTime).Humanize(2).Dump("Your Time Remaining is (including specified lunch break)");

}

void DoCustomCalc(DateTime currentDate, DateTime arrived, DateTime left, TimeSpan lunch)
{
	var title = $"Total Hours Worked if {nameof(arrived)} @ {arrived:HH:mm}, {nameof(left)} @ {left:HH:mm} and had {nameof(lunch)} of {lunch}";

	var TotalWorkingHours = left
		.Subtract(arrived)
		.Subtract(lunch);

	var TotalWholeHoursWorked = TotalWorkingHours.Hours + (Math.Round(((TotalWorkingHours.Minutes / 60M) * 100) / 100, 2));
	new
	{
		arrived,
		leftAt = left,
		lunch,
		TotalWorkingHours = TotalWorkingHours.Humanize(precision: 2),
		TotalWholeHoursWorked
	}.Dump(title);

	TotalWorkingHours
		.Dump(title);
}

static DateTime ParseTimeExactly(string time)
{
	return DateTime.ParseExact(time, "HH:mm:ss", CultureInfo.InvariantCulture);
}
#endregion