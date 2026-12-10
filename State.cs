using System;

namespace AI_lab1;

// TODO: избавиться от него по возможности
// класс СОСТОЯНИЕ
internal class State (MegaSkafff objPos) : IEquatable<State>
{
	// текущая позиция шкафа
	private readonly MegaSkafff _objPos = objPos.GetCopy();

	public bool Equals (State? other) => _objPos.Equals(other?._objPos);
	public override bool Equals (object? other) => _objPos.Equals((other as State)?._objPos);

	public State GetCopy () => new State(this._objPos);

	// доступ к полю ObjPos для прикладного программиста
	public MegaSkafff GetObjPos () => this._objPos.GetCopy();
}