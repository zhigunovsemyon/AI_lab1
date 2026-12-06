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
			if (this.i_left_top == other.i_left_top && this.j_left_top == other.j_left_top &&
			this.orient == other.orient)
				return true;
			return false;
		}

		void MoveFromLeftOrient(int direction) // ход из ориентации "слева направо"
		{
			if (direction == 0) j_left_top += 2;
			if (direction == 2) j_left_top -= 2;
			if (direction == 3)
			{
				i_left_top -= 2;
				orient = ObjOrient.fallen; // ориентация меняетс на "лежачую"
			}

			if (direction == 1) { i_left_top++; orient = ObjOrient.fallen; }
		}

		void MoveFromForwardOrnt(int direction) // ход из ориентации "назад-вперёд"
		{
			if (direction == 0) { j_left_top++; orient = ObjOrient.fallen; }
			if (direction == 2) { j_left_top-=2; orient = ObjOrient.fallen; }
			if (direction == 3) i_left_top -= 2;
			if (direction == 1) i_left_top+=2;
		}

		void MoveFromSquare(int direction) // ход из лежачей ориентации
		{
			if (direction == 0) { j_left_top+=2; orient = ObjOrient.forwardToBehind; }
			if (direction == 2) { j_left_top--; orient = ObjOrient.forwardToBehind; }
			if (direction == 3) { i_left_top--; orient = ObjOrient.leftToRight; }
			if (direction == 1) { i_left_top += 2; orient = ObjOrient.leftToRight; }
		}

		public void MakeMove(int direction)
		{
			// direction: 0 - вправо, 1 - вперёд, 2 - влево, 3 - назад

			// для каждой ориентации - свои правила
			if (orient == ObjOrient.leftToRight)
			{
				MoveFromLeftOrient(direction);
				return;
			}

			if (orient == ObjOrient.forwardToBehind)
			{
				MoveFromForwardOrnt(direction);
				return;
			}

			MoveFromSquare(direction);
		}

		public List <int> GetCoords() // получить список клеток, занимаемых шкафом
		{
			List<int> pairs = new List<int>();

			if (orient == ObjOrient.fallen || orient == ObjOrient.leftToRight)
			{
				pairs.Add(i_left_top);
				pairs.Add(j_left_top + 1);
			}

			pairs.Add(i_left_top);
			pairs.Add(j_left_top);

			if (orient == ObjOrient.fallen)
			{
				pairs.Add(i_left_top + 1);
				pairs.Add(j_left_top + 1);
			}
			if (orient == ObjOrient.fallen || orient == ObjOrient.forwardToBehind)
			{
				pairs.Add(i_left_top + 1);
				pairs.Add(j_left_top);
			}

			return pairs;
		}
	}
}