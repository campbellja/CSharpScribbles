<Query Kind="Statements">
  <Namespace>System.Collections.Immutable</Namespace>
</Query>

Process.GetProcesses().Where(p=>p.ProcessName.Contains("dotnet")

//	&& p.StartInfo.Arguments.Contains("UserProfile")
)
.Select(p => new {
	p.Id,
	p.ProcessName,
	p,
	Kill = Util.OnDemand<string>("Kill", BuildKillProcessFunc(p))})
.Dump();



Func<string> BuildKillProcessFunc(Process p)
{
	return () => {
		p.Kill();
		return $"Killed {p.Id}";
	};
}
