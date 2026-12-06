namespace AI_lab1
{
	class Meryalka
	{
		public int NIter;

		// макс. суммарная длина списков
		public int MaxSumLen;

		// число вершин в списке открытых вершин - 
		// максимальное и в конце поиска
		public int MaxO, EndO;

		public Meryalka()
		{
			NIter = MaxSumLen = MaxO = EndO = 0;
		}

		public override string ToString()
		{
			return string.Format("Nитераций = {0}, Мax длина О за историю поиска = {1}, " +
						"О в конце поиска = {2}, Макс. O + C за историю поиска = {3}",
				NIter, MaxO, EndO, MaxSumLen);
		}
	}
}