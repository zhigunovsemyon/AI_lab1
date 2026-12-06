namespace AI_lab1
{
	class Meryalka
	{
		public int NIter = 0;

		// макс. суммарная длина списков
		public int MaxSumLen = 0;

		// число вершин в списке открытых вершин -
		// максимальное и в конце поиска
		public int MaxO = 0, EndO = 0;

		public Meryalka()
		{
		}

		public override string ToString()
			=> $"Nитераций = {NIter}, Мax длина О за историю поиска = {MaxO}, " +
			$"О в конце поиска = {EndO}, Макс. O + C за историю поиска = {MaxSumLen}";
	}
}