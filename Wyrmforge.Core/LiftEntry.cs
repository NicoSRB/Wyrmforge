namespace Wyrmforge.Core
{
    public record LiftEntry
    {
       public LiftType LiftType {  get; set; }
       public decimal Weight { get; set; }
       public int Reps { get; set; }
       public decimal? RPE { get; set; }
       public DateOnly Date { get; set; }
       public decimal Volume { get; set; }


        public LiftEntry(LiftType liftType, decimal weight, int reps, decimal? rpe, DateOnly date)
        {
            LiftType = liftType;
            Weight = weight;
            Reps = reps;
            RPE = rpe;
            Date = date;
            Volume = weight * reps; 

        }

    }
} 
