static class Checks
{
	public static int Run()
	{
		int passed = 0;
		int failed = 0;

		void Check(string name, Action check)
		{
			try
			{
				check();
				Console.WriteLine($"PASS: {name}");
				passed++;
			}
			catch (Exception e)
			{
				Console.WriteLine($"FAIL: {name}: {e.Message}");
				failed++;
			}
		}

		void Near(
			double actual,
			double expected,
			double tolerance = 1e-10)
		{
			if (!double.IsFinite(actual) ||
				Math.Abs(actual - expected) > tolerance)
			{
				throw new Exception($"{actual} != {expected}");
			}
		}

		void Reject(double[] x, double[] y)
		{
			try
			{
				Regression.Fit(x, y);
			}
			catch (ArgumentException)
			{
				return;
			}

			throw new Exception("Очікувалось відхилення некоректних даних");
		}

		Check("Точна пряма y=2.5x+3", () =>
		{
			var r = Regression.Fit([0, 1, 2, 3], [3, 5.5, 8, 10.5]);

			Near(r.K, 2.5);
			Near(r.B, 3);
			Near(r.Sse, 0);
			Near(r.R2, 1);
		});

		Check("Відомий приклад: k=0.5, b=5/6, SSE=1/6", () =>
		{
			var r = Regression.Fit([0, 1, 2], [1, 1, 2]);

			Near(r.K, 0.5);
			Near(r.B, 5.0 / 6);
			Near(r.Sse, 1.0 / 6);
			Near(r.R2, 0.75);
		});

		Check("Горизонтальна пряма", () =>
		{
			var r = Regression.Fit([0, 1, 2], [4, 4, 4]);

			Near(r.K, 0);
			Near(r.B, 4);
			Near(r.Sse, 0);

			if (!double.IsNaN(r.R2))
			{
				throw new Exception("R2 не визначений для сталої y");
			}
		});

		Check(
			"Однакові x",
			() => Reject([2, 2, 2], [1, 2, 3]));

		Check(
			"Різні довжини",
			() => Reject([1, 2], [1]));

		Check(
			"Менше двох точок",
			() => Reject([1], [2]));

		Check(
			"Нескінченне значення",
			() => Reject([0, 1], [1, double.NaN]));


		Check("Нормальний шум: 100000 значень, μ≈0, σ≈2.2", () =>
		{
			var random = new Random(123);
			var a = Enumerable.Range(0, 100000)
				.Select(_ => Regression.Normal(random, 2.2))
				.ToArray();

			double mean = a.Average();
			double sd = Math.Sqrt(a.Average(v => (v - mean) * (v - mean)));

			Near(mean, 0, 0.03);
			Near(sd, 2.2, 0.03);
		});

		Console.WriteLine($"Результат: {passed} пройдено, {failed} помилок.");

		return failed == 0 ? 0 : 1;
	}
}
