<Query Kind="Statements">
  <Reference>&lt;RuntimeDirectory&gt;\WPF\PresentationFramework.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Xaml.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\WindowsBase.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\PresentationCore.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Configuration.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\UIAutomationProvider.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\UIAutomationTypes.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\ReachFramework.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\PresentationUI.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\System.Printing.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\Accessibility.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Deployment.dll</Reference>
  <Namespace>System.Threading.Tasks</Namespace>
  <Namespace>System.Windows</Namespace>
  <Namespace>System.Windows.Controls</Namespace>
  <Namespace>System.Windows.Media</Namespace>
  <Namespace>System.Windows.Shapes</Namespace>
</Query>

var canvas = new Canvas
{
	Width = 800,
	Height = 800
};


static Rectangle Rectangle()
{
	return new Rectangle
	{
		Width = 10,
	};
}
var line = new Line();
Thickness thickness = new Thickness(101, -11, 362, 250);
line.Margin = thickness;
line.Visibility = System.Windows.Visibility.Visible;
line.StrokeThickness = 4;
line.Stroke = System.Windows.Media.Brushes.Green;
line.X1 = 10;
line.X2 = 40;
line.Y1 = 70;
line.Y2 = 70;



var cancelTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.ScriptCancelToken);

var loopTask = RunGameLoop(canvas, cancelTokenSource.Token);

await Util.ReadLineAsync("Press enter to terminate process");
await cancelTokenSource.CancelAsync();
await loopTask;



static async Task RunGameLoop(Canvas canvas, CancellationToken cancelToken)
{
	int transformIndex = 0;
	double[] transforms = [1, -1];
	
	var lines = Enumerable.Range(1, 50).Select(n => Convert.ToDouble(n)).Select(dn => new
	{
		Beginning = new Point(dn * dn, dn * 2),
		End = new Point(dn + 100 *2, dn + 100 * 2)
	}).Select((x) => BuildLine(x.Beginning, x.End))
	.ToList();

	new GroupBox
	{
		Header = "Canvas",
		Content = canvas,
		Padding = new Thickness(5)
	}.DumpToWholePanel("WPF");

	long count = 0;
	while (true && !cancelToken.IsCancellationRequested)
	{
		Clear(canvas);

		

		if (count > 200)
		{
			count = 0;
		}

		transformIndex = transformIndex+1 >= transforms.Length ? 0 : transformIndex++;
		var transform = transforms[transformIndex];
		
		foreach (var l in lines)
		{
			l.X1 += transform;
			l.Y1 += transform;
			l.X2 -= transform;
			l.Y2 -= transform;
		}
		lines.ForEach(line => canvas.Children.Add(line));

		

		count++;

		await Task.Delay(5);
	}

}

static void Clear(Canvas c)
{
	c.Children.Clear();
}

//static Rectangle Point((int x, int y)){
//	return new Rectangle{
//		Width = 10,
//		Height = 10,
//	};
//}

static Line BuildLine(Point begin, Point end)
{
	var line = new Line();
	Thickness thickness = new Thickness(101, -11, 362, 250);
	line.Margin = thickness;
	line.Visibility = System.Windows.Visibility.Visible;
	line.StrokeThickness = 4;
	line.Stroke = System.Windows.Media.Brushes.Black;
	line.X1 = begin.X;
	line.X2 = end.X;
	line.Y1 = begin.Y;
	line.Y2 = end.Y;
	return line;
}