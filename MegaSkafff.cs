using System;
using System.Collections.Generic;

namespace AI_lab1;

internal class MegaSkafff // класс ШКАФ
	(int iLeftTop, int jLeftTop, ObjOrient orient) : IEquatable<MegaSkafff>
{
	// координаты левой верхней занимаемой клетки (если рассматривать доску как матрицу, а не 3D - объект)
	public int i_left_top = iLeftTop, j_left_top = jLeftTop;
	public ObjOrient orient = orient; // ориентация

	public MegaSkafff GetCopy() { return new MegaSkafff(i_left_top, j_left_top, orient); }

	public bool Equals (MegaSkafff? other)
		=> (other is not null)
			&& this.i_left_top == other.i_left_top
			&& this.j_left_top == other.j_left_top
			&& this.orient == other.orient;

	public override bool Equals(Object? other)
		=> other is MegaSkafff ot && this.Equals (ot);


	private void MoveFromLeftOrient(MoveDirection direction) // ход из ориентации "слева направо"
	{
		switch (direction) {
		case MoveDirection.Right:
			j_left_top += 2;
			break;
		case MoveDirection.Left:
			j_left_top -= 2;
			break;
		case MoveDirection.Backward:
			i_left_top -= 2;
			orient = ObjOrient.Fallen; // ориентация меняется на "лежачую"
			break;
		case MoveDirection.Forward:
			i_left_top++;
			orient = ObjOrient.Fallen;
			break;
		default:
			throw new NotImplementedException("Invalid MoveDirection");
		}
	}

	private void MoveFromForwardOrnt(MoveDirection direction) // ход из ориентации "назад-вперёд"
	{
		switch (direction) {
		case MoveDirection.Right:
			j_left_top++;
			orient = ObjOrient.Fallen;
			break;
		case MoveDirection.Left:
			j_left_top-=2;
			orient = ObjOrient.Fallen;
			break;
		case MoveDirection.Backward:
			i_left_top -= 2;
			break;
		case MoveDirection.Forward:
			i_left_top+=2;
			break;
		default:
			throw new NotImplementedException("Invalid MoveDirection");
		}
	}

	private void MoveFromSquare(MoveDirection direction) // ход из лежачей ориентации
	{
		switch (direction) {
		case MoveDirection.Right:
			j_left_top+=2;
			orient = ObjOrient.ForwardToBehind;
			break;
		case MoveDirection.Left:
			j_left_top--;
			orient = ObjOrient.ForwardToBehind;
			break;
		case MoveDirection.Backward:
			i_left_top--;
			orient = ObjOrient.LeftToRight;
			break;
		case MoveDirection.Forward:
			i_left_top += 2;
			orient = ObjOrient.LeftToRight;
			break;
		default:
			throw new NotImplementedException("Invalid MoveDirection");
		}
	}

	public void MakeMove(MoveDirection direction)
	{
		switch (orient) {
		// для каждой ориентации - свои правила
		case ObjOrient.LeftToRight:
			MoveFromLeftOrient(direction);
			return;
		case ObjOrient.ForwardToBehind:
			MoveFromForwardOrnt(direction);
			return;
		case ObjOrient.Fallen:
		default:
			MoveFromSquare(direction);
			break;
		}
	}

	public List <int> GetCoords() // получить список клеток, занимаемых шкафом
	{
		List<int> pairs = new List<int>();

		if (orient == ObjOrient.Fallen || orient == ObjOrient.LeftToRight) {
			pairs.Add(i_left_top);
			pairs.Add(j_left_top + 1);
		}

		pairs.Add(i_left_top);
		pairs.Add(j_left_top);

		if (orient == ObjOrient.Fallen) {
			pairs.Add(i_left_top + 1);
			pairs.Add(j_left_top + 1);
		}

		if (orient == ObjOrient.Fallen || orient == ObjOrient.ForwardToBehind)
		{
			pairs.Add(i_left_top + 1);
			pairs.Add(j_left_top);
		}

		return pairs;
	}
}