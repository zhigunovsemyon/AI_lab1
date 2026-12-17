using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace AI_lab1;

public partial class Form1 : Form
{
	private const int SquareWidth = 20;
	private const float F = 0.707f;

	private static readonly Color SkaffColour = Color.Gray;
	private static readonly Color TargetColour = Color.Yellow;
	private static readonly Color UsualColour = Color.Red;
	private static readonly Color SideColour = Color.Pink;

	private Level? _level = null;

	// описание доступного метода поиска
	private sealed record SearchMethod (
		string Title,
		Func<Level, MegaSkafff, (Meryalka, StateList?)> Run);

	// реестр методов поиска: чтобы добавить новый, достаточно дописать сюда строку
	private static readonly SearchMethod[] SearchMethods =
	[
		new("Поиск в глубину", (level, startPos) => level.DepthFirstSearch(startPos)),
		new("Поиск в глубину с итеративным углублением",
			(level, startPos) => level.IterativeDeepeningDepthFirstSearch(startPos)),
	];

	// текущее отображаемое состояние (-1 - ничего не нужно отображать)
	private int _curState = -1;

	// для хранения решения
	private StateList? _solution = null;

	public Form1 ()
	{
		InitializeComponent();
	}


	// выбрать 4 точки для построения 4-угольника
	private static PointF[] Get4 (PointF[] points, int i1, int i2, int i3, int i4)
		=> [points[i1], points[i2], points[i3], points[i4]];

	// партизанская отрисовка куба
	private static void DrawMegaCube (int x0, int y0, Graphics g, Color CTop, Color CRemained)
	{
		PointF[] points = new PointF[8];

		// вычисляем, как должны располагаться нижние 4 вершины на 2D устройстве
		points[0] = new PointF(x0, y0);
		points[1] = new PointF((x0 + SquareWidth), y0);
		points[2] = new PointF(x0 + F * SquareWidth, y0 + F * SquareWidth);
		points[3] = new PointF(points[2].X + SquareWidth, points[2].Y);

		// вычисляем, как должны располагаться верхние 4 вершины на 2D устройстве
		for (var i = 0; i < 4; i++) {
			points[i + 4] = new PointF(points[i].X, points[i].Y - (float)SquareWidth);
		}

		// список видимых граней
		List<PointF[]> polygons =
		[
			Get4(points, 0, 2, 6, 4), // левая грань
			Get4(points, 3, 2, 6, 7), // передняя грань
			Get4(points, 4, 5, 7, 6) // верхняя грань
		];

		// отрисовать грани как 4-угольники
		Brush[] kist = [new SolidBrush(CRemained), new SolidBrush(CRemained), new SolidBrush(CTop)];
		for (var i = 0; i < polygons.Count; i++) {
			g.FillPolygon(kist[i], polygons[i]); // нарисовать 4-угольник
			g.DrawPolygon(Pens.Black, polygons[i]); // выделить границы (рёбра куба)
		}
	}

	// отрисовать шкаф
	private static void DrawGameObject (MegaSkafff skafff, int x_top, int y_top, Graphics g)
	{
		// получить список клеток, занимаемых шкафом
		var occupiedCells = skafff.GetCoords();
		for (int num = 0; num < occupiedCells.Count; num += 2) {
			int i = occupiedCells[num];
			int j = occupiedCells[num + 1];

			// координаты опорной вершины куба на 2D устройстве
			int cur_x_top = (int)(x_top + (F * SquareWidth * i) + (j * SquareWidth));
			int cur_y_top = (int)(y_top + F * (i * SquareWidth));

			// рисуем куб
			DrawMegaCube(cur_x_top, cur_y_top, g, SkaffColour, SkaffColour);

			// если ориентация не "лежачая", сверху ещё куб, располагается выше на sq_width, чем нижний
			if (skafff.orient != ObjOrient.Lying) {
				DrawMegaCube(cur_x_top, cur_y_top - SquareWidth, g, SkaffColour, SkaffColour);
			}
		}
	}

	// определить цвет по типу клетки поля!
	private static Color GetColor (FieldType cell)
		=> (cell == FieldType.Usual)
			? UsualColour
			: TargetColour;

	// отрисовка состояния
	private void DrawState (MegaSkafff skafff, int x_top, int y_top, Graphics g)
	{
		// рисуем клетки игрового поля
		var (nrows, ncols) = _level.FieldSize;
		for (int i = 0; i < nrows; i++) {
			for (int j = ncols - 1; j >= 0; j--) {
				var curCell = _level.CellAt(i, j);

				if (curCell is FieldType.Forbidden) {
					continue;
				}

				// координаты опорной вершины куба на 2D устройстве
				int cur_x_top = (int)(x_top + (F * SquareWidth * i) + (j * SquareWidth));
				int cur_y_top = (int)(y_top + (F * i * SquareWidth));


				DrawMegaCube(cur_x_top, cur_y_top, g, GetColor(curCell), SideColour);
			}
		}

		// рисуем наш шкафчик
		DrawGameObject(skafff, x_top, y_top - SquareWidth, g); // рисуем шкаф
	}

	private void Form1_Load (object sender, EventArgs e)
	{
		this.timer1.Interval = 1000;
		timer1.Enabled = false; // сделать таймер пока что не тикающим

		numericUpDown1.Maximum = Directory.GetFiles(Application.StartupPath,
			"*.txt").Length - 1;

		comboSearchMethod.Items.Clear();
		foreach (var method in SearchMethods) {
			comboSearchMethod.Items.Add(method.Title);
		}
		comboSearchMethod.SelectedIndex = 0;
	}

	// при перерисовке графического окна
	private void picState_Paint (object sender, PaintEventArgs e)
	{
		switch (_curState) {
		// если ничего не нужно показывать
		case -1:
			return;
		// если решение не найдено
		case -2:
			ArgumentNullException.ThrowIfNull(_level);
			DrawState(_level.StartSkafff, 5, 90, e.Graphics); // начальная позиция
			return;
		// если решение найдено - показать текущее состояние
		default:
			ArgumentNullException.ThrowIfNull(_solution);
			DrawState(_solution.CopyAt(_curState), 5, 90, e.Graphics);
			break;
		}
	}

	private void timer1_Tick (object sender, EventArgs e)
	{
		picState.Refresh(); // показываем текущее состояние

		// переходим к следующему состоянию
		if (_curState == -2) {
			return;
		}

		_curState--;

		// TODO: пофиксить nullable
		// если следующего нет - к начальному
		if (_curState == -1) {
			_curState = _solution.Count - 1;
		}
	}

	/// <summary>  Вызов функции поиска </summary>
	/// <exception cref="ArgumentNullException"></exception>
	private void OnSolve ()
	{
		if (comboSearchMethod.SelectedIndex < 0) {
			return;
		}

		string fileName = "level" + ((int)numericUpDown1.Value).ToString() + ".txt";

		_curState = -1;
		picState.Refresh();

		string[] recs = File.ReadAllLines(fileName, Encoding.Default);
		_level = Level.ReadTask(recs);

		// берём метод, выбранный в выпадающем списке
		var method = SearchMethods[comboSearchMethod.SelectedIndex];

		// TODO: пофиксить nullable
		// ищем решение
		var (m, solution) = method.Run(_level, _level.StartSkafff);
		_solution = solution;

		txtResults.Text = method.Title;

		// запускаем таймер
		timer1.Enabled = true;
		timer1.Start();

		if (solution is null) {
			txtResults.Text = "Решение не найдено!";
			_curState = -2;
			picState.Refresh();
			return;
		}
		_curState = solution.Count - 1; // назначаем отображаемое состояние
		picState.Refresh();
		txtResults.Text += ", ходов: " + (solution.Count - 1) + Environment.NewLine;
		txtResults.Text += "Результаты измерений: " + m.ToString();

	}

	private void btnSolve_Click (object sender, EventArgs e) => OnSolve();
}