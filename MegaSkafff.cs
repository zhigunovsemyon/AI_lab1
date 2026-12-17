using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace AI_lab1;

// класс ШКАФ
internal class MegaSkafff (int iLeftTop, int jLeftTop, ObjOrient orient)
	: IEquatable<MegaSkafff>
{
	// координаты левой верхней занимаемой клетки
	// (если рассматривать доску как матрицу, а не 3D - объект)
	public int LeftTopI { get; } = iLeftTop;
	public int LeftTopJ { get; } = jLeftTop;

	// ориентация
	public readonly ObjOrient Orient = orient;

	public MegaSkafff GetCopy() => new (LeftTopI, LeftTopJ, Orient);

	public bool Equals (MegaSkafff? other)
		=> (other is not null)
			&& this.LeftTopI == other.LeftTopI
			&& this.LeftTopJ == other.LeftTopJ
			&& this.Orient == other.Orient;

	public override bool Equals(object? other) => this.Equals (other as MegaSkafff);

	public override int GetHashCode () => HashCode.Combine(LeftTopI, LeftTopJ, Orient);


	// создать копию шкафа, сдвинутую на (di, dj)
	private MegaSkafff Move (int di, int dj, ObjOrient newOrient)
		=> new(LeftTopI + di, LeftTopJ + dj, newOrient);

	// ход из ориентации "слева направо"
	private MegaSkafff MoveFromLeftOrient (MoveDirection direction)
		=> direction switch
		{
			MoveDirection.Right => Move(0, 2, Orient),
			MoveDirection.Left => Move(0, -2, Orient),
			MoveDirection.Backward => Move(-2, 0, ObjOrient.Lying), // ориентация меняется на "лежачую"
			MoveDirection.Forward => Move(1, 0, ObjOrient.Lying),
			_ => throw new NotImplementedException("Invalid MoveDirection")
		};

	// ход из ориентации "назад-вперёд"
	private MegaSkafff MoveFromForwardOrnt (MoveDirection direction)
		=> direction switch
		{
			MoveDirection.Right => Move(0, 1, ObjOrient.Lying),
			MoveDirection.Left => Move(0, -2, ObjOrient.Lying),
			MoveDirection.Backward => Move(-2, 0, Orient),
			MoveDirection.Forward => Move(2, 0, Orient),
			_ => throw new InvalidEnumArgumentException("Invalid MoveDirection")
		};

	// ход из лежачей ориентации
	private MegaSkafff MoveFromSquare (MoveDirection direction)
		=> direction switch
		{
			MoveDirection.Right => Move(0, 2, ObjOrient.ForwardToBehind),
			MoveDirection.Left => Move(0, -1, ObjOrient.ForwardToBehind),
			MoveDirection.Backward => Move(-1, 0, ObjOrient.LeftToRight),
			MoveDirection.Forward => Move(2, 0, ObjOrient.LeftToRight),
			_ => throw new InvalidEnumArgumentException("Invalid MoveDirection")
		};

	public MegaSkafff MakeMoved (MoveDirection direction)
		=> Orient switch
		{
			ObjOrient.ForwardToBehind => MoveFromForwardOrnt(direction),
			ObjOrient.LeftToRight => MoveFromLeftOrient(direction),
			ObjOrient.Lying => MoveFromSquare(direction),
			_ => throw new InvalidEnumArgumentException("Invalid MoveDirection")
		};

	public List <int> GetCoords() // получить список клеток, занимаемых шкафом
	{
		List<int> pairs = [];

		if (Orient is ObjOrient.Lying or ObjOrient.LeftToRight) {
			pairs.Add(LeftTopI);
			pairs.Add(LeftTopJ + 1);
		}

		pairs.Add(LeftTopI);
		pairs.Add(LeftTopJ);

		if (Orient is ObjOrient.Lying) {
			pairs.Add(LeftTopI + 1);
			pairs.Add(LeftTopJ + 1);
		}

		if (Orient is ObjOrient.Lying or ObjOrient.ForwardToBehind)
		{
			pairs.Add(LeftTopI + 1);
			pairs.Add(LeftTopJ);
		}

		return pairs;
	}
}