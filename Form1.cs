using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace AI_lab1;

public partial class Form1 : Form
{
	private const float F = 0.707f;
	private const float FieldPadding = 6f;


	private static readonly Color SkaffColour = Color.Gray;
	private static readonly Color TargetColour = Color.Yellow;
	private static readonly Color UsualColour = Color.Red;
	private static readonly Color SideColour = Color.Pink;

	private Field? _field = null;

	// текущие параметры отрисовки поля
	private float _sceneWidth;   // ширина сцены в клетках
	private float _sceneHeight;  // высота сцены в клетках
	private float _squareWidth;  // размер клетки на экране
	private float _fieldOffsetX; // отступ сцены от левого края области
	private float _fieldOffsetY; // отступ сцены от верхнего края области

	// описание доступного метода поиска
	private sealed record SearchMethod (
		string Title,
		Func<Field, ISearchAlgorithm> Create);

	// реестр методов поиска: чтобы добавить новый, достаточно дописать сюда строку
	private static readonly SearchMethod[] SearchMethods =
	[
		new("Поиск в глубину", field => new DepthFirstSearch(field)),
		new("Поиск в глубину с итеративным углублением",
			field => new IterativeDeepeningDepthFirstSearch(field)),
		new("A* (манхэттенская)",
			field => new AStarSearch(field, new ManhattanHeuristic(field))),
		new("A* (с суммой расстояний)",
			field => new AStarSearch(field, new SumDistancesHeuristic(field))),
	];

	// текущее отображаемое состояние (-1 - ничего не нужно отображать)
	private int _curState = -1;

	// для хранения решения
	private StateList? _solution = null;

	public Form1 () => InitializeComponent();

	// выбрать 4 точки для построения 4-угольника
	private static PointF[] Get4 (PointF[] points, int i1, int i2, int i3, int i4)
		=> [points[i1], points[i2], points[i3], points[i4]];

	// партизанская отрисовка куба
	private static void DrawMegaCube (float x0, float y0, float squareWidth,
		Graphics g, Color CTop, Color CRemained)
	{
		PointF[] points = new PointF[8];

		// вычисляем, как должны располагаться нижние 4 вершины на 2D устройстве
		points[0] = new PointF(x0, y0);
		points[1] = new PointF(x0 + squareWidth, y0);
		points[2] = new PointF(x0 + F * squareWidth, y0 + F * squareWidth);
		points[3] = new PointF(points[2].X + squareWidth, points[2].Y);

		// вычисляем, как должны располагаться верхние 4 вершины на 2D устройстве
		for (var i = 0; i < 4; i++) {
			points[i + 4] = new PointF(points[i].X, points[i].Y - squareWidth);
		}

		// список видимых граней
		List<PointF[]> polygons =
		[
			Get4(points, 0, 2, 6, 4), // левая грань
			Get4(points, 3, 2, 6, 7), // передняя грань
			Get4(points, 4, 5, 7, 6) // верхняя грань
		];

		// отрисовать грани как 4-угольники
		using var pen = new Pen(Color.Black);
		using var sideBrush = new SolidBrush(CRemained);
		using var topBrush = new SolidBrush(CTop);
		Brush[] kist = [sideBrush, sideBrush, topBrush];
		for (var i = 0; i < polygons.Count; i++) {
			g.FillPolygon(kist[i], polygons[i]); // нарисовать 4-угольник
			g.DrawPolygon(pen, polygons[i]); // выделить границы (рёбра куба)
		}
	}

	// отрисовать шкаф
	private static void DrawGameObject (MegaSkafff skafff, float x_top, float y_top, float sqWidth, Graphics g)
	{
		// получить список клеток, занимаемых шкафом
		var occupiedCells = skafff.GetCoords();
		for (int num = 0; num < occupiedCells.Count; num += 2) {
			int i = occupiedCells[num];
			int j = occupiedCells[num + 1];

			// координаты опорной вершины куба на 2D устройстве
			float cur_x_top = x_top + F * sqWidth * i + j * sqWidth;
			float cur_y_top = y_top + F * sqWidth * i;

			// рисуем куб
			DrawMegaCube(cur_x_top, cur_y_top, sqWidth, g, SkaffColour, SkaffColour);

			// если ориентация не "лежачая", сверху ещё куб, располагается выше на sq_width, чем нижний
			if (skafff.orient != ObjOrient.Lying) {
				DrawMegaCube(cur_x_top, cur_y_top - sqWidth, sqWidth,
					g, SkaffColour, SkaffColour);
			}
		}
	}

	// определить цвет по типу клетки поля!
	private static Color GetColor (FieldType cell)
		=> (cell == FieldType.Usual)
			? UsualColour
			: TargetColour;

	// пересчитать размер сцены, размер клетки и отступы под текущую область отрисовки
	private void UpdateFieldLayout ()
	{
		if (_field is null) {
			return;
		}

		var (nrows, ncols) = _field.FieldSize;

		/* размеры всей сцены в клетках: по ширине — ncols + F*nrows,
		* по высоте — F*nrows плюс 3 клетки сверху под объёмный шкаф */
		_sceneWidth = ncols + F * nrows;
		_sceneHeight = F * nrows + 3f;

		float availWidth = Math.Max(1f, picState.ClientSize.Width - 2f * FieldPadding);
		float availHeight = Math.Max(1f, picState.ClientSize.Height - 2f * FieldPadding);

		// размер клетки подбираем так, чтобы сцена целиком вписалась в область
		_squareWidth = Math.Min(availWidth / _sceneWidth, availHeight / _sceneHeight);

		// центрируем сцену по горизонтали и вертикали
		_fieldOffsetX = FieldPadding + (availWidth - _sceneWidth * _squareWidth) / 2f;
		_fieldOffsetY = FieldPadding + (availHeight - _sceneHeight * _squareWidth) / 2f + 3f * _squareWidth;
	}

	private void DrawState (MegaSkafff skafff, Graphics g)
	{
		if (_field is null) {
			return;
		}

		var (nrows, ncols) = _field.FieldSize;

		// рисуем клетки игрового поля
		for (int i = 0; i < nrows; i++) {
			for (int j = ncols - 1; j >= 0; j--) {
				var curCell = _field.CellAt(i, j);

				if (curCell is FieldType.Forbidden) {
					continue;
				}

				// координаты опорной вершины куба на 2D устройстве
				float cur_x_top = _fieldOffsetX + F * _squareWidth * i + j * _squareWidth;
				float cur_y_top = _fieldOffsetY + F * _squareWidth * i;

				DrawMegaCube(cur_x_top, cur_y_top, _squareWidth, g,
					GetColor(curCell), SideColour);
			}
		}

		// рисуем наш шкафчик
		DrawGameObject(skafff, _fieldOffsetX, _fieldOffsetY - _squareWidth, _squareWidth, g);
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

		// не позволяем окну стать больше рабочей области экрана,
		// чтобы отрисовываемое поле не уходило за его пределы
		MaximumSize = Screen.FromControl(this).WorkingArea.Size;

		// при изменении размера области пересчитываем раскладку и перерисовываем поле
		picState.Resize += picState_Resize;
	}

	private void picState_Resize (object? sender, EventArgs e)
	{
		UpdateFieldLayout();
		picState.Invalidate();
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
			ArgumentNullException.ThrowIfNull(_field);
			DrawState(_field.StartSkafff, e.Graphics); // начальная позиция
			return;
		// если решение найдено - показать текущее состояние
		default:
			ArgumentNullException.ThrowIfNull(_solution);
			DrawState(_solution.CopyAt(_curState), e.Graphics);
			break;
		}
	}

	private void timer1_Tick (object sender, EventArgs e)
	{
		picState.Refresh(); // показываем текущее состояние

		// переходим к следующему состоянию
		if (_solution is null) {
			return;
		}

		_curState--;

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
		_field = Field.ReadTask(recs);
		UpdateFieldLayout();

		// берём метод, выбранный в выпадающем списке,
		// и внедряем в него текущее поле
		var method = SearchMethods[comboSearchMethod.SelectedIndex];
		var algorithm = method.Create(_field);

		// ищем решение
		var (m, solution) = algorithm.Search();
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
		txtResults.Text += $"Результаты измерений: {m}";

	}

	private void btnSolve_Click (object sender, EventArgs e) => OnSolve();
}