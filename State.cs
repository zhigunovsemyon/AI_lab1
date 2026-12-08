using System;

namespace AI_lab1;

// класс СОСТОЯНИЕ
internal class State (MegaSkafff objPos) : IEquatable<State>
{
	private readonly MegaSkafff _objPos = objPos.GetCopy(); // текущая позиция шкафа

	// являются ли два состояния одинаковыми?
	public bool Equals (State? other) => _objPos.Equals(other?._objPos);
	public override bool Equals (object? other) => _objPos.Equals((other as State)?._objPos);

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