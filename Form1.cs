using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace AI_lab1;

public partial class Form1 : Form
{
	private const int SquareWidth = 20;

	private static readonly Color SkaffColour = Color.Gray;
	private static readonly Color TargetColour = Color.Yellow;
	private static readonly Color UsualColour = Color.Red;
	private static readonly Color SideColour = Color.Pink;

	// начальная позиция шкафа (загружается из файла задачи)
	private MegaSkafff? _startSkafffPosition = null;

	// TODO: возможно заменить енумом
	// текущее отображаемое состояние (-1 - ничего не нужно отображать)
	private int _curState = -1;

	// для сбора данных о нахождении шкафа при чтении исходного состояния
	private List<int> Initial_i = [];
	private List<int> Initial_j = [];

	private StateList? _solution = new StateList(); // для хранения решения

	public Form1 ()
	{
		InitializeComponent();
		this.timer1.Interval = 1000;
	}

	private void GetRow (string row, int i) // распарсивание данных об i-ой строке игрового поля
	{
		string[] splitter = row.Split(' ');
		ArgumentNullException.ThrowIfNull(Position.Cells);
		for (int j = 0; j < Position.NCols; j++) {
			switch (splitter[j]) {
			case "0":
				Position.Cells[i, j] = FieldType.Forbidden;
				break;
			case "1":
				Position.Cells[i, j] = FieldType.Usual;
				break;
			case "2":
				Position.Cells[i, j] = FieldType.Aim;
				Position.NAim++; // счётчик количества красных клеток
				break;
			case "3":
				Position.Cells[i, j] = FieldType.Usual;
				Initial_i.Add(i);
				Initial_j.Add(j);
				break;
			}
		}
	}

	private void ReadTask (string fileName) // чтение самой задачи
	{
		string[] recs = File.ReadAllLines(fileName, Encoding.Default);
		Position.NRows = recs.Length;
		Position.NCols = (recs[0].Length + 1) / 2;
		Position.Cells = new FieldType[Position.NRows, Position.NCols];
		Position.NAim = 0;

		Initial_i = new List<int>();
		Initial_j = new List<int>();
		for (int i = 0; i < Position.NRows; i++) {
			GetRow(recs[i], i);
		}

		ObjOrient orient = ObjOrient.Lying;
		// если шкаф занимает 2 клетки, ориентация точно не "лежачая"
		if (Initial_i.Count == 2) {
			// если все координаты i совпадают, ориентация "слева направо"
			orient = (Initial_i.Min() == Initial_i.Max())
				? ObjOrient.LeftToRight
				: ObjOrient.ForwardToBehind;
		}

		_startSkafffPosition = new MegaSkafff(Initial_i.Min(), Initial_j.Min(), orient);
	}


	// выбрать 4 точки для построения 4-угольника
	private static PointF[] Get4 (PointF[] points, int i1, int i2, int i3, int i4)
		=> [points[i1], points[i2], points[i3], points[i4]];

