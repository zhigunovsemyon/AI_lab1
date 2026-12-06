using System.Collections.Generic;

namespace AI_lab1
{
	class MegaSkafff // класс ШКАФ
	{
		// координаты левой верхней занимаемой клетки (если рассматривать доску как матрицу, а не 3D - объект)
		public int i_left_top, j_left_top;
		public ObjOrient orient; // ориентация
		public MegaSkafff(int i_left_top, int j_left_top, ObjOrient orient)
		{
			this.i_left_top = i_left_top;
			this.j_left_top = j_left_top;
			this.orient = orient;
		}

		public MegaSkafff GetCopy() { return new MegaSkafff(i_left_top, j_left_top, orient); }
		public bool EqualWith(MegaSkafff other)
		{
			if (this.i_left_top == other.i_left_top
				&& this.j_left_top == other.j_left_top
				&& this.orient == other.orient) {
				return true;
			}

			return false;
		}

		void MoveFromLeftOrient(int direction) // ход из ориентации "слева направо"
		{
			switch (direction) {
			case 0:
				j_left_top += 2;
				break;
			case 2:
				j_left_top -= 2;
				break;
			case 3:
				i_left_top -= 2;
				orient = ObjOrient.Fallen; // ориентация меняется на "лежачую"
				break;
			case 1:
				i_left_top++;
				orient = ObjOrient.Fallen;
				break;
			}
		}

		void MoveFromForwardOrnt(int direction) // ход из ориентации "назад-вперёд"
		{
			switch (direction) {
			case 0:
				j_left_top++;
				orient = ObjOrient.Fallen;
				break;
			case 2:
				j_left_top-=2;
				orient = ObjOrient.Fallen;
				break;
			case 3:
				i_left_top -= 2;
				break;
			case 1:
				i_left_top+=2;
				break;
			}
		}

		void MoveFromSquare(int direction) // ход из лежачей ориентации
		{
			switch (direction) {
			case 0:
				j_left_top+=2;
				orient = ObjOrient.ForwardToBehind;
				break;
			case 2:
				j_left_top--;
				orient = ObjOrient.ForwardToBehind;
				break;
			case 3:
				i_left_top--;
				orient = ObjOrient.LeftToRight;
				break;
			case 1:
				i_left_top += 2;
				orient = ObjOrient.LeftToRight;
				break;
			}
		}

		public void MakeMove(int direction)
		{
			// TODO: заменить то что ниже на енум
			// direction: 0 - вправо, 1 - вперёд, 2 - влево, 3 - назад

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
}