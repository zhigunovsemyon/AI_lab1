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
		public bool FindState (State ForSearch)
			=> _states.Any((s) => s.EqualWith(ForSearch));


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
		public void InitList (State Initial)
		{
			_states.Add(Initial.GetCopy());
			_prev.Add(-1);
		}

		// получение пройденного пути из списка закрытых вершин
		public static StateList GetStateSpisok (StateList Closed, PointedState PS)
		{
			var solution = new StateList();

			// добавляем в список финальное состояние
			solution.AddToList(PS.S, PS.pointer);
			int pv = PS.pointer;

			/* добавляем прочие состояния, используя указатели (в итоге
			первый элемент списка - финальное состояние, последний - начальное) */
			while (pv != -1) {
				solution.AddToList(Closed._states[pv], Closed._prev[pv]);
				pv = Closed._prev[pv];
			}

			return solution;
		}

		// является ли список пустым?
		public bool IsEmpty () => (_states.Count == 0);
	}
}