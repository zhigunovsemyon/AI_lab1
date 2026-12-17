using System.Collections.Generic;
using System.Linq;

namespace AI_lab1;

internal class StateList // СПИСОК СОСТОЯНИЙ
{
	private readonly List<int> _prev = []; // указатели

	private readonly List<MegaSkafff> _states = []; // состояния

	public int Count => _states.Count;

	// доступ к состоянию по индексу (возвращается копия)
	public MegaSkafff CopyAt(int index) => _states[index].GetCopy();


	// поиск заданного состояния в списке
	public bool FindState (MegaSkafff forSearch) => _states.Any((s) => s.Equals(forSearch));


	// добавление в хвост списка
	public void AddToList (MegaSkafff state, int prev)
	{
		_states.Add(state.GetCopy());
		_prev.Add(prev);
	}

	// чтение одного состояния с извлечением
	public PointedState? Extract ()
	{
		if (IsEmpty()) {
			return null;
		}

		int index = _states.Count - 1;
		PointedState ps = new PointedState(_states[index], _prev[index]);
		_states.RemoveAt(index);
		_prev.RemoveAt(index);
		return ps;
	}

	// добавление начального состояния в список
	public void InitList (MegaSkafff initial)
	{
		_states.Add(initial.GetCopy());
		_prev.Add(-1);
	}

	// получение пройденного пути из списка закрытых вершин
	public static StateList GetFinalPath (StateList closed, PointedState finalState)
	{
		var solution = new StateList();

		// добавляем в список финальное состояние
		int pv = finalState.Pointer;
		solution.AddToList(finalState.State, pv);

		/* добавляем прочие состояния, используя указатели (в итоге
		первый элемент списка - финальное состояние, последний - начальное) */
		while (pv != -1) {
			solution.AddToList(closed._states[pv], closed._prev[pv]);
			pv = closed._prev[pv];
		}

		return solution;
	}

	// создание списка состояний из готового пути (в порядке финальное -> начальное)
	public static StateList FromPath (IReadOnlyList<MegaSkafff> path)
	{
		var solution = new StateList();
		foreach (var state in path) {
			solution.AddToList(state, -1);
		}
		return solution;
	}

	// является ли список пустым?
	public bool IsEmpty () => (_states.Count == 0);
}