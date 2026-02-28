using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class CanvasForBomber
    {
        private DrawingBomber? _drawingBomber;
        private int? _canvasWidth;
        private int? _canvasHeight;

        /// <summary>
        /// Прорисовываемый объект (свойство для доступа)
        /// </summary>
        public DrawingBomber? DrawingBomber => _drawingBomber;

        /// <summary>
        /// Установка размеров поля
        /// </summary>
        public void SetPictureSize(int width, int height)
        {
            _canvasWidth = width;
            _canvasHeight = height;
        }

        /// <summary>
        /// Вставка объекта в поле
        /// </summary>
        public bool InsertBomber(DrawingBomber bomber)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return false;

            if (bomber.DrawingWidth > _canvasWidth.Value ||
                bomber.DrawingHeight > _canvasHeight.Value)
                return false;

            _drawingBomber = bomber;
            return true;
        }

        /// <summary>
        /// Установка позиции объекта с проверкой границ
        /// </summary>
        public void SetBomberPosition(int x, int y)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue || _drawingBomber is null)
                return;

            // Корректировка координат, чтобы объект не выходил за границы
            x = Math.Max(0, Math.Min(x, _canvasWidth.Value - _drawingBomber.DrawingWidth));
            y = Math.Max(0, Math.Min(y, _canvasHeight.Value - _drawingBomber.DrawingHeight));

            _drawingBomber.SetPosition(x, y);
        }

        /// <summary>
        /// Перемещение объекта в указанном направлении
        /// </summary>
        public bool MoveBomber(MovementDirection direction)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue ||
                _drawingBomber is null || !_drawingBomber.PosX.HasValue ||
                !_drawingBomber.PosY.HasValue || !_drawingBomber.Step.HasValue)
                return false;

            int newX = _drawingBomber.PosX.Value;
            int newY = _drawingBomber.PosY.Value;
            int step = (int)_drawingBomber.Step.Value;

            switch (direction)
            {
                case MovementDirection.Left:
                    newX -= step;
                    break;
                case MovementDirection.Right:
                    newX += step;
                    break;
                case MovementDirection.Up:
                    newY -= step;
                    break;
                case MovementDirection.Down:
                    newY += step;
                    break;
                default:
                    return false;
            }

            // Проверка границ
            if (newX < 0 || newX + _drawingBomber.DrawingWidth > _canvasWidth.Value ||
                newY < 0 || newY + _drawingBomber.DrawingHeight > _canvasHeight.Value)
                return false;

            // Выполняем перемещение
            switch (direction)
            {
                case MovementDirection.Left:
                    _drawingBomber.MoveLeft();
                    break;
                case MovementDirection.Right:
                    _drawingBomber.MoveRight();
                    break;
                case MovementDirection.Up:
                    _drawingBomber.MoveUp();
                    break;
                case MovementDirection.Down:
                    _drawingBomber.MoveDown();
                    break;
            }

            return true;
        }

        /// <summary>
        /// Прорисовка полотна
        /// </summary>
        public Bitmap? DrawCanvas()
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return null;

            Bitmap bmp = new(_canvasWidth.Value, _canvasHeight.Value);
            using Graphics g = Graphics.FromImage(bmp);
            _drawingBomber?.DrawTransport(g);
            return bmp;
        }
    }
}
