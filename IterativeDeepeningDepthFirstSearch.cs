using System;
using System.Collections.Generic;

namespace AI_lab1;

// поиск в глубину с итеративным углублением
internal class IterativeDeepeningDepthFirstSearch (Field field) : ISearchAlgorithm
{
	private readonly Field _field = field;

	public (Meryalka Meter, StateList? Solution) Search ()
	{
		var (numRows, numCols) = _field.FieldSize;
		var maxLimit = numRows * numCols * Enum.GetValues<ObjOrient>().Length;
		var m = new Meryalka();
		for (int limit = 0; limit >= 0 && limit < maxLimit; limit++) {
			var sol = DepthLimitedSearch(m, _field.StartSkafff, limit);
			if (sol is not null) {
				return (m, sol);
			}
		}
		return (m, null);
	}

	private StateList? DepthLimitedSearch (Meryalka m, MegaSkafff initial, int limit)
	{
		if (_field.NumGoal is not 2 and not 4) {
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

			if (_field.FinalPosition(ps.State)) {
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
				if (_field.BadPosition(objPos)) {
					continue;
				}

				/* вершина принимается, только если она ещё не встречалась
				* или встретилась на большей глубине */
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
