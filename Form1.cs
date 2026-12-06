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
        MegaSkafff Initial = null; // начальная позиция шкафа (загружается из файла задачи)
        int cur_state = -1; // текущее отображаемое состояние (-1 - ничего не нужно отображать)

        // для сбора данных о нахождении шкафа при чтении исходного состояния
        List<int> Initial_i, Initial_j;

        StateList Solution = new StateList(); // для хранения решения

        public Form1()
        {
            InitializeComponent();
            picState.BackgroundImage = Image.FromFile("bg.png");
        }

        void GetRow(string row, int i) // распарсивание данных об i-ой строке игрового поля
        {
            string[] splitter = row.Split(' ');
            for (int j = 0; j < Position.NCols; j++)
            {
                if (splitter[j] == "0") Position.Cells[i, j] = FieldType.forbidden;
                if (splitter[j] == "1") Position.Cells[i, j] = FieldType.usual;
                if (splitter[j] == "2")
                { 
                    Position.Cells[i, j] = FieldType.aim;
                    Position.NAim++; // счётчик количества красных клеток
                }
                if (splitter[j] == "3")
                {
                    Position.Cells[i, j] = FieldType.usual;
                    Initial_i.Add(i);
                    Initial_j.Add(j);
                }
            }
        }

        void ReadTask(string FileName) // чтение самой задачи
        {
            string [] recs = File.ReadAllLines(FileName, Encoding.Default);
            Position.NRows = recs.Length;
            Position.NCols = (recs[0].Length + 1) / 2;
            Position.Cells = new FieldType[Position.NRows, Position.NCols];
            Position.NAim = 0;

            Initial_i = new List<int>();
            Initial_j = new List<int>();
            for (int i = 0; i < Position.NRows; i++)
                GetRow(recs[i], i);

            ObjOrient orient = ObjOrient.fallen;
            if (Initial_i.Count == 2) // если шкаф занимает 2 клетки, ориентация точно не "лежачая"
            {
                // если все координаты i совпадают, ориентация "слева направо"
                if (Initial_i.Min() == Initial_i.Max())
                    orient = ObjOrient.leftToRight;
                else orient = ObjOrient.forwardToBehind;
            }
            Initial = new MegaSkafff(Initial_i.Min(), Initial_j.Min(), orient);
        }

        // для обновления статистики в конце итерации
        void UpdateStatist(Meryalka m, StateList Opened, StateList Closed)
        {
            m.NIter++;
            m.MaxO = Math.Max(m.MaxO, Opened.S.Count);
            m.MaxSumLen = Math.Max(m.MaxSumLen, Opened.S.Count + Closed.S.Count);
        }

        // неинформированный поиск
        Meryalka StupidSearch(bool BFS) // false для поиска в глубину
        {
            // множества открытых и закрытых вершин
            StateList Opened = new StateList();
            StateList Closed = new StateList();

            State Temp = new State(Initial);
            Opened.InitList(Temp);

            Meryalka m = new Meryalka();

            // пока список открытых вершин не опустел
            while (!Opened.IsEmpty())
            {
                // прочитать и удалить один элемент из списка открытых вершин
                PointedState PS = Opened.Extract(BFS);

                // если этот элемент - финальное состояние, решение найдено
                if (PS.S.StateIsFinal() == true)
                {
                    m.EndO = Opened.S.Count;
                    Solution = StateList.GetStateSpisok(Closed, PS);
                    return m;
                }

                // добавить проверенное состояние в список закрытых
                Closed.AddToList(PS.S, PS.pointer);

                // порождение новых состояний - пытаемся сделать всевозможные ходы из данного состояния
                for (int direction = 0; direction <= 3; direction++)
                {
                    Temp = PS.S.GetNewState(direction);

                    if (Temp != null) // если ход в направлении direction был допустимым
                    {
                        bool fg = true;

                        // есть ли вершина в списке закрытых?
                        if (Closed.FindState(Temp) == true) fg = false;

                        // есть ли вершина в списке открытых?
                        if (fg == true)
                            if (Opened.FindState(Temp) == true) fg = false;

                        if (fg == true)
                        {
                            /* в список открытых вершин помещаются вершины,
                                * которых нет в списках открытых и закрытых вершин */
                            int prev = Closed.S.Count - 1;
                            Opened.AddToList(Temp, prev);
                        }
                    }
                }

                // обновление мерялки
                UpdateStatist(m, Opened, Closed);
            }

            return null; // если решение не найдено
        }

        // выбрать 4 точки для построения 4-угольника
        PointF[] Get4(PointF[] points, int i1, int i2, int i3, int i4)
        {
            PointF[] new_p = new PointF[4];
            new_p[0] = points[i1];
            new_p[1] = points[i2];
            new_p[2] = points[i3];
            new_p[3] = points[i4];
            return new_p;
        }

        // партизанская отрисовка куба
        void DrawMegaCube(int x0, int y0, int w, Graphics g, Color CTop, Color CRemained)
        {
            PointF [] points = new PointF[8];

            // вычисляем, как должны располагаться нижние 4 вершины на 2D устройстве
            points[0] = new PointF((float)x0, (float)y0);
            points[1] = new PointF((float)(x0 + w), (float)y0);
            points[2] = new PointF((float)(x0 + 0.707 * w), (float)(y0 + 0.707 * w));
            points[3] = new PointF(points[2].X + (float)w, points[2].Y);

            // вычисляем, как должны располагаться верхние 4 вершины на 2D устройстве
            int i;
            for (i = 0; i < 4; i++)
                points[i + 4] = new PointF(points[i].X, points[i].Y - (float)w);

            List <PointF[]> polygons = new List<PointF[]>(); // список видимых граней
            polygons.Add(Get4(points, 0, 2, 6, 4)); // левая грань
            polygons.Add(Get4(points, 3, 2, 6, 7)); // передняя грань
            polygons.Add(Get4(points, 4, 5, 7, 6)); // верхняя грань

            // отрисовать грани как 4-угольники
            Brush [] kist = { new SolidBrush(CRemained), new SolidBrush(CRemained), new SolidBrush(CTop)};
            for (i = 0; i < 3; i++)
            {
                g.FillPolygon(kist[i], polygons[i]); // нарисовать 4-угольник
                g.DrawPolygon(Pens.Black, polygons[i]); // выделить границы (рёбра куба)
            }
        }

        // отрисовать шкаф
        void DrawGameObject(MegaSkafff GamObj, int x_top, int y_top, int sq_width, Graphics g)
        {
            List<int> spisok_coor = GamObj.GetCoords(); // получить список клеток, занимаемых шкафом
            for (int num = 0; num < spisok_coor.Count; num += 2)
            {
                int i = spisok_coor[num], j = spisok_coor[num + 1];

                // координаты опорной вершины куба на 2D устройстве
                int cur_x_top = (int)((double)x_top + (double)(0.707 * sq_width * i) + (double)(j * sq_width));
                int cur_y_top = (int)((double)y_top + 0.707 * (double)(i * sq_width));

                // рисуем куб
                DrawMegaCube(cur_x_top, cur_y_top, sq_width, g, Color.Gray, Color.Gray);

                // если ориентация не "лежачая", сверху ещё куб, располагается выше на sq_width, чем нижний
                if (GamObj.orient != ObjOrient.fallen)
                    DrawMegaCube(cur_x_top, cur_y_top - sq_width, sq_width, g, Color.Gray, Color.Gray);
            }
        }

        Color GetColor(FieldType cell) // определить цвет по типу клетки поля!
        {
            if (cell == FieldType.usual) return Color.Red;
            return Color.Yellow;
        }

        // отрисовка состояния
        void DrawState(MegaSkafff GamObj, int x_top, int y_top, int sq_width, Graphics g)
        {
            // рисуем клетки игрового поля
            for (int i = 0; i < Position.NRows; i++)
                for (int j = Position.NCols - 1; j >= 0; j--)
                {
                    // координаты опорной вершины куба на 2D устройстве
                    int cur_x_top = (int)((double)x_top + (double)(0.707 * sq_width * i) + (double)(j * sq_width));
                    int cur_y_top = (int)((double)y_top + 0.707 * (double)(i * sq_width));

                    if (Position.Cells[i, j] != FieldType.forbidden)
                    {
                        DrawMegaCube(cur_x_top, cur_y_top, sq_width, g, GetColor(Position.Cells[i, j]),
                            Color.Pink);
                    }
                }

            // рисуем наш шкафчик
            DrawGameObject(GamObj, x_top, y_top - sq_width, sq_width, g); // рисуем шкаф
        }

        // при загрузке формы
        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // запретить resize
            this.MaximizeBox = false; // запретить разворачивать окно
            timer1.Enabled = false; // сделать таймер пока что не тикающим
            numericUpDown1.Maximum = Directory.GetFiles(Application.StartupPath,
                "*.txt").Length - 1;
        }

        // при перерисовке графического окна
        private void picState_Paint(object sender, PaintEventArgs e)
        {
            int w = 20;
            if (cur_state == -1) return; // если ничего не нужно показывать
            if (cur_state == -2) // если решение не найдено
            {
                DrawState(Initial, 5, 90, w, e.Graphics); // начальная позиция
                return;
            }
            
            // если решение найдено - показать текущее состояние
            DrawState(Solution.S[cur_state].GetObjPos(), 5, 90, w, e.Graphics);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            picState.Refresh(); // показываем текущее состояние

            // переходим к следующему состоянию
            cur_state--;

            // если следующего нет - к начальному
            if (cur_state == -1)
                cur_state = Solution.S.Count - 1;
        }

        void OnSolve(bool BFS)
        {
            string FName = "level" + ((int)numericUpDown1.Value).ToString() + ".txt";

            cur_state = -1;
            picState.Refresh();

            ReadTask(FName); // читаем задачу       
            Meryalka m = StupidSearch(BFS); // ищем решение

            cur_state = Solution.S.Count - 1; // назначаем отображаемое состояние
            picState.Refresh();

            txtResults.Text = (BFS) ? "Поиск в ширину" : "Поиск в глубину";
            txtResults.Text += ", ходов: " + (Solution.S.Count - 1) + ", мерялка: " + m;

            // запускаем таймер
            timer1.Enabled = true;
            timer1.Start();
        }

        private void btnBFS_Click(object sender, EventArgs e)
        {
            OnSolve(true);
        }

        private void btnDFS_Click(object sender, EventArgs e)
        {
            OnSolve(false);
        }
    }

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