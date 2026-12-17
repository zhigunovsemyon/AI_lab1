using System;
using System.Collections.Generic;
using System.Linq;

namespace AI_lab1;

internal class Field
{
	// начальная позиция шкафа (загружается из файла задачи)
	public MegaSkafff StartSkafff { get; }

	public (int Rows, int Cols) FieldSize => (_numRows, _numCols);

	public int NumGoal => _numGoal;

	// левая верхняя клетка целевой группы клеток
	public (int Row, int Col) AimTopLeft => (_aimTopLeftI, _aimTopLeftJ);

	public FieldType CellAt (int i, int j) => _cells[i, j];

	private readonly int _numRows;
	private readonly int _numCols;

	// само поле
	private readonly FieldType[,] _cells;

	// число помеченных клеток
	private readonly int _numGoal;

	private readonly int _aimTopLeftI;
	private readonly int _aimTopLeftJ;

	private Field (int numCols, int numRows, FieldType[,] cells, int numGoal,
		MegaSkafff startSkafffPos, int aimTopLeftI, int aimTopLeftJ)
	{
		_numCols = numCols;
		_numRows = numRows;
		_cells = cells;
		_numGoal = numGoal;
		StartSkafff = startSkafffPos;
		_aimTopLeftI = aimTopLeftI;
		_aimTopLeftJ = aimTopLeftJ;
	}

	// чтение самой задачи
	public static Field ReadTask (string[] recs)
	{
		var numRows = recs.Length;
		var numCols = (recs[0].Length + 1) / 2;
		var cells = new FieldType[numRows, numCols];
		var numGoal = 0;
		var aimTopLeftI = 0;
		var aimTopLeftJ = 0;
		var aimFound = false;

		// для сбора данных о нахождении шкафа при чтении исходного состояния
		List<int> skaffCells_i = [];
		List<int> skaffCells_j = [];

		for (int i = 0; i < numRows; i++) {
			string[] splitter = recs[i].Split(' ');
			for (int j = 0; j < numCols; j++) {
				switch (splitter[j]) {
				case "0":
					cells[i, j] = FieldType.Forbidden;
					break;
				case "1":
					cells[i, j] = FieldType.Usual;
					break;
				case "2":
					cells[i, j] = FieldType.Aim;
					numGoal++; // счётчик количества красных клеток
					if (!aimFound) {
						aimTopLeftI = i;
						aimTopLeftJ = j;
						aimFound = true;
					}
					break;
				case "3":
					cells[i, j] = FieldType.Usual;
					skaffCells_i.Add(i);
					skaffCells_j.Add(j);
					break;
				}
			}
		}

		ObjOrient orient = ObjOrient.Lying;
		// если шкаф занимает 2 клетки, ориентация точно не "лежачая"
		if (skaffCells_i.Count == 2) {
			// если все координаты i совпадают, ориентация "слева направо"
			orient = (skaffCells_i.Min() == skaffCells_i.Max())
				? ObjOrient.LeftToRight
				: ObjOrient.ForwardToBehind;
		}

		var skafff = new MegaSkafff(skaffCells_i.Min(), skaffCells_j.Min(), orient);
		var field = new Field(numCols, numRows, cells, numGoal, skafff,
			aimTopLeftI, aimTopLeftJ);
		return field;
	}


	// находится ли позиция (i, j) за пределами поля?
	public bool Outside(int i, int j)
	{
		if (i < 0 || i >= _numRows || j < 0 || j >= _numCols) {
			return true;
		}

		return false;
	}

	// является ли клетка (i, j) целевой?
	public bool IsAim(int i, int j)
		=> !Outside(i, j) && _cells[i, j] == FieldType.Aim;

	// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] недопустимым?
	private bool BadPosition(int i_min, int i_max, int j_min, int j_max)
	{
		for (int i = i_min; i <= i_max; i++) {
			for (int j = j_min; j <= j_max; j++) {
				if (Outside(i, j) == true) {
					return true; // запрещён выход за игровое поле
				}

				// запрещена постановка в пропасть
				if (_cells[i, j] == FieldType.Forbidden) {
					return true;
				}
			}
		}
		return false;
	}

	// является ли расположение gobject недопустимым для шкафа?
	public bool BadPosition(MegaSkafff gobject)
	{
		switch (gobject.orient) {
		// ориентация "слева направо": i фиксирован, j - 2 значения
		case ObjOrient.LeftToRight:
			return BadPosition(gobject.i_left_top, gobject.i_left_top,
				gobject.j_left_top, gobject.j_left_top + 1);
		// ориентация "вперёд-назад": j фиксирован, i - 2 значения
		case ObjOrient.ForwardToBehind:
			return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top);
		// лежачая ориентация: i - 2 значения, j - 2 значения
		case ObjOrient.Lying:
		default:
			return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}
	}

	// является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] целевым?
	private bool FinalPosition(int i_min, int i_max, int j_min, int j_max)
	{
		// если число занимаемых шкафом клеток и целевых клеток различно, расположение точно не целевое
		if ((i_max - i_min + 1) * (j_max - j_min + 1) != _numGoal) {
			return false;
		}

		// в противном случае анализируем, как именно расположен шкаф

		int countAim = 0; // счётчик занимаемых шкафом помеченных полей
		for (int i = i_min; i <= i_max; i++) {
			for (int j = j_min; j <= j_max; j++) {
				if (_cells[i, j] == FieldType.Aim) {
					countAim++;
				}
			}
		}

		return (countAim == _numGoal);
	}

	// является ли расположение gobject целевым для шкафа?
	public bool FinalPosition(MegaSkafff gobject)
	{
		switch (gobject.orient) {
		// ориентация "слева направо": i фиксирован, j - 2 значения
		case ObjOrient.LeftToRight:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top,
				gobject.j_left_top, gobject.j_left_top + 1);
		// ориентация "вперёд-назад": j фиксирован, i - 2 значения
		case ObjOrient.ForwardToBehind:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top);
		// лежачая ориентация: i - 2 значения, j - 2 значения
		case ObjOrient.Lying:
		default:
			return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
				gobject.j_left_top, gobject.j_left_top + 1);
		}
	}
}
