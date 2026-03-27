<Query Kind="Program">
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

async Task Main()
{
	var endNum = 1000000;
	var watch = new Stopwatch();

	var startingNumbers = new List<int>(new[] { 1 });
	for (var i = 100000; i < endNum; i += 100000)
	{
		startingNumbers.Add(i);
	}
	

	var result = new List<int>();
	watch.Start();
	Parallel.ForEach(startingNumbers, (n) =>
	{
		var startNum = n;
		int endNum;
		if (n == 1)
		{
			endNum = 100000;
		}
		else
		{
			endNum = n + 100000;
		}
		
		var ctr = 0;
		var total = 0;
		for (var num = startNum; num <= endNum; num++)
		{
			ctr = 0;

			for (var i = 2; i <= num / 2; i++)
			{
				if (num % i == 0)
				{
					ctr++;
					break;
				}
			}

			if (ctr == 0 && num != 1)
			{
				total++;
			}
		}		
		result.Add(total);
	});
	watch.Stop();

	watch.Elapsed.Dump($"{result.Sum()} Primes found in");


	watch.Reset();
	watch.Start();
	var op = ExpensiveOperation(endNum);
	var total = (await op);
	watch.Stop();

	watch.Elapsed.Dump($"{total} Primes found in");

}

async Task<int> ExpensiveOperation(int endNum)
{
	return await Task.Run(() =>
	{
		var startNum = 1;
		//var endNum = 1000000;
		var ctr = 0;
		var total = 0;
		for (var num = startNum; num <= endNum; num++)
		{
			ctr = 0;

			for (var i = 2; i <= num / 2; i++)
			{
				if (num % i == 0)
				{
					ctr++;
					break;
				}
			}

			if (ctr == 0 && num != 1)
			{
				total++;
				//$"{num}".Dump();
			}
		}
		//$"{total}".Dump("Primes found");
		return total;
	});
}

// Define other methods, classes and namespaces here
