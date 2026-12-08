using System;

namespace AI_lab1;

internal static class Position // класс ИГРОВОЕ ПОЛЕ
{
	public static int NRows, NCols; // размеры
	public static int NAim; // число помеченных клеток
	public static FieldType[,]? Cells = null; // само поле

	private static bool Outside(int i, int j) // находится ли позиция (i, j) за пределами поля?
	{
		if (i < 0 || i >= NRows || j < 0 || j >= NCols) {
			return true;
		}

		return false;
	}

	// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] недопустимым?
	private static bool BadPosition(int i_min, int i_max, int j_min, int j_max)
	{
		ArgumentNullException.ThrowIfNull(Position.Cells);
		for (int i = i_min; i <= i_max; i++) {
			for (int j = j_min; j <= j_max; j++) {
				if (Outside(i, j) == true) {
					return true; // запрещён выход за игровое поле
				}

				// запрещена постановка в пропасть
				if (Cells[i, j] == FieldType.Forbidden) {
					return true;
				}
			}
		}
		return false;
	}

	// является ли расположение gobject недопустимым для шкафа?
	public static bool BadPosition(MegaSkafff gobject)
	{
		switch (gobject.orient) {
		// ориентация "слева направо": i фиксирован, j - 2 значения
		case ObjOrient.LeftToRight:
			return BadPosition(gobject.i_left_top, gobject.i_left_top,
				gobject.j_left_top, gobject.j_left_top + 1);
		// ориентация "вперёд-назад": j фиксирован, i - 2 значения
		case ObjOrient.ForwardToBehind:
			return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top);
		// лежачая ориентация: i - 2 значения, j - 2 значения
		case ObjOrient.Fallen:
		default:
			return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}
	}

	// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] целевым?
	private static bool FinalPosition(int i_min, int i_max, int j_min, int j_max)
	{
		ArgumentNullException.ThrowIfNull(Position.Cells);
		// если число занимаемых шкафом клеток и целевых клеток различно, расположение точно не целевое
		if ((i_max - i_min + 1) * (j_max - j_min + 1) != NAim) {
			return false;
		}

		// в противном случае анализируем, как именно расположен шкаф

		int countAim = 0; // счётчик занимаемых шкафом помеченных полей
		for (int i = i_min; i <= i_max; i++) {
			for (int j = j_min; j <= j_max; j++) {
				if (Cells[i, j] == FieldType.Aim) {
					countAim++;
				}
			}
		}

		return (countAim == NAim);
	}

	// является ли расположение gobject целевым для шкафа?
	public static bool FinalPosition(MegaSkafff gobject)
	{
		switch (gobject.orient) {
		// ориентация "слева направо": i фиксирован, j - 2 значения
		case ObjOrient.LeftToRight:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top,
				gobject.j_left_top, gobject.j_left_top + 1);
		// ориентация "вперёд-назад": j фиксирован, i - 2 значения
		case ObjOrient.ForwardToBehind:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top);
		// лежачая ориентация: i - 2 значения, j - 2 значения
		case ObjOrient.Fallen:
		default:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}
	}

	// неинформированный поиск
	// false для поиска в глубину
	public static (Meryalka, StateList?) StupidSearch (bool bfs, MegaSkafff? initial)
	{
		ArgumentNullException.ThrowIfNull(initial);
		// множества открытых и закрытых вершин
		var opened = new StateList();
		var closed = new StateList();

		State? temp = new State(initial);
		opened.InitList(temp);

		Meryalka m = new Meryalka();

		// пока список открытых вершин не опустел
		while (!opened.IsEmpty()) {
			// прочитать и удалить один элемент из списка открытых вершин
			PointedState? ps = opened.Extract(bfs);
			ArgumentNullException.ThrowIfNull(ps);

			// если этот элемент - финальное состояние, решение найдено
			if (ps.State.StateIsFinal() == true) {
				m.EndO = opened.S.Count;
				return (m, StateList.GetStateSpisok(closed, ps));
			}

			// добавить проверенное состояние в список закрытых
			closed.AddToList(ps.State, ps.Pointer);

			// порождение новых состояний - пытаемся сделать всевозможные ходы из данного состояния
			MoveDirection[] directions =
			[
				MoveDirection.Right,
				MoveDirection.Forward,
				MoveDirection.Left,
				MoveDirection.Backward
			];
			foreach (var direction in directions) {
				temp = ps.State.GetNewState(direction);

				// если ход в направлении direction был не допустимым
				if (temp == null) {
					continue;
				}

				// есть ли вершина в списке закрытых?
				if (closed.FindState(temp)) {
					continue;
				}

				// есть ли вершина в списке открытых?
				if (opened.FindState(temp)) {
					continue;
				}

				/* в список открытых вершин помещаются вершины,
				* которых нет в списках открытых и закрытых вершин */
				int prev = closed.S.Count - 1;
				opened.AddToList(temp, prev);
			}

			// обновление мерялки
			m.Update(opened.S.Count, closed.S.Count);
		}

		return (m,null); // если решение не найдено
	}
}