using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class MoveToCenter : BaseTemplateMovement
    {
        protected override bool IsTargetDestination()
        {
            ObjectCoordinates? objParams = GetObjectCoordinates();
            if (objParams is null || !GetStep().HasValue)
            {
                return false;
            }

            int step = GetStep().Value;
            return Math.Abs(objParams.ObjectMiddleHorizontal - FieldWidth / 2) <= step &&
                   Math.Abs(objParams.ObjectMiddleVertical - FieldHeight / 2) <= step;
        }

        protected override void MoveToTarget()
        {
            ObjectCoordinates? objParams = GetObjectCoordinates();
            if (objParams is null || !GetStep().HasValue)
            {
                return;
            }

            int step = GetStep().Value;
            int diffX = objParams.ObjectMiddleHorizontal - FieldWidth / 2;
            int diffY = objParams.ObjectMiddleVertical - FieldHeight / 2;

            // Двигаемся по горизонтали
            if (Math.Abs(diffX) > step)
            {
                if (diffX > 0)
                    MoveLeft();
                else
                    MoveRight();
            }

            // Двигаемся по вертикали
            if (Math.Abs(diffY) > step)
            {
                if (diffY > 0)
                    MoveUp();
                else
                    MoveDown();
            }
        }
    }
}
