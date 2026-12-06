using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace AI_lab1
{
	public partial class Form1 : Form
	{
		// начальная позиция шкафа (загружается из файла задачи)
		private MegaSkafff _initial = null;

		// TODO: возможно заменить енумом
		// текущее отображаемое состояние (-1 - ничего не нужно отображать)
		int _curState = -1;

		// для сбора данных о нахождении шкафа при чтении исходного состояния
		List<int> Initial_i, Initial_j;

		StateList Solution = new StateList(); // для хранения решения

		public Form1 ()
		{
			InitializeComponent();

			// TODO: отказаться от picState нельзя, возможно просто убрать эту линию
			picState.BackgroundImage = Image.FromFile("bg.png");
		}

		void GetRow (string row, int i) // распарсивание данных об i-ой строке игрового поля
		{
			string[] splitter = row.Split(' ');
			for (int j = 0; j < Position.NCols; j++) {
				if (splitter[j] == "0") {
					Position.Cells[i, j] = FieldType.Forbidden;
				}

				if (splitter[j] == "1") {
					Position.Cells[i, j] = FieldType.Usual;
				}

				if (splitter[j] == "2") {
					Position.Cells[i, j] = FieldType.Aim;
					Position.NAim++; // счётчик количества красных клеток
				}

				if (splitter[j] == "3") {
					Position.Cells[i, j] = FieldType.Usual;
					Initial_i.Add(i);
					Initial_j.Add(j);
				}
			}
		}

		void ReadTask (string fileName) // чтение самой задачи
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

			ObjOrient orient = ObjOrient.Fallen;
			// если шкаф занимает 2 клетки, ориентация точно не "лежачая"
			if (Initial_i.Count == 2) {
				// если все координаты i совпадают, ориентация "слева направо"
				orient = (Initial_i.Min() == Initial_i.Max())
					? ObjOrient.LeftToRight
					: ObjOrient.ForwardToBehind;
			}

			_initial = new MegaSkafff(Initial_i.Min(), Initial_j.Min(), orient);
		}

		// для обновления статистики в конце итерации
		private static void UpdateStatist (Meryalka m, StateList opened, StateList closed)
		{
			m.NIter++;
			m.MaxO = Math.Max(m.MaxO, opened.S.Count);
			m.MaxSumLen = Math.Max(m.MaxSumLen, opened.S.Count + closed.S.Count);
		}

		// неинформированный поиск
		Meryalka StupidSearch (bool BFS) // false для поиска в глубину
		{
			// множества открытых и закрытых вершин
			var opened = new StateList();
			var closed = new StateList();

			State temp = new State(_initial);
			opened.InitList(temp);

			Meryalka m = new Meryalka();

			// пока список открытых вершин не опустел
			while (!opened.IsEmpty()) {
				// прочитать и удалить один элемент из списка открытых вершин
				PointedState ps = opened.Extract(BFS);

				// если этот элемент - финальное состояние, решение найдено
				if (ps.S.StateIsFinal() == true) {
					m.EndO = opened.S.Count;
					Solution = StateList.GetStateSpisok(closed, ps);
					return m;
				}

				// добавить проверенное состояние в список закрытых
				closed.AddToList(ps.S, ps.pointer);

				// порождение новых состояний - пытаемся сделать всевозможные ходы из данного состояния
				for (int direction = 0; direction <= 3; direction++) {
					temp = ps.S.GetNewState(direction);

					// если ход в направлении direction был не допустимым
					if (temp == null) {
						continue;
					}

					bool fg = true;

					// есть ли вершина в списке закрытых?
					if (closed.FindState(temp) == true) {
						fg = false;
					}

					// есть ли вершина в списке открытых?
					if (fg == true) {
						if (opened.FindState(temp) == true) {
							fg = false;
						}
					}

					if (fg == true) {
						/* в список открытых вершин помещаются вершины,
							* которых нет в списках открытых и закрытых вершин */
						int prev = closed.S.Count - 1;
						opened.AddToList(temp, prev);
					}
				}

				// обновление мерялки
				UpdateStatist(m, opened, closed);
			}

			return null; // если решение не найдено
		}

		// выбрать 4 точки для построения 4-угольника
		private static PointF[] Get4 (PointF[] points, int i1, int i2, int i3, int i4)
		{
			PointF[] newP = new PointF[4];
			newP[0] = points[i1];
			newP[1] = points[i2];
			newP[2] = points[i3];
			newP[3] = points[i4];
			return newP;
		}

		// партизанская отрисовка куба
		private static void DrawMegaCube (int x0, int y0, int w, Graphics g, Color CTop, Color CRemained)
		{
			PointF[] points = new PointF[8];

			// вычисляем, как должны располагаться нижние 4 вершины на 2D устройстве
			points[0] = new PointF((float)x0, (float)y0);
			points[1] = new PointF((float)(x0 + w), (float)y0);
			points[2] = new PointF((float)(x0 + 0.707 * w), (float)(y0 + 0.707 * w));
			points[3] = new PointF(points[2].X + (float)w, points[2].Y);

			// вычисляем, как должны располагаться верхние 4 вершины на 2D устройстве
			for (var i = 0; i < 4; i++) {
				points[i + 4] = new PointF(points[i].X, points[i].Y - (float)w);
			}

			// список видимых граней
			List<PointF[]> polygons = new List<PointF[]>
			{
				Get4(points, 0, 2, 6, 4), // левая грань
				Get4(points, 3, 2, 6, 7), // передняя грань
				Get4(points, 4, 5, 7, 6) // верхняя грань
			};

			// отрисовать грани как 4-угольники
			Brush[] kist = { new SolidBrush(CRemained), new SolidBrush(CRemained), new SolidBrush(CTop) };
			for (var i = 0; i < 3; i++) {
				g.FillPolygon(kist[i], polygons[i]); // нарисовать 4-угольник
				g.DrawPolygon(Pens.Black, polygons[i]); // выделить границы (рёбра куба)
			}
		}

		// отрисовать шкаф
		void DrawGameObject (MegaSkafff GamObj, int x_top, int y_top, int sq_width, Graphics g)
		{
			List<int> spisok_coor = GamObj.GetCoords(); // получить список клеток, занимаемых шкафом
			for (int num = 0; num < spisok_coor.Count; num += 2) {
				int i = spisok_coor[num], j = spisok_coor[num + 1];

				// координаты опорной вершины куба на 2D устройстве
				int cur_x_top = (int)((double)x_top + (double)(0.707 * sq_width * i) +
							(double)(j * sq_width));
				int cur_y_top = (int)((double)y_top + 0.707 * (double)(i * sq_width));

				// рисуем куб
				DrawMegaCube(cur_x_top, cur_y_top, sq_width, g, Color.Gray, Color.Gray);

				// если ориентация не "лежачая", сверху ещё куб, располагается выше на sq_width, чем нижний
				if (GamObj.orient != ObjOrient.Fallen) {
					DrawMegaCube(cur_x_top, cur_y_top - sq_width, sq_width, g, Color.Gray,
						Color.Gray);
				}
			}
		}

		// определить цвет по типу клетки поля!
		private static Color GetColor (FieldType cell)
			=> (cell == FieldType.Usual)
				? Color.Red
				: Color.Yellow;

		// отрисовка состояния
		void DrawState (MegaSkafff GamObj, int x_top, int y_top, int sq_width, Graphics g)
		{
			// рисуем клетки игрового поля
			for (int i = 0; i < Position.NRows; i++) {
				for (int j = Position.NCols - 1; j >= 0; j--) {
					// координаты опорной вершины куба на 2D устройстве
					int cur_x_top = (int)((double)x_top + (double)(0.707 * sq_width * i) + (double)(j * sq_width));
					int cur_y_top = (int)((double)y_top + 0.707 * (double)(i * sq_width));

					if (Position.Cells[i, j] == FieldType.Forbidden) {
						continue;
					}

					DrawMegaCube(cur_x_top, cur_y_top, sq_width, g,
						GetColor(Position.Cells[i, j]),
						Color.Pink);
				}
			}

			// рисуем наш шкафчик
			DrawGameObject(GamObj, x_top, y_top - sq_width, sq_width, g); // рисуем шкаф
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
			const int w = 20;
			switch (_curState) {
			case -1:
				return; // если ничего не нужно показывать
			// если решение не найдено
			case -2:
				DrawState(_initial, 5, 90, w, e.Graphics); // начальная позиция
				return;
			default:
				// если решение найдено - показать текущее состояние
				DrawState(Solution.S[_curState].GetObjPos(), 5, 90, w, e.Graphics);
				break;
			}
		}

		private void timer1_Tick (object sender, EventArgs e)
		{
			picState.Refresh(); // показываем текущее состояние

			// переходим к следующему состоянию
			_curState--;

			// если следующего нет - к начальному
			if (_curState == -1) {
				_curState = Solution.S.Count - 1;
			}
		}

		void OnSolve (bool BFS)
		{
			string fileName = "level" + ((int)numericUpDown1.Value).ToString() + ".txt";

			_curState = -1;
			picState.Refresh();

			ReadTask(fileName); // читаем задачу
			Meryalka m = StupidSearch(BFS); // ищем решение

			_curState = Solution.S.Count - 1; // назначаем отображаемое состояние
			picState.Refresh();

			txtResults.Text = (BFS) ? "Поиск в ширину" : "Поиск в глубину";
			txtResults.Text += ", ходов: " + (Solution.S.Count - 1) + ", мерялка: " + m;

			// запускаем таймер
			timer1.Enabled = true;
			timer1.Start();
		}

		private void btnBFS_Click (object sender, EventArgs e)
		{
			OnSolve(true);
		}

		private void btnDFS_Click (object sender, EventArgs e)
		{
			OnSolve(false);
		}
	}
}