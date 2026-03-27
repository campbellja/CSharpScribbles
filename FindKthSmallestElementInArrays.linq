<Query Kind="Program">
  <Namespace>Xunit</Namespace>
</Query>

#load "xunit"

static int FindKthSmallestElement(int k, int[] arrayA, int[] arrayB)
{
	var stack = new Stack<int>();
	for (int i = 0; i < arrayA.Length; i++)
	{
		var a = arrayA[i];
		var b = arrayB[i];
		if (stack.Count > 0)
		{
			if (a < stack.Peek())
			{
				stack.Pop();
				stack.Push(a);
			}

			if (b < stack.Peek())
			{
				stack.Pop();
				stack.Push(b);
			}
		}

		if (a < b)
		{
			stack.Push(b);
		}
		else
		{
			stack.Push(a);
		}

	}

	stack.Dump();

	// Discard all up to k
	while (stack.Count > k + 1)
	{
		stack.Pop();
	}
	stack.Dump();
	return stack.Pop();
}

#region private::Tests

[Fact]
void Test_Xunit()
{
	Assert.Equal(6, FindKthSmallestElement(
		4,
		new[] { 2, 2, 4, 5, 7, 8 },
		new[] { 5, 6, 6, 8, 9, 10 }
	));
}

#endregion