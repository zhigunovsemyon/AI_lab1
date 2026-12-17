using System;
using System.Collections.Generic;
using System.Linq;

namespace AI_lab1;

internal class Level
{
	// начальная позиция шкафа (загружается из файла задачи)
	public readonly MegaSkafff StartSkafff;

	public (int,int) FieldSize => (_numRows, _numCols);

	public FieldType CellAt (int i, int j) => _cells[i, j];

	private readonly int _numRows;
	private readonly int _numCols;

	// само поле
	private readonly FieldType[,] _cells;

	// число помеченных клеток
	private readonly int _numGoal;

	private Level (int numCols, int numRows, FieldType[,] cells, int numGoal, MegaSkafff startSkafffPos)
	{
		_numCols = numCols;
		_numRows = numRows;
		_cells = cells;
		_numGoal = numGoal;
		StartSkafff = startSkafffPos;
	}

	// чтение самой задачи
	public static Level ReadTask (string[] recs)
	{
		var numRows = recs.Length;
		var numCols = (recs[0].Length + 1) / 2;
		var cells = new FieldType[numRows, numCols];
		var numGoal = 0;

		// для сбора данных о нахождении шкафа при чтении исходного состояния
		List<int> skaffCells_i = [];
		List<int> skaffCells_j = [];

		for (int i = 0; i < numRows; i++) {
			string[] splitter = recs[i].Split(' ');
			for (int j = 0; j < numCols; j++) {
				switch (splitter[j]) {
				case "0":
					cells[i, j] = FieldType.Forbidden;
					break;
				case "1":
					cells[i, j] = FieldType.Usual;
					break;
				case "2":
					cells[i, j] = FieldType.Aim;
					numGoal++; // счётчик количества красных клеток
					break;
				case "3":
					cells[i, j] = FieldType.Usual;
					skaffCells_i.Add(i);
					skaffCells_j.Add(j);
					break;
				}
			}
		}

		ObjOrient orient = ObjOrient.Lying;
		// если шкаф занимает 2 клетки, ориентация точно не "лежачая"
		if (skaffCells_i.Count == 2) {
			// если все координаты i совпадают, ориентация "слева направо"
			orient = (skaffCells_i.Min() == skaffCells_i.Max())
				? ObjOrient.LeftToRight
				: ObjOrient.ForwardToBehind;
		}

		var skafff = new MegaSkafff(skaffCells_i.Min(), skaffCells_j.Min(), orient);
		var level = new Level(numCols, numRows, cells, numGoal, skafff);
		return level;
	}


	private bool Outside(int i, int j) // находится ли позиция (i, j) за пределами поля?
	{
		if (i < 0 || i >= _numRows || j < 0 || j >= _numCols) {
			return true;
		}

		return false;
	}

	// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] недопустимым?
	private bool BadPosition(int i_min, int i_max, int j_min, int j_max)
	{
		for (int i = i_min; i <= i_max; i++) {
			for (int j = j_min; j <= j_max; j++) {
				if (Outside(i, j) == true) {
					return true; // запрещён выход за игровое поле
				}

				// запрещена постановка в пропасть
				if (_cells[i, j] == FieldType.Forbidden) {
					return true;
				}
			}
		}
		return false;
	}

	// является ли расположение gobject недопустимым для шкафа?
	private bool BadPosition(MegaSkafff gobject)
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
	private bool FinalPosition(int i_min, int i_max, int j_min, int j_max)
	{
		// если число занимаемых шкафом клеток и целевых клеток различно, расположение точно не целевое
		if ((i_max - i_min + 1) * (j_max - j_min + 1) != _numGoal) {
			return false;
		}

		// в противном случае анализируем, как именно расположен шкаф

		int countAim = 0; // счётчик занимаемых шкафом помеченных полей
		for (int i = i_min; i <= i_max; i++) {
			for (int j = j_min; j <= j_max; j++) {
				if (_cells[i, j] == FieldType.Aim) {
					countAim++;
				}
			}
		}

		return (countAim == _numGoal);
	}

