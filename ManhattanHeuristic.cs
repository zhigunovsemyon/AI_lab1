namespace AI_lab1;

// манхэттенская эвристика
internal class ManhattanHeuristic (Field field) : IHeuristic
{
	private readonly Field _field = field;

	public int Estimate (MegaSkafff pos)
	{
		var (aimI, aimJ) = _field.AimTopLeft;
		var manhDist = HeuristicMath.ManhattanDistance(pos.LeftTopI, pos.LeftTopJ, aimI, aimJ);
		return manhDist / 2;
	}
}
