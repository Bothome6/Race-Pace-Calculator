using NEA_Rowing_Calculation_Website.Model;

namespace NEA_Rowing_Calculation_Website
{
    public class WorkoutSession
    {
        public int WorkoutSessionID { get; set; }
        public int WorkoutID { get; set; }
        public Workout Workout { get; set; }
        public int SessionNumber { get; set; }
        public string TaskDescription { get; set; } = "";
        public DateTime PlannedDate { get; set; }
        public bool Done { get; set; }
        public DateTime? DoneDate { get; set; }

    }
}