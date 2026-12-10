namespace AI_lab1;

// СОСТОЯНИЕ + УКАЗАТЕЛЬ (понадобится для работы со списками состояний)
internal class PointedState (MegaSkafff state, int pointer)
{
	public readonly MegaSkafff State = state.GetCopy();
	public readonly int Pointer = pointer;
}