using System.Collections.Generic;
using System.Linq;

namespace AI_lab1
{
	class StateList // СПИСОК СОСТОЯНИЙ
	{
		public List<State> S = new List<State>(); // состояния
		public List<int> Prev = new List<int>(); // указатели

		// поиск заданного состояния в списке
		public bool FindState (State ForSearch)
			=> this.S.Any((s) => s.EqualWith(ForSearch));


		// добавление в хвост списка
		public void AddToList (State St, int prev)
		{
			this.S.Add(St.GetCopy());
			this.Prev.Add(prev);
		}

		// чтение одного состояния с извлечением
		public PointedState Extract (bool BFS)
		{
			if (IsEmpty()) {
				return null;
			}

			// BFS = взять с противостоящей добавлению стороны,
			// DFS = с той же
			int index = (BFS) ? 0 : (S.Count - 1);
			PointedState ps = new PointedState(this.S[index], this.Prev[index]);
			S.RemoveAt(index);
			Prev.RemoveAt(index);
			return ps;
		}

		// добавление начального состояния в список
		public void InitList (State Initial)
		{
			this.S.Add(Initial.GetCopy());
			this.Prev.Add(-1);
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
				solution.AddToList(Closed.S[pv], Closed.Prev[pv]);
				pv = Closed.Prev[pv];
			}

			return solution;
		}

		// является ли список пустым?
		public bool IsEmpty () => (this.S.Count == 0);
	}
}