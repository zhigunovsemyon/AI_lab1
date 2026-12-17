using System;
using System.Collections.Generic;

namespace AI_lab1;

// эвристика с суммой расстояний до ближайших целевых клеток
internal class SumDistancesHeuristic (Field field) : IHeuristic
{
	private readonly Field _field = field;

	public int Estimate (MegaSkafff pos)
	{
		var coords = pos.GetCoords();
		int cellCount = coords.Count / 2;

		int sumDist = 0;
		for (int k = 0; k < coords.Count; k += 2) {
			sumDist += DistToNearestAim(coords[k], coords[k + 1]);
		}

		// учесть, что если занято 2 клетки, то в каждой из них два кубика
		if (cellCount == 2) {
			sumDist *= 2;
		}

		return sumDist / 6;
	}

	private bool IsAim(int i, int j) => (_field.CellAt(i, j) == FieldType.Aim);

	private int DistToNearestAim (int iFrom, int jFrom)
	{
		var (aimI, aimJ) = _field.AimTopLeft;
		int maxAimI = aimI;
		int maxAimJ = aimJ;

		if (IsAim(aimI + 1, aimJ)) {
			maxAimI++;
		}
		if (IsAim(aimI, aimJ + 1)) {
			maxAimJ++;
		}

		int curMin = int.MaxValue;
		for (int i = aimI; i <= maxAimI; i++) {
			for (int j = aimJ; j <= maxAimJ; j++) {
				int curValue = HeuristicMath.ManhattanDistance(iFrom, jFrom, i, j);
				curMin = Math.Min(curMin, curValue);
			}
		}
		return curMin;
	}
}
