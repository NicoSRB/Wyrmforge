
namespace Wyrmforge.Core
{
    static class StrengthCalculator
    {
        public static decimal EstimateOneRepMax(decimal weight, int reps)
        {
            decimal estimate; 

            if (reps  == 1)
            {
                estimate = weight; 
            } else
            {
                estimate = weight * (1 + reps / 30);
            }

            return estimate;
        }
    }
}
