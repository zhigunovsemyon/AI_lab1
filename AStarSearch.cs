using System;
using System.Collections.Generic;

namespace AI_lab1;

// информированный поиск A*
internal class AStarSearch (Field field, IHeuristic heuristic) : ISearchAlgorithm
{
	private readonly Field _field = field;
	private readonly IHeuristic _heuristic = heuristic;

	public (Meryalka Meter, StateList? Solution) Search ()
	{
		var opened = new PriorityQueue<AStarNode, int>();
		var openedStates = new HashSet<MegaSkafff>();
		var closedStates = new HashSet<MegaSkafff>();
		var bestG = new Dictionary<MegaSkafff, int>();

		var start = _field.StartSkafff.GetCopy();
		var startNode = new AStarNode(start, 0, _heuristic.Estimate(start), null);
		opened.Enqueue(startNode, startNode.F);
		openedStates.Add(start);
		bestG[start] = 0;

		var m = new Meryalka();

		while (opened.Count > 0) {
			var node = opened.Dequeue();
			// устаревшая запись: состояние уже найдено с меньшей стоимостью
			if (node.G != bestG[node.State]) {
				continue;
			}

			openedStates.Remove(node.State);

			// если этот элемент - финальное состояние, решение найдено
			if (_field.FinalPosition(node.State)) {
				m.EndO = openedStates.Count;
				return (m, node.BuildSolution());
			}

			closedStates.Add(node.State);

			// порождение новых состояний - пытаемся сделать всевозможные ходы
			foreach (var direction in Enum.GetValues<MoveDirection>()) {
				var next = node.State.MakeMoved(direction);

				// если это некорректный ход
				if (_field.BadPosition(next)) {
					continue;
				}

				int newG = node.G + 1;

				// путь к состоянию уже известен и не хуже нового
				if (bestG.TryGetValue(next, out int knownG)) {
					if (newG >= knownG) {
						continue;
					}
				}

				bestG[next] = newG;
				int newF = newG + _heuristic.Estimate(next);
				var nextNode = new AStarNode(next, newG, newF, node);

				// если состояние было закрыто, но найден более дешёвый путь,
				// возвращаем его в открытый список
				closedStates.Remove(next);
				openedStates.Add(next);
				opened.Enqueue(nextNode, newF);
			}

			// обновление мерялки
			m.Update(openedStates.Count, closedStates.Count);
		}

		return (m, null); // если решение не найдено
	}


	private sealed class AStarNode (MegaSkafff state, int g, int f, AStarNode? parent)
	{
		public MegaSkafff State { get; } = state;
		public int G { get; } = g;
		public int F { get; } = f;
		private AStarNode? Parent { get; } = parent;

		// восстановление пути по родительским ссылкам (финальное -> начальное)
		public StateList BuildSolution ()
		{
			var path = new List<MegaSkafff>();
			for (AStarNode? node = this; node is not null; node = node.Parent) {
				path.Add(node.State);
			}
			return StateList.FromPath(path);
		}
	}
}
