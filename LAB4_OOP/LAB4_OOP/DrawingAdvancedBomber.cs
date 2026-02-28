using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class DrawingAdvancedBomber : DrawingBomber
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public DrawingAdvancedBomber(
            int speed,
            double weight,
            Color bodyColor,
            Color additionalColor,
            bool hasBombs,
            bool hasAdditionalFuelTanks)
            : base(140, 70) // Вызываем конструктор базового класса с увеличенными размерами
        {
            // Создаем продвинутую сущность и сохраняем в поле базового класса
            _entityBomber = new EntityAdvancedBomber(
                speed, weight, bodyColor, additionalColor,
                hasBombs, hasAdditionalFuelTanks);
        }

        /// <summary>
        /// Переопределенный метод прорисовки
        /// </summary>
        public override void DrawTransport(Graphics g)
        {
            // Проверяем, что объект существует и это продвинутая версия
            if (_entityBomber is null || !(_entityBomber is EntityAdvancedBomber advancedBomber) ||
                !_startPosX.HasValue || !_startPosY.HasValue)
            {
                return;
            }

            int x = _startPosX.Value;
            int y = _startPosY.Value;

            using Pen pen = new(Color.Black);
            using Brush additionalBrush = new SolidBrush(advancedBomber.AdditionalColor);

            // 1. Рисуем дополнительные топливные баки (если есть)
            if (advancedBomber.HasAdditionalFuelTanks)
            {
                // Баки под крыльями
                g.FillRectangle(additionalBrush, x - 15, y + 25, 10, 20);
                g.FillRectangle(additionalBrush, x + 105, y + 25, 10, 20);
                g.DrawRectangle(pen, x - 15, y + 25, 10, 20);
                g.DrawRectangle(pen, x + 105, y + 25, 10, 20);
            }

            // 2. Сохраняем исходные координаты
            int originalX = _startPosX.Value;
            int originalY = _startPosY.Value;

            // 3. Смещаем координаты для базовой части
            // (чтобы базовая часть корректно наложилась)
            _startPosX += 5;
            _startPosY += 5;

            // 4. Рисуем базовую часть
            base.DrawTransport(g);

            // 5. Возвращаем координаты
            _startPosX = originalX;
            _startPosY = originalY;

            // 6. Рисуем бомбы (если есть) - поверх базовой части
            if (advancedBomber.HasBombs)
            {
                using Brush bombBrush = new SolidBrush(advancedBomber.AdditionalColor);

                // Бомбы под фюзеляжем
                for (int i = 0; i < 3; i++)
                {
                    int bombX = x + 20 + i * 25;
                    g.FillEllipse(bombBrush, bombX, y + 45, 10, 15);
                    g.DrawEllipse(pen, bombX, y + 45, 10, 15);
                }
            }

            // 7. Дополнительные элементы декора (используем дополнительный цвет)
            using Pen additionalPen = new(advancedBomber.AdditionalColor, 2);

            // Контур крыльев дополнительным цветом
            g.DrawLine(additionalPen, x - 5, y + 25, x - 15, y + 30);
            g.DrawLine(additionalPen, x + 105, y + 25, x + 115, y + 30);
        }
    }
}
