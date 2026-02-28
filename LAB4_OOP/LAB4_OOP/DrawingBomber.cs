using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class DrawingBomber
    {
        /// <summary>
        /// Класс-сущность (доступно наследникам)
        /// </summary>
        protected EntityBomber? _entityBomber;

        /// <summary>
        /// Левая координата прорисовки (доступно наследникам)
        /// </summary>
        protected int? _startPosX;

        /// <summary>
        /// Верхняя координата прорисовки (доступно наследникам)
        /// </summary>
        protected int? _startPosY;

        /// <summary>
        /// Ширина прорисовки (доступно наследникам)
        /// </summary>
        protected int _drawingWidth = 120;

        /// <summary>
        /// Высота прорисовки (доступно наследникам)
        /// </summary>
        protected int _drawingHeight = 60;

        /// <summary>
        /// Левая координата
        /// </summary>
        public int? PosX => _startPosX;

        /// <summary>
        /// Верхняя координата
        /// </summary>
        public int? PosY => _startPosY;

        /// <summary>
        /// Шаг перемещения
        /// </summary>
        public double? Step => _entityBomber?.Step;

        /// <summary>
        /// Ширина прорисовки
        /// </summary>
        public int DrawingWidth => _drawingWidth;

        /// <summary>
        /// Высота прорисовки
        /// </summary>
        public int DrawingHeight => _drawingHeight;

        /// <summary>
        /// Приватный конструктор для инициализации полей
        /// </summary>
        private DrawingBomber()
        {
            _startPosX = null;
            _startPosY = null;
        }

        /// <summary>
        /// Конструктор для простого объекта
        /// </summary>
        public DrawingBomber(int speed, double weight, Color bodyColor) : this()
        {
            _entityBomber = new EntityBomber(speed, weight, bodyColor);
        }

        /// <summary>
        /// Конструктор для наследников (с возможностью задать размеры)
        /// </summary>
        protected DrawingBomber(int width, int height) : this()
        {
            _drawingWidth = width;
            _drawingHeight = height;
        }

        /// <summary>
        /// Установка позиции
        /// </summary>
        public void SetPosition(int x, int y)
        {
            _startPosX = x;
            _startPosY = y;
        }

        /// <summary>
        /// Сдвиг влево
        /// </summary>
        public void MoveLeft()
        {
            if (_entityBomber is null || !_startPosX.HasValue) return;
            _startPosX -= (int)_entityBomber.Step;
        }

        /// <summary>
        /// Сдвиг вправо
        /// </summary>
        public void MoveRight()
        {
            if (_entityBomber is null || !_startPosX.HasValue) return;
            _startPosX += (int)_entityBomber.Step;
        }

        /// <summary>
        /// Сдвиг вверх
        /// </summary>
        public void MoveUp()
        {
            if (_entityBomber is null || !_startPosY.HasValue) return;
            _startPosY -= (int)_entityBomber.Step;
        }

        /// <summary>
        /// Сдвиг вниз
        /// </summary>
        public void MoveDown()
        {
            if (_entityBomber is null || !_startPosY.HasValue) return;
            _startPosY += (int)_entityBomber.Step;
        }

        /// <summary>
        /// Прорисовка объекта (виртуальный метод)
        /// </summary>
        public virtual void DrawTransport(Graphics g)
        {
            if (_entityBomber is null || !_startPosX.HasValue || !_startPosY.HasValue)
                return;

            int x = _startPosX.Value;
            int y = _startPosY.Value;
            Color color = _entityBomber.BodyColor;

            using Pen pen = new(Color.Black);
            using Brush bodyBrush = new SolidBrush(color);

            // Фюзеляж
            g.FillRectangle(bodyBrush, x, y + 15, 100, 30);
            g.DrawRectangle(pen, x, y + 15, 100, 30);

            // Крылья
            g.FillRectangle(bodyBrush, x - 10, y + 20, 20, 20);
            g.FillRectangle(bodyBrush, x + 90, y + 20, 20, 20);
            g.DrawRectangle(pen, x - 10, y + 20, 20, 20);
            g.DrawRectangle(pen, x + 90, y + 20, 20, 20);

            // Хвост
            Point[] tail = new Point[]
            {
            new(x + 40, y),
            new(x + 60, y),
            new(x + 50, y + 15)
            };
            g.FillPolygon(bodyBrush, tail);
            g.DrawPolygon(pen, tail);

            // Кабина
            using Brush windowBrush = new SolidBrush(Color.LightBlue);
            g.FillRectangle(windowBrush, x + 70, y + 10, 20, 10);
            g.DrawRectangle(pen, x + 70, y + 10, 20, 10);
        }
    }
}