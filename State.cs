using System;
using System.Linq;
using System.Text;

namespace AI_lab1
{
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
}