using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public abstract class BaseTemplateMovement
    {
        private IMoveableObject? _moveableObject;
        private TemplateMovementStatus _state = TemplateMovementStatus.NotInit;

        /// <summary>
        /// Ширина поля
        /// </summary>
        protected int FieldWidth { get; private set; }

        /// <summary>
        /// Высота поля
        /// </summary>
        protected int FieldHeight { get; private set; }

        /// <summary>
        /// Достигнут ли финиш
        /// </summary>
        public bool IsFinishReached => _state == TemplateMovementStatus.Finish;

        /// <summary>
        /// Установка данных
        /// </summary>
        public void SetData(IMoveableObject moveableObject, int width, int height)
        {
            if (moveableObject is null)
            {
                _state = TemplateMovementStatus.NotInit;
                return;
            }

            _state = TemplateMovementStatus.InProgress;
            _moveableObject = moveableObject;
            FieldWidth = width;
            FieldHeight = height;
        }

        /// <summary>
        /// Шаг перемещения
        /// </summary>
        public void MakeStep()
        {
            if (_state != TemplateMovementStatus.InProgress)
            {
                return;
            }

            if (IsTargetDestination())
            {
                _state = TemplateMovementStatus.Finish;
                return;
            }

            MoveToTarget();
        }

        /// <summary>
        /// Перемещение влево
        /// </summary>
        protected void MoveLeft() => MoveTo(MovementDirection.Left);

        /// <summary>
        /// Перемещение вправо
        /// </summary>
        protected void MoveRight() => MoveTo(MovementDirection.Right);

        /// <summary>
        /// Перемещение вверх
        /// </summary>
        protected void MoveUp() => MoveTo(MovementDirection.Up);

        /// <summary>
        /// Перемещение вниз
        /// </summary>
        protected void MoveDown() => MoveTo(MovementDirection.Down);

        /// <summary>
        /// Получение координат объекта
        /// </summary>
        protected ObjectCoordinates? GetObjectCoordinates() => _moveableObject?.ObjectCoordinates;

        /// <summary>
        /// Получение шага объекта
        /// </summary>
        protected int? GetStep() => _moveableObject?.ObjectStep;

        /// <summary>
        /// Перемещение к цели (абстрактный метод)
        /// </summary>
        protected abstract void MoveToTarget();

        /// <summary>
        /// Проверка достижения цели (абстрактный метод)
        /// </summary>
        protected abstract bool IsTargetDestination();

        /// <summary>
        /// Попытка перемещения в требуемом направлении
        /// </summary>
        private void MoveTo(MovementDirection movementDirection)
        {
            if (_state != TemplateMovementStatus.InProgress || _moveableObject is null)
            {
                return;
            }
            _moveableObject.MoveObject(movementDirection);
        }
    }
}
