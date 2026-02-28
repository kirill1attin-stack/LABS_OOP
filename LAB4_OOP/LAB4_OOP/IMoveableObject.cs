using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public interface IMoveableObject
    {
        /// <summary>
        /// Координаты объекта
        /// </summary>
        ObjectCoordinates? ObjectCoordinates { get; }

        /// <summary>
        /// Шаг объекта
        /// </summary>
        int ObjectStep { get; }

        /// <summary>
        /// Установка позиции объекта
        /// </summary>
        void SetObjectPosition(int x, int y);

        /// <summary>
        /// Перемещение объекта в указанном направлении
        /// </summary>
        void MoveObject(MovementDirection direction);

        /// <summary>
        /// Прорисовка объекта
        /// </summary>
        void DrawObject(Graphics graphics);
    }
}
