namespace Wyrmforge.Core
{
    public class PersonalRecordTracker
    {
        public Dictionary<LiftType, decimal> Estimated1RMPrLiftType = new Dictionary<LiftType, decimal>();

        public bool IsNewPr(LiftEntry entry)
        {
            decimal estimated1RM = StrengthCalculator.EstimateOneRepMax(entry.Weight, entry.Reps);

            if (!Estimated1RMPrLiftType.TryGetValue(entry.LiftType, out var currentPr)
                || estimated1RM > currentPr)
            {
                return true;
            }
            return false;
        }

        public void Register(LiftEntry entry)
        {
            if (IsNewPr(entry))
            {
                decimal estimated1RM = StrengthCalculator.EstimateOneRepMax(entry.Weight, entry.Reps);
                Estimated1RMPrLiftType.Add(entry.LiftType, estimated1RM);
                Console.WriteLine("New Pr!"); 
            }
            else
            {
                Console.WriteLine("No PR");
            }
        }

        public decimal GetTotal()
        {
            return Estimated1RMPrLiftType.Sum(e => e.Value);
        }
    }
}
