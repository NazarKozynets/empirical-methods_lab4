public record FitResult(
	double K,
	double B,
	double Sse,
	double R2);

static class Regression
{
	public static FitResult Fit(double[] x, double[] y)
	{
		if (x.Length != y.Length ||
			x.Length < 2 ||
			x.Any(v => !double.IsFinite(v)) ||
			y.Any(v => !double.IsFinite(v)))
		{
			throw new ArgumentException("Потрібні принаймні дві скінченні пари (x, y).");
		}

		double meanX = x.Average();
		double meanY = y.Average();

		double sxx = 0;
		double sxy = 0;
		double syy = 0;

		for (int i = 0; i < x.Length; i++)
		{
			double dx = x[i] - meanX;
			double dy = y[i] - meanY;

			sxx += dx * dx;
			sxy += dx * dy;
			syy += dy * dy;
		}

		if (sxx == 0)
		{
			throw new ArgumentException("Значення x мають відрізнятися.");
		}

		double k = sxy / sxx;
		double b = meanY - k * meanX;
		double sse = 0;

		for (int i = 0; i < x.Length; i++)
		{
			double residual = y[i] - (k * x[i] + b);
			sse += residual * residual;
		}

		return new FitResult(
			k,
			b,
			sse,
			syy == 0 ? double.NaN : 1 - sse / syy);
	}

	// Перетворення Бокса–Мюллера. 1-NextDouble() належить (0;1].
	public static double Normal(Random random, double sigma)
	{
		if (!double.IsFinite(sigma) || sigma < 0)
		{
			throw new ArgumentException("Сигма має бути невід'ємною та скінченною.");
		}

		double u1 = 1 - random.NextDouble();
		double u2 = 1 - random.NextDouble();

		return sigma
			* Math.Sqrt(-2 * Math.Log(u1))
			* Math.Cos(2 * Math.PI * u2);
	}
}