	// является ли расположение gobject целевым для шкафа?
	private bool FinalPosition(MegaSkafff gobject)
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
	public (Meryalka, StateList?) DepthFirstSearch (MegaSkafff initial)
	{
		// множества открытых и закрытых вершин
		var opened = new StateList();
		var closed = new StateList();

		opened.InitList(initial);

		var m = new Meryalka();

		// пока список открытых вершин не опустел
		while (!opened.IsEmpty()) {
			// прочитать и удалить один элемент из списка открытых вершин
			PointedState? ps = opened.Extract();
			ArgumentNullException.ThrowIfNull(ps);

			// если этот элемент - финальное состояние, решение найдено
			if (FinalPosition(ps.State)) {
				m.EndO = opened.Count;
				return (m, StateList.GetFinalPath(closed, ps));
			}

			// добавить проверенное состояние в список закрытых
			closed.AddToList(ps.State, ps.Pointer);

			// порождение новых состояний - пытаемся сделать всевозможные ходы из данного состояния
			foreach (var direction in Enum.GetValues<MoveDirection>()) {
				var temp = ps.State.MakeMoved(direction);

				// если ход в направлении direction был не допустимым
				if (BadPosition(temp)) {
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
				int prev = closed.Count - 1;
				opened.AddToList(temp, prev);
			}

			// обновление мерялки
			m.Update(opened.Count, closed.Count);
		}

		return (m, null); // если решение не найдено
	}



	public (Meryalka, StateList?) IterativeDeepeningDepthFirstSearch (MegaSkafff initial)
	{
		var maxLimit = _numRows * _numCols * Enum.GetValues<ObjOrient>().Length;
		var m = new Meryalka();
		for (int limit = 0; limit >= 0 && limit < maxLimit; limit++) {
			var sol = DepthLimitedSearch(m, initial, limit);
			if (sol is not null) {
				return (m, sol);
			}
		}
		return (m ,null);
	}

	private StateList? DepthLimitedSearch (Meryalka m, MegaSkafff initial, int limit)
	{
		if (_numGoal is not 2 and not 4) {
			return null;
		}

		var opened = new DepthLimitedStateList();
		var closed = new StateList();
		var depths = new DepthIndex();

		opened.InitList(initial);
		depths.TryImprove(initial.GetCopy(), 0);

		while (true) {
			var (ps, depth) = opened.Extract();
			if (ps is null) {
				// список O пуст, но решение не найдено (см ниже)
				return null;
			}

			if (FinalPosition(ps.State)) {
				m.EndO = opened.Count;
				return StateList.GetFinalPath(closed, ps);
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
				m.Update(opened.Count, closed.Count);
				continue;
			}

			foreach (var direction in Enum.GetValues<MoveDirection>()) {
				var objPos = ps.State.MakeMoved(direction);
				// если это некорректный ход
				if (BadPosition(objPos)) {
					continue;
				}

				/* вершина принимается, только если она ещё не встречалась
				или встретилась на большей глубине */
				int nextDepth = depth + 1;
				if (!depths.TryImprove(objPos, nextDepth)) {
					continue;
				}

				/* в список открытых вершин помещаются вершины,
					* которых нет в списках открытых и закрытых вершин */
				int prev = closed.Count - 1;
				opened.AddToList(objPos, prev, nextDepth);
			}

			// обновление мерялки
			m.Update(opened.Count, closed.Count);
		}
	}

	// список открытых вершин, который дополнительно хранит глубину каждой вершины
	private class DepthLimitedStateList
	{
		private readonly StateList _states = new();

		private readonly List<int> _depths = [];

		public int Count => _states.Count;

		public void InitList (MegaSkafff initial)
		{
			_states.InitList(initial);
			_depths.Add(0);
		}

		public void AddToList (MegaSkafff state, int prev, int depth)
		{
			_states.AddToList(state, prev);
			_depths.Add(depth);
		}

		public (PointedState?, int) Extract ()
		{
			PointedState? ps = _states.Extract();
			if (ps is null) {
				return (null, 0);
			}

			int depth = _depths[^1];
			_depths.RemoveAt(_depths.Count - 1);
			return (ps, depth);
		}
	}

	// для каждого встреченного состояния хранит наименьшую известную глубину
	private class DepthIndex
	{
		private readonly List<MegaSkafff> _states = [];

		private readonly List<int> _depths = [];

		// наименьшая известная глубина состояния
		public int LowestDepthOfState (MegaSkafff state)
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
		public bool TryImprove (MegaSkafff state, int depth)
		{
			for (int index = 0; index < _states.Count; index++) {
				if (!_states[index].Equals(state)) {
					continue;
				}

				// уже известна на такой же/меньшей глубине
				if (_depths[index] <= depth) {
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