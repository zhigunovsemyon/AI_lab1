using System.Collections.Generic;
using System.Linq;

namespace AI_lab1
{
	class StateList // СПИСОК СОСТОЯНИЙ
	{
		private readonly List<int> _prev = new List<int>(); // указатели

		private readonly List<State> _states = new List<State>(); // состояния
		public IReadOnlyList<State> S => _states;


		// поиск заданного состояния в списке
		public bool FindState (State forSearch)
			=> _states.Any((s) => s.EqualWith(forSearch));


		// добавление в хвост списка
		public void AddToList (State state, int prev)
		{
			_states.Add(state.GetCopy());
			_prev.Add(prev);
		}

		// чтение одного состояния с извлечением
		public PointedState Extract (bool BFS)
		{
			if (IsEmpty()) {
				return null;
			}

			// BFS = взять с противостоящей добавлению стороны,
			// DFS = с той же
			int index = (BFS) ? 0 : (_states.Count - 1);
			PointedState ps = new PointedState(_states[index], _prev[index]);
			_states.RemoveAt(index);
			_prev.RemoveAt(index);
			return ps;
		}

		// добавление начального состояния в список
		public void InitList (State initial)
		{
			_states.Add(initial.GetCopy());
			_prev.Add(-1);
		}

		// получение пройденного пути из списка закрытых вершин
		public static StateList GetStateSpisok (StateList closed, PointedState ps)
		{
			var solution = new StateList();

			// добавляем в список финальное состояние
			solution.AddToList(ps.State, ps.Pointer);
			int pv = ps.Pointer;

			/* добавляем прочие состояния, используя указатели (в итоге
			первый элемент списка - финальное состояние, последний - начальное) */
			while (pv != -1) {
				solution.AddToList(closed._states[pv], closed._prev[pv]);
				pv = closed._prev[pv];
			}

			return solution;
		}

		// является ли список пустым?
		public bool IsEmpty () => (_states.Count == 0);
	}
}