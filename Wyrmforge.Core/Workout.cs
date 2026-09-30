namespace Wyrmforge.Core
{
    public class Workout
    {
        public DateOnly Date { get; set; }
        public List<LiftEntry> EntriesList { get; set; } = new(); 

        public void AddEntry(LiftEntry entry) {

            EntriesList.Add(entry); 
        }
        
    }
}
