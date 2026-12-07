using System;

namespace AI_lab1
{
	class Meryalka
	{
		public int NIter { get; private set; } = 0;

		// максимальная суммарная длина списков
		public int MaxSumLen { get; private set; } = 0;

		// максимальное число вершин в списке открытых
		public int MaxO  { get; private set; }= 0;

		// число вершин в списке открытых в конце поиска
		public int EndO  { get; set; }= 0;

		public Meryalka()
		{
		}

		// для обновления статистики в конце итерации
		public void Update (int openedCount, int closedCount)
		{
			this.NIter++;
			this.MaxO = Math.Max(this.MaxO, openedCount);
			this.MaxSumLen = Math.Max(this.MaxSumLen, openedCount + closedCount);
		}

		public override string ToString()
			=> $"Nитераций = {NIter}, Мax длина О за историю поиска = {MaxO}, " +
			$"О в конце поиска = {EndO}, Макс. O + C за историю поиска = {MaxSumLen}";
	}
}