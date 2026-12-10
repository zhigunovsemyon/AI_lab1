using System;
using System.Collections.Generic;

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
		case ObjOrient.Lying:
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
		case ObjOrient.Lying:
		default:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}
	}

	// неинформированный поиск
	public static (Meryalka, StateList?) DepthFirstSearch (MegaSkafff initial)
	{
		return DepthLimitedSearch(initial, int.MaxValue);
	}



	public static (Meryalka, StateList?) IterativeDeepeningDepthFirstSearch (MegaSkafff initial)
	{
		StateList? solution = null;
		Meryalka? m = null;
		for (int limit = 0; limit >= 0; limit++) {
			var (roundM, sol) = DepthLimitedSearch(initial, limit);
			m = roundM;
			if (sol is not null) {
				return (m, sol);
			}
		}
		return (m,null);
	}

	public static (Meryalka, StateList?) DepthLimitedSearch (MegaSkafff initial, int limit)
	{
		var opened = new DepthLimitedStateList();
		var closed = new StateList();
		/* без ограничения глубины повторно раскрывать вершины не нужно,
		* поэтому улучшаем глубину только при поиске с лимитом */
		var depths = new DepthIndex(limit != int.MaxValue);

		opened.InitList(new State(initial));
		depths.TryImprove(new State(initial), 0);

		Meryalka m = new Meryalka();

		MoveDirection[] directions =
		[
			MoveDirection.Right,
			MoveDirection.Forward,
			MoveDirection.Left,
			MoveDirection.Backward
		];
		while (true) {
			PointedState? ps = opened.Extract(out int depth);
			if (ps is null) {
				// список O пуст, но решение не найдено (см ниже)
				return (m,null);
			}

			if (ps.State.StateIsFinal()) {
				m.EndO = opened.Count;
				return (m, StateList.GetStateSpisok(closed, ps));
			}

			/* если эту вершину уже раскрывали на меньшей глубине, то у неё было
			* больше оставшегося лимита - повторное раскрытие ничего не даст */
			if (depth > depths.LowestDepthOfState(ps.State)) {
				continue;
			}

			closed.AddToList(ps.State, ps.Pointer);

			/* вершины на предельной глубине не раскрываются -
			* именно это и ограничивает поиск в глубину заданной глубиной */
			if (depth >= limit) {
				m.Update(opened.Count, closed.S.Count);
				continue;
			}

			foreach (var direction in directions) {
				var temp = ps.State.GetNewState(direction);

				if (temp is null) {
					continue;
				}

				/* вершина принимается, только если она ещё не встречалась
				или встретилась на большей глубине */
				int nextDepth = depth + 1;
				if (!depths.TryImprove(temp, nextDepth)) {
					continue;
				}

				/* в список открытых вершин помещаются вершины,
					* которых нет в списках открытых и закрытых вершин */
				int prev = closed.S.Count - 1;
				opened.AddToList(temp, prev, nextDepth);
			}

			// обновление мерялки
			m.Update(opened.Count, closed.S.Count);
		}
	}

	// список открытых вершин, который дополнительно хранит глубину каждой вершины
	private sealed class DepthLimitedStateList
	{
		private readonly StateList _states = new();

		private readonly List<int> _depths = [];

		public int Count => _states.S.Count;

		public void InitList (State initial)
		{
			_states.InitList(initial);
			_depths.Add(0);
		}

		public void AddToList (State state, int prev, int depth)
		{
			_states.AddToList(state, prev);
			_depths.Add(depth);
		}

		public PointedState? Extract (out int depth)
		{
			depth = 0;
			PointedState? ps = _states.Extract();
			if (ps is null) {
				return null;
			}

			depth = _depths[^1];
			_depths.RemoveAt(_depths.Count - 1);
			return ps;
		}
	}

	// для каждого встреченного состояния хранит наименьшую известную глубину
	private sealed class DepthIndex (bool allowReexpand)
	{
		private readonly List<State> _states = [];

		private readonly List<int> _depths = [];

		// наименьшая известная глубина состояния
		public int LowestDepthOfState (State state)
		{
			for (int index = 0; index < _states.Count; index++) {
				if (_states[index].Equals(state)) {
					return _depths[index];
				}
			}

			return int.MaxValue;
		}

		/* запоминает глубину состояния, если она меньше уже известной;
		* возвращает false, если состояние уже известно на такой же
		* или меньшей глубине (тогда новая ветвь бесполезна) */
		public bool TryImprove (State state, int depth)
		{
			for (int index = 0; index < _states.Count; index++) {
				if (!_states[index].Equals(state)) {
					continue;
				}

				// уже известна на такой же/меньшей глубине
				if (!allowReexpand || (_depths[index] <= depth)) {
					return false;
				}

				// можно улучшить глубину
				_depths[index] = depth;
				return true;
			}

			_states.Add(state.GetCopy());
			_depths.Add(depth);
			return true;
		}
	}
}