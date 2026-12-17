namespace AI_lab1;

// общий контракт алгоритма поиска
internal interface ISearchAlgorithm
{
	(Meryalka Meter, StateList? Solution) Search ();
}