	// партизанская отрисовка куба
	private static void DrawMegaCube (int x0, int y0, Graphics g, Color CTop, Color CRemained)
	{
		PointF[] points = new PointF[8];

		// вычисляем, как должны располагаться нижние 4 вершины на 2D устройстве
		points[0] = new PointF((float)x0, (float)y0);
		points[1] = new PointF((float)(x0 + SquareWidth), (float)y0);
		points[2] = new PointF((float)(x0 + 0.707 * SquareWidth), (float)(y0 + 0.707 * SquareWidth));
		points[3] = new PointF(points[2].X + (float)SquareWidth, points[2].Y);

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
	private static void DrawGameObject (MegaSkafff GamObj, int x_top, int y_top, Graphics g)
	{
		// получить список клеток, занимаемых шкафом
		var occupiedCells = GamObj.GetCoords();
		for (int num = 0; num < occupiedCells.Count; num += 2) {
			int i = occupiedCells[num];
			int j = occupiedCells[num + 1];

			// координаты опорной вершины куба на 2D устройстве
			int cur_x_top = (int)(x_top + (0.707 * SquareWidth * i) + (j * SquareWidth));
			int cur_y_top = (int)(y_top + 0.707 * (i * SquareWidth));

			// рисуем куб
			DrawMegaCube(cur_x_top, cur_y_top, g, SkaffColour, SkaffColour);

			// если ориентация не "лежачая", сверху ещё куб, располагается выше на sq_width, чем нижний
			if (GamObj.orient != ObjOrient.Lying) {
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
	private static void DrawState (MegaSkafff? GamObj, int x_top, int y_top, Graphics g)
	{
		ArgumentNullException.ThrowIfNull(Position.Cells);
		ArgumentNullException.ThrowIfNull(GamObj);

		// рисуем клетки игрового поля
		for (int i = 0; i < Position.NRows; i++) {
			for (int j = Position.NCols - 1; j >= 0; j--) {
				// координаты опорной вершины куба на 2D устройстве
				int cur_x_top = (int)((double)x_top + (double)(0.707 * SquareWidth * i) +
							(double)(j * SquareWidth));
				int cur_y_top = (int)((double)y_top + 0.707 * (double)(i * SquareWidth));

				var curCell = Position.Cells[i, j];

				if (curCell == FieldType.Forbidden) {
					continue;
				}

				DrawMegaCube(cur_x_top, cur_y_top, g, GetColor(curCell), SideColour);
			}
		}

		// рисуем наш шкафчик
		DrawGameObject(GamObj, x_top, y_top - SquareWidth, g); // рисуем шкаф
	}

	// при загрузке формы
	private void Form1_Load (object sender, EventArgs e)
	{
		this.FormBorderStyle = FormBorderStyle.FixedSingle; // запретить resize
		this.MaximizeBox = false; // запретить разворачивать окно
		timer1.Enabled = false; // сделать таймер пока что не тикающим
		numericUpDown1.Maximum = Directory.GetFiles(Application.StartupPath,
			"*.txt").Length - 1;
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
			DrawState(_startSkafffPosition, 5, 90, e.Graphics); // начальная позиция
			return;
		// если решение найдено - показать текущее состояние
		default:
			DrawState(_solution?.S[_curState].GetObjPos(), 5, 90, e.Graphics);
			break;
		}
	}

	private void timer1_Tick (object sender, EventArgs e)
	{
		picState.Refresh(); // показываем текущее состояние

		// переходим к следующему состоянию
		_curState--;

		// TODO: пофиксить nullable
		// если следующего нет - к начальному
		if (_curState == -1) {
			_curState = _solution.S.Count - 1;
		}
	}

	/// <summary>  Вызов функции поиска </summary>
	/// <param name="methodFlag">true для IDDFS, false для DFS</param>
	/// <exception cref="ArgumentNullException"></exception>
	private void OnSolve (bool methodFlag)
	{
		string fileName = "level" + ((int)numericUpDown1.Value).ToString() + ".txt";

		_curState = -1;
		picState.Refresh();

		ReadTask(fileName); // читаем задачу

		// TODO: пофиксить nullable
		// ищем решение
		ArgumentNullException.ThrowIfNull(_startSkafffPosition);
		var (m, solution) = methodFlag
			? Position.IterativeDeepeningDepthFirstSearch(_startSkafffPosition)
			: Position.DepthFirstSearch(_startSkafffPosition);
		_solution = solution;

		_curState = solution.S.Count - 1; // назначаем отображаемое состояние
		picState.Refresh();

		txtResults.Text = "Поиск в глубину" + (methodFlag ? " с итеративным углублением" : "");
		txtResults.Text += ", ходов: " + (solution.S.Count - 1) + Environment.NewLine;
		txtResults.Text += "Результаты измерений: " + m.ToString();

		// запускаем таймер
		timer1.Enabled = true;
		timer1.Start();
	}

	private void btnDFS_Click (object sender, EventArgs e) => OnSolve(false);

	private void buttonIDDFS_Click (object sender, EventArgs e) => OnSolve(true);
}