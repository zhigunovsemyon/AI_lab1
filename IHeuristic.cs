namespace AI_lab1;

// эвристическая оценка оставшегося числа ходов
internal interface IHeuristic
{
	int Estimate (MegaSkafff pos);
}
