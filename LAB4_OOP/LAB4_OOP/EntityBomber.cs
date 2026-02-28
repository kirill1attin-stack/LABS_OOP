using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    
    public enum EngineCount
    {
        Two = 2,
        Four = 4,
        Six = 6
    }
    public class EntityBomber
    {
        /// <summary>
        /// Скорость
        /// </summary>
        public int Speed { get; init; }

        /// <summary>
        /// Вес
        /// </summary>
        public double Weight { get; init; }

        /// <summary>
        /// Основной цвет
        /// </summary>
        public Color BodyColor { get; init; }

        /// <summary>
        /// Шаг перемещения
        /// </summary>
        public double Step => Speed * 100 / Weight;

        /// <summary>
        /// Конструктор
        /// </summary>
        public EntityBomber(int speed, double weight, Color bodyColor)
        {
            Speed = speed;
            Weight = weight;
            BodyColor = bodyColor;
        }
    }
}
