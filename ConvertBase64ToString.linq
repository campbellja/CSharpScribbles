<Query Kind="Statements" />

string input = "";
if (String.IsNullOrWhiteSpace(input))
{
	input = Util.ReadLine("Enter Base64 string");
}

new
{
	input,
	result = StringUtilities.ConvertFromBase64String(input)
}.Dump();


public static class StringUtilities
{
	public static string ConvertFromBase64String(string encodedString)
	{
		byte[] data = Convert.FromBase64String(encodedString);
		string decodedString = Encoding.UTF8.GetString(data);
		return decodedString;
	}
}