namespace AI_lab1;

internal class State // класс СОСТОЯНИЕ
{
	private readonly MegaSkafff _objPos; // текущая позиция шкафа

	// конструктор (используется для начального состояния)
	public State (MegaSkafff objPos)
	{
		_objPos = objPos.GetCopy();
	}

	// являются ли два состояния одинаковыми?
	public bool EqualWith (State other) => _objPos.Equals(other._objPos);

	// является ли состояние конечным?
	public bool StateIsFinal () => Position.FinalPosition(_objPos);

	// клонирование
	public State GetCopy () => new State(this._objPos);

	// сгенерировать новое состояние путём движения в направлении direction
	public State? GetNewState (MoveDirection direction)
	{
		var nextState = new State(_objPos);
		nextState._objPos.MakeMove(direction); // делаем ход
		return (Position.BadPosition(nextState._objPos))
			? null // если это некорректный ход
			: nextState;
	}

	// доступ к полю ObjPos для прикладного программиста
	public MegaSkafff GetObjPos () => this._objPos.GetCopy();
}