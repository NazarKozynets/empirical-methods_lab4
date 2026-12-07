using System.Globalization;
using System.Text;

static class Plot
{
	public static void Save(
		string path,
		double[] x,
		double[] original,
		double[] observed,
		double[] fitted,
		FitResult fit)
	{
		double low = Math.Floor(original.Concat(observed).Concat(fitted).Min() / 5) * 5;
		double high = Math.Ceiling(original.Concat(observed).Concat(fitted).Max() / 5) * 5;

		double X(double v) => 70 + v / 10 * 780;
		double Y(double v) => 470 - (v - low) / (high - low) * 390;
		string F(double v) =>
			v.ToString("0.###", CultureInfo.InvariantCulture);

		var s = new StringBuilder(
			"<svg xmlns='http://www.w3.org/2000/svg' " +
			"width='920' height='570' viewBox='0 0 920 570'>");

		s.Append(
			"<rect width='920' height='570' fill='white'/>" +
			"<g font-family='Arial' font-size='15' fill='#222'>");
		s.Append(
			"<text x='460' y='28' text-anchor='middle'>Лінійна регресія: варіант 11, n = 21</text>");

		for (int i = 0; i <= 10; i += 2)
		{
			s.Append(
				$"<path d='M{F(X(i))} 80V470' stroke='#ddd'/>" +
				$"<text x='{F(X(i))}' y='495' text-anchor='middle'>{i}</text>");
		}

		for (double v = low; v <= high; v += 5)
		{
			s.Append(
				$"<path d='M70 {F(Y(v))}H850' stroke='#ddd'/>" +
				$"<text x='57' y='{F(Y(v) + 5)}' text-anchor='end'>{F(v)}</text>");
		}

		s.Append(
			"<path d='M70 80V470H850' fill='none' stroke='#222'/>" +
			"<text x='868' y='478'>x</text><text x='58' y='67'>y</text>");

		void Line(double[] values, string color, string dash)
		{
			string points = string.Join(
				" ",
				x.Select((v, i) => $"{F(X(v))},{F(Y(values[i]))}"));

			s.Append(
				$"<polyline points='{points}' fill='none' stroke='{color}' " +
				$"stroke-width='2.5' stroke-dasharray='{dash}'/>");
		}

		Line(original, "#222222", "8 5");
		Line(fitted, "#c04432", "none");

		for (int i = 0; i < x.Length; i++)
		{
			s.Append(
				$"<circle cx='{F(X(x[i]))}' cy='{F(Y(observed[i]))}' r='4' fill='#235a9e'/>");
		}

		s.Append("<text x='70' y='530'>Чорний пунктир: y = 2.5x + 3</text>");
		s.Append("<text x='70' y='554' fill='#235a9e'>Сині точки: зашумлені дані</text>");
		s.Append(
			$"<text x='450' y='530' fill='#c04432'>Регресія: y = {F(fit.K)}x + {F(fit.B)}</text>");
		s.Append($"<text x='450' y='554'>R² = {F(fit.R2)}</text></g></svg>");

		File.WriteAllText(
			path,
			s.ToString(),
			Encoding.UTF8);
	}
}
