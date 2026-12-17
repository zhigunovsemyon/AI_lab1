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
	public readonly int i_left_top = iLeftTop;
	public readonly int j_left_top = jLeftTop;

	// ориентация
	public readonly ObjOrient orient = orient;

	public MegaSkafff GetCopy() => new (i_left_top, j_left_top, orient);

	public bool Equals (MegaSkafff? other)
		=> (other is not null)
			&& this.i_left_top == other.i_left_top
			&& this.j_left_top == other.j_left_top
			&& this.orient == other.orient;

	public override bool Equals(object? other) => this.Equals (other as MegaSkafff);

	public override int GetHashCode () => HashCode.Combine(i_left_top, j_left_top, orient);


	// создать копию шкафа, сдвинутую на (di, dj)
	private MegaSkafff Move (int di, int dj, ObjOrient newOrient)
		=> new(i_left_top + di, j_left_top + dj, newOrient);

	// ход из ориентации "слева направо"
	private MegaSkafff MoveFromLeftOrient (MoveDirection direction)
		=> direction switch
		{
			MoveDirection.Right => Move(0, 2, orient),
			MoveDirection.Left => Move(0, -2, orient),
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
			MoveDirection.Backward => Move(-2, 0, orient),
			MoveDirection.Forward => Move(2, 0, orient),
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
		=> orient switch
		{
			ObjOrient.ForwardToBehind => MoveFromForwardOrnt(direction),
			ObjOrient.LeftToRight => MoveFromLeftOrient(direction),
			ObjOrient.Lying => MoveFromSquare(direction),
			_ => throw new InvalidEnumArgumentException("Invalid MoveDirection")
		};

	public List <int> GetCoords() // получить список клеток, занимаемых шкафом
	{
		List<int> pairs = [];

		if (orient is ObjOrient.Lying or ObjOrient.LeftToRight) {
			pairs.Add(i_left_top);
			pairs.Add(j_left_top + 1);
		}

		pairs.Add(i_left_top);
		pairs.Add(j_left_top);

		if (orient is ObjOrient.Lying) {
			pairs.Add(i_left_top + 1);
			pairs.Add(j_left_top + 1);
		}

		if (orient is ObjOrient.Lying or ObjOrient.ForwardToBehind)
		{
			pairs.Add(i_left_top + 1);
			pairs.Add(j_left_top);
		}

		return pairs;
	}
}