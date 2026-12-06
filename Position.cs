namespace AI_lab1
{
	class Position // класс ИГРОВОЕ ПОЛЕ
	{
		public static int NRows, NCols; // размеры
		public static FieldType[,] Cells; // само поле
		public static int NAim; // число помеченных клеток

		static bool Outside(int i, int j) // находится ли позиция (i, j) за пределами поля?
		{
			if (i < 0 || i >= NRows || j < 0 || j >= NCols) return true;
			return false;
		}

		// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] недопустимым?
		static bool BadPosition(int i_min, int i_max, int j_min, int j_max)
		{
			for (int i = i_min; i <= i_max; i++)
			for (int j = j_min; j <= j_max; j++)
			{
				if (Outside(i, j) == true) return true; // запрещён выход за игровое поле
				if (Cells[i, j] == FieldType.Forbidden) // запрещена постановка в пропасть
					return true;
			}
			return false;
		}

		// является ли расположение gobject недопустимым для шкафа?
		public static bool BadPosition(MegaSkafff gobject)
		{
			// ориентация "слева направо": i фиксирован, j - 2 значения
			if (gobject.orient == ObjOrient.leftToRight)
				return BadPosition(gobject.i_left_top, gobject.i_left_top,
					gobject.j_left_top, gobject.j_left_top + 1);

			// ориентация "вперёд-назад": j фиксирован, i - 2 значения
			if (gobject.orient == ObjOrient.forwardToBehind)
				return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
					gobject.j_left_top, gobject.j_left_top);

			// лежачая ориентация: i - 2 значения, j - 2 значения
			return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}

		// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] целевым?
		static bool FinalPosition(int i_min, int i_max, int j_min, int j_max)
		{
			// если число занимаемых шкафом клеток и целевых клеток различно, расположение точно не целевое
			if ((i_max - i_min + 1) * (j_max - j_min + 1) != NAim) return false;

			// в противном случае анализируем, как именно расположен шкаф

			int count_aim = 0; // счётчик занимаемых шкафом помеченных полей
			for (int i = i_min; i <= i_max; i++)
			for (int j = j_min; j <= j_max; j++)
				if (Cells[i, j] == FieldType.Aim) count_aim++;

			if (count_aim == NAim) return true;
			return false;
		}

		// является ли расположение gobject целевым для шкафа?
		public static bool FinalPosition(MegaSkafff gobject)
		{
			// ориентация "слева направо": i фиксирован, j - 2 значения
			if (gobject.orient == ObjOrient.leftToRight)
				return FinalPosition(gobject.i_left_top, gobject.i_left_top,
					gobject.j_left_top, gobject.j_left_top + 1);

			// ориентация "вперёд-назад": j фиксирован, i - 2 значения
			if (gobject.orient == ObjOrient.forwardToBehind)
				return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
					gobject.j_left_top, gobject.j_left_top);

			// лежачая ориентация: i - 2 значения, j - 2 значения
			return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}
	}
}