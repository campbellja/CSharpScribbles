<Query Kind="Program" />

void Main()
{
	const string encodedString = "";	
	byte[] data = Convert.FromBase64String(encodedString);
	string decodedString = Encoding.UTF8.GetString(data);
	decodedString.Dump();
	
	var output = decodedString;
	
	
	var tempFilePath = Path.GetTempFileName();
	new Hyperlinq(tempFilePath, "Temp File").Dump();
	
	var bytes = Encoding.UTF8.GetBytes(output);
	File.WriteAllBytes(tempFilePath, bytes);
	$"{bytes.LongLength} bytes written to {tempFilePath}".Dump();
}

// Define other methods, classes and namespaces here
