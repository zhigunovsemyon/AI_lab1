namespace AI_lab1
{
	class PointedState // СОСТОЯНИЕ + УКАЗАТЕЛЬ (понадобится для работы со списками состояний)
	{
		public State S;
		public int pointer;
		public PointedState(State St, int pointer)
		{
			this.pointer = pointer;
			this.S = St.GetCopy();
		}
	}
}