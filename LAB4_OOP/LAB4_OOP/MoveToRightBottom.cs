using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    public class MoveToRightBottom : BaseTemplateMovement
    {
        protected override bool IsTargetDestination()
        {
            ObjectCoordinates? objParams = GetObjectCoordinates();
            if (objParams is null || !GetStep().HasValue)
            {
                return false;
            }

            int step = GetStep().Value;
            return Math.Abs(objParams.RightBorder - FieldWidth) <= step &&
                   Math.Abs(objParams.DownBorder - FieldHeight) <= step;
        }

        protected override void MoveToTarget()
        {
            ObjectCoordinates? objParams = GetObjectCoordinates();
            if (objParams is null || !GetStep().HasValue)
            {
                return;
            }

            int step = GetStep().Value;
            int diffX = objParams.RightBorder - FieldWidth;
            int diffY = objParams.DownBorder - FieldHeight;

            // Двигаемся вправо, если не достигли правого края
            if (Math.Abs(diffX) > step)
            {
                if (diffX < 0)
                    MoveRight();
            }

            // Двигаемся вниз, если не достигли нижнего края
            if (Math.Abs(diffY) > step)
            {
                if (diffY < 0)
                    MoveDown();
            }
        }
    }
}
