namespace AI_lab1;

// СОСТОЯНИЕ + УКАЗАТЕЛЬ (понадобится для работы со списками состояний)
internal class PointedState (State state, int pointer)
{
	public readonly State State = state.GetCopy();
	public readonly int Pointer = pointer;
}