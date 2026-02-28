using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class EntityAdvancedBomber : EntityBomber
    {
        /// <summary>
        /// Дополнительный цвет (для опциональных элементов)
        /// </summary>
        public Color AdditionalColor { get; init; }

        /// <summary>
        /// Признак наличия бомб (опция)
        /// </summary>
        public bool HasBombs { get; init; }

        /// <summary>
        /// Признак наличия дополнительных топливных баков (опция)
        /// </summary>
        public bool HasAdditionalFuelTanks { get; init; }

        /// <summary>
        /// Конструктор
        /// </summary>
        public EntityAdvancedBomber(
            int speed,
            double weight,
            Color bodyColor,
            Color additionalColor,
            bool hasBombs,
            bool hasAdditionalFuelTanks)
            : base(speed, weight, bodyColor)
        {
            AdditionalColor = additionalColor;
            HasBombs = hasBombs;
            HasAdditionalFuelTanks = hasAdditionalFuelTanks;
        }
    }
}
