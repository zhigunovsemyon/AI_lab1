using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AI_lab1
{
    enum ObjOrient // ориентация шкафа
    {
        leftToRight, // слева направо
        forwardToBehind, // противоположная первой
        fallen // лежит 4 квадратами
    }

    enum FieldType // тип клетки игрового поля
    {
        usual, // обычная
        forbidden, // пропасть
        aim // целевая (помеченная)
    }

    class MegaSkafff // класс ШКАФ
    {
        // координаты левой верхней занимаемой клетки (если рассматривать доску как матрицу, а не 3D - объект)
        public int i_left_top, j_left_top; 
        public ObjOrient orient; // ориентация
        public MegaSkafff(int i_left_top, int j_left_top, ObjOrient orient)
        {
            this.i_left_top = i_left_top;
            this.j_left_top = j_left_top;
            this.orient = orient;
        }

        public MegaSkafff GetCopy() { return new MegaSkafff(i_left_top, j_left_top, orient); }
        public bool EqualWith(MegaSkafff other)
        {
            if (this.i_left_top == other.i_left_top && this.j_left_top == other.j_left_top &&
                this.orient == other.orient)
                return true;
            return false;
        }

        void MoveFromLeftOrient(int direction) // ход из ориентации "слева направо"
        {
            if (direction == 0) j_left_top += 2;
            if (direction == 2) j_left_top -= 2;
            if (direction == 3)
            {
                i_left_top -= 2;
                orient = ObjOrient.fallen; // ориентация меняетс на "лежачую"
            }

            if (direction == 1) { i_left_top++; orient = ObjOrient.fallen; }
        }

        void MoveFromForwardOrnt(int direction) // ход из ориентации "назад-вперёд"
        {
            if (direction == 0) { j_left_top++; orient = ObjOrient.fallen; }
            if (direction == 2) { j_left_top-=2; orient = ObjOrient.fallen; }
            if (direction == 3) i_left_top -= 2;
            if (direction == 1) i_left_top+=2;
        }

        void MoveFromSquare(int direction) // ход из лежачей ориентации
        {
            if (direction == 0) { j_left_top+=2; orient = ObjOrient.forwardToBehind; }
            if (direction == 2) { j_left_top--; orient = ObjOrient.forwardToBehind; }
            if (direction == 3) { i_left_top--; orient = ObjOrient.leftToRight; }
            if (direction == 1) { i_left_top += 2; orient = ObjOrient.leftToRight; }
        }

        public void MakeMove(int direction)
        {
            // direction: 0 - вправо, 1 - вперёд, 2 - влево, 3 - назад

            // для каждой ориентации - свои правила
            if (orient == ObjOrient.leftToRight)
            {
                MoveFromLeftOrient(direction);
                return;
            }

            if (orient == ObjOrient.forwardToBehind)
            {
                MoveFromForwardOrnt(direction);
                return;
            }

            MoveFromSquare(direction);
        }

        public List <int> GetCoords() // получить список клеток, занимаемых шкафом
        {
            List<int> pairs = new List<int>();

            if (orient == ObjOrient.fallen || orient == ObjOrient.leftToRight)
            {
                pairs.Add(i_left_top);
                pairs.Add(j_left_top + 1);
            }

            pairs.Add(i_left_top);
            pairs.Add(j_left_top);

            if (orient == ObjOrient.fallen)
            {
                pairs.Add(i_left_top + 1);
                pairs.Add(j_left_top + 1);
            }
            if (orient == ObjOrient.fallen || orient == ObjOrient.forwardToBehind)
            {
                pairs.Add(i_left_top + 1);
                pairs.Add(j_left_top);
            }

            return pairs;
        }
    }

    class Position // класс ИГРОВОЕ ПОЛЕ
    {
        public static int NRows, NCols; // размеры
        public static FieldType[,] Cells; // само поле
        public static int NAim; // число помеченных клеток

        static bool Outside(int i, int j) // находится ли позиция (i, j) за пределами поля?
        {
            if (i < 0 || i >= NRows || j < 0 || j >= NCols) return true;
            return false;
        }

        // является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] недопустимым?
        static bool BadPosition(int i_min, int i_max, int j_min, int j_max)
        {
            for (int i = i_min; i <= i_max; i++)
                for (int j = j_min; j <= j_max; j++)
                {
                    if (Outside(i, j) == true) return true; // запрещён выход за игровое поле
                    if (Cells[i, j] == FieldType.forbidden) // запрещена постановка в пропасть
                        return true;
                }
            return false;
        }
       
        // является ли расположение gobject недопустимым для шкафа?
        public static bool BadPosition(MegaSkafff gobject)
        {
            // ориентация "слева направо": i фиксирован, j - 2 значения
            if (gobject.orient == ObjOrient.leftToRight)
                return BadPosition(gobject.i_left_top, gobject.i_left_top,
                    gobject.j_left_top, gobject.j_left_top + 1);

            // ориентация "вперёд-назад": j фиксирован, i - 2 значения
            if (gobject.orient == ObjOrient.forwardToBehind)
                return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
                    gobject.j_left_top, gobject.j_left_top);

            // лежачая ориентация: i - 2 значения, j - 2 значения
            return BadPosition(gobject.i_left_top, gobject.i_left_top + 1,
                gobject.j_left_top, gobject.j_left_top + 1);
        }

        // является ли расположение шкафа в области [i_min, i_max] x [j_min, j_max] целевым?
        static bool FinalPosition(int i_min, int i_max, int j_min, int j_max)
        {
            // если число занимаемых шкафом клеток и целевых клеток различно, расположение точно не целевое
            if ((i_max - i_min + 1) * (j_max - j_min + 1) != NAim) return false;

            // в противном случае анализируем, как именно расположен шкаф

            int count_aim = 0; // счётчик занимаемых шкафом помеченных полей
            for (int i = i_min; i <= i_max; i++)
                for (int j = j_min; j <= j_max; j++)
                    if (Cells[i, j] == FieldType.aim) count_aim++;

            if (count_aim == NAim) return true;
            return false;
        }

        // является ли расположение gobject целевым для шкафа?
        public static bool FinalPosition(MegaSkafff gobject)
        {
            // ориентация "слева направо": i фиксирован, j - 2 значения
            if (gobject.orient == ObjOrient.leftToRight)
                return FinalPosition(gobject.i_left_top, gobject.i_left_top,
                    gobject.j_left_top, gobject.j_left_top + 1);

            // ориентация "вперёд-назад": j фиксирован, i - 2 значения
            if (gobject.orient == ObjOrient.forwardToBehind)
                return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
                    gobject.j_left_top, gobject.j_left_top);

            // лежачая ориентация: i - 2 значения, j - 2 значения
            return FinalPosition(gobject.i_left_top, gobject.i_left_top + 1,
                gobject.j_left_top, gobject.j_left_top + 1);
        }
    }

    class State // класс СОСТОЯНИЕ
    {
        private MegaSkafff ObjPos; // текущая позиция шкафа

        // конструктор (используется для начального состояния)
        public State(MegaSkafff ObjPos)
        {
            this.ObjPos = ObjPos.GetCopy();
        }

        // являются ли два состояния одинаковыми?
        public bool EqualWith(State Second)
        {
            return this.ObjPos.EqualWith(Second.ObjPos);
        }

        // является ли состояние конечным?
        public bool StateIsFinal()
        {
            return Position.FinalPosition(ObjPos);
        }

        public State GetCopy() // клонирование
        {
            State NewState = new State(this.ObjPos);
            return NewState;
        }

        // сгенерировать новое состояние путём движения в направлении direction
        public State GetNewState(int direction)
        {
            State NextState = new State(ObjPos);
            NextState.ObjPos.MakeMove(direction); // делаем ход
            if (Position.BadPosition(NextState.ObjPos) == true) return null; // если это некорректный ход

            return NextState;
        }

        // доступ к полю ObjPos для прикладного программиста
        public MegaSkafff GetObjPos() { return this.ObjPos.GetCopy(); }
    }

    class PointedState // СОСТОЯНИЕ + УКАЗАТЕЛЬ (понадобится для работы со списками состояний)
    {
        public State S;
        public int pointer;
        public PointedState(State St, int pointer)
        {
            this.pointer = pointer;
            this.S = St.GetCopy();
        }
    }

    class StateList // СПИСОК СОСТОЯНИЙ
    {
        public List<State> S; // состояния
        public List<int> Prev; // указатели

        public StateList()
        {
            this.S = new List<State>();
            this.Prev = new List<int>();
        }

        // поиск заданного состояния в списке
        public bool FindState(State ForSearch)
        {
            for (int i = 0; i < this.S.Count; i++)
                if (S[i].EqualWith(ForSearch) == true) return true;
            return false;
        }

        // добавление в хвост списка
        public void AddToList(State St, int prev)
        {
            S.Add(St.GetCopy());
            this.Prev.Add(prev);
        }

        // чтение одного состояния с извлечением
        public PointedState Extract(bool BFS)
        {
            if (IsEmpty()) return null;

            // BFS = взять с противостоящей добавлению стороны,
            // DFS = с той же
            int index = (BFS) ? 0 : (S.Count - 1);
            PointedState ps = new PointedState(this.S[index], this.Prev[index]);
            S.RemoveAt(index);
            Prev.RemoveAt(index);
            return ps;
        }

        // добавление начального состояния в список
        public void InitList(State Initial)
        {
            this.S.Add(Initial.GetCopy());
            this.Prev.Add(-1);
        }

        // получение пройденного пути из списка закрытых вершин
        public static StateList GetStateSpisok(StateList Closed, PointedState PS)
        {
            StateList Solution = new StateList();

            // добавляем в список финальное состояние
            Solution.AddToList(PS.S, PS.pointer);
            int pv = PS.pointer;

            /* добавляем прочие состояния, используя указатели (в итоге
            первый элемент списка - финальное состояние, последний - начальное) */
            while (pv != -1)
            {
                Solution.AddToList(Closed.S[pv], Closed.Prev[pv]);
                pv = Closed.Prev[pv];
            }
            return Solution;
        }

        // является ли список пустым?
        public bool IsEmpty() { return (this.S.Count == 0); }
    }
}