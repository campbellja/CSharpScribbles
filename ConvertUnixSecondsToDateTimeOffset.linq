<Query Kind="Statements" />

long seconds = 1748620441;
new{
	seconds,
	date = DateTimeOffset.FromUnixTimeSeconds(seconds)
}.Dump();