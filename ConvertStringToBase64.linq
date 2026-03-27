<Query Kind="Statements" />

const string input = "";
var bytes = Encoding.UTF8.GetBytes(input);
Convert.ToBase64String(bytes).Dump(input);