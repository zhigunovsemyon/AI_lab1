using System;

namespace AI_lab1;

// неинформированный поиск в глубину
internal class DepthFirstSearch (Field field) : ISearchAlgorithm
{
	private readonly Field _field = field;

	public (Meryalka Meter, StateList? Solution) Search ()
	{
		// множества открытых и закрытых вершин
		var opened = new StateList();
		var closed = new StateList();

		opened.InitList(_field.StartSkafff);

		var m = new Meryalka();

		// пока список открытых вершин не опустел
		while (!opened.IsEmpty()) {
			// прочитать и удалить один элемент из списка открытых вершин
			PointedState? ps = opened.Extract();
			ArgumentNullException.ThrowIfNull(ps);

			// если этот элемент - финальное состояние, решение найдено
			if (_field.FinalPosition(ps.State)) {
				m.EndO = opened.Count;
				return (m, StateList.GetFinalPath(closed, ps));
			}

			// добавить проверенное состояние в список закрытых
			closed.AddToList(ps.State, ps.Pointer);

			// порождение новых состояний - пытаемся сделать всевозможные ходы из данного состояния
			foreach (var direction in Enum.GetValues<MoveDirection>()) {
				var temp = ps.State.MakeMoved(direction);

				// если ход в направлении direction был не допустимым
				if (_field.BadPosition(temp)) {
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
}
