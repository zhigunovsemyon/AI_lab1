namespace AI_lab1;

internal class PointedState // СОСТОЯНИЕ + УКАЗАТЕЛЬ (понадобится для работы со списками состояний)
{
	public readonly State State;
	public readonly int Pointer;
	public PointedState(State state, int pointer)
	{
		Pointer = pointer;
		State = state.GetCopy();
	}
}