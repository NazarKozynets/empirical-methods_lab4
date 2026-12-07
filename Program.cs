using System.Globalization;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args is ["--test"])
{
	return Checks.Run();
}

int? seed = null;
string output = "results";

for (int i = 0; i < args.Length; i++)
{
	if (args[i] == "--seed" && i + 1 < args.Length &&
		int.TryParse(args[++i], out int value))
	{
		seed = value;
	}
	else if (args[i] == "--out" && i + 1 < args.Length)
	{
		output = args[++i];
	}
	else
	{
		Console.Error.WriteLine("Запуск: dotnet run -- [--seed 11] [--out results] або --test");
		return 2;
	}
}

const int variant = 11;
const double originalK = 2.5;
const double originalB = 3;

int n = variant + 10;
double sigma = variant / 5.0;

var random = seed.HasValue
	? new Random(seed.Value)
	: new Random();

double[] x = new double[n];
double[] original = new double[n];
double[] noise = new double[n];
double[] observed = new double[n];
double[] fitted = new double[n];

for (int i = 0; i < n; i++)
{
	x[i] = 10.0 * i / (n - 1);
	original[i] = originalK * x[i] + originalB;
	noise[i] = Regression.Normal(random, sigma);
	observed[i] = original[i] + noise[i];
}

var fit = Regression.Fit(x, observed);

for (int i = 0; i < n; i++)
{
	fitted[i] = fit.K * x[i] + fit.B;
}

var text = new StringBuilder();

text.AppendLine(
	$"Варіант {variant}; n={n}; sigma={sigma}; seed={seed?.ToString() ?? "випадковий"}");
text.AppendLine($"Вихідна пряма: y = {originalK:F6}x + {originalB:F6}");
text.AppendLine($"Регресія: y = {fit.K:F6}x + {fit.B:F6}");
text.AppendLine(
	$"SSE={fit.Sse:F6}; R2={fit.R2:F6}; RMSE={Math.Sqrt(fit.Sse / n):F6}");
text.AppendLine(" i      x       y0       noise        y        yFit    residual");

var csv = new StringBuilder("i,x,y0,noise,y,yFit,residual\n");

for (int i = 0; i < n; i++)
{
	double residual = observed[i] - fitted[i];

	text.AppendLine(
		$"{i + 1,2} {x[i],6:F2} {original[i],9:F4} {noise[i],9:F4} " +
		$"{observed[i],9:F4} {fitted[i],9:F4} {residual,9:F4}");

	csv.AppendLine(
		$"{i + 1},{x[i]:R},{original[i]:R},{noise[i]:R}," +
		$"{observed[i]:R},{fitted[i]:R},{residual:R}");
}

Directory.CreateDirectory(output);

File.WriteAllText(
	Path.Combine(output, "results.txt"),
	text.ToString(),
	Encoding.UTF8);

File.WriteAllText(
	Path.Combine(output, "points.csv"),
	csv.ToString(),
	Encoding.UTF8);

File.WriteAllText(
	Path.Combine(output, "summary.json"),
	JsonSerializer.Serialize(
		new
		{
			variant,
			n,
			sigma,
			seed,
			originalK,
			originalB,
			fit,
			meanX = x.Average(),
			meanY = observed.Average(),
			sumX = x.Sum(),
			sumY = observed.Sum(),
			sumXX = x.Sum(v => v * v),
			sumXY = x.Zip(observed, (a, b) => a * b).Sum()
		},
		new JsonSerializerOptions
		{
			WriteIndented = true
		}));

Plot.Save(
	Path.Combine(output, "regression.svg"),
	x,
	original,
	observed,
	fitted,
	fit);
 
Console.Write(text);
Console.WriteLine($"CSV, JSON, SVG і протокол записано в: {Path.GetFullPath(output)}");

return 0;
