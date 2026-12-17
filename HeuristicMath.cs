using System;

namespace AI_lab1;

internal static class HeuristicMath
{
	public static int ManhattanDistance (int i, int j, int i2, int j2)
		=> Math.Abs(i2 - i) + Math.Abs(j2 - j);
}
