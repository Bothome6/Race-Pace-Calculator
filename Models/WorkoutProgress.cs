using System.ComponentModel.DataAnnotations.Schema;

namespace NEA_Rowing_Calculation_Website.Model
{
    public sealed class WorkoutProgress
    {
        ///////////////////////
        //// Encapsulation ////
        ///////////////////////
        public int TotalSessions { get; private set; }
        public int CompletedSessions { get; private set; }

        [NotMapped]
        public int RemainingSessions => TotalSessions - CompletedSessions;

        [NotMapped]
        public bool IsComplete => TotalSessions == CompletedSessions;

        public WorkoutProgress( int totalSessions, int completedSessions)
        {
            if (totalSessions < 0 || totalSessions < completedSessions)
            {
                throw new ArgumentOutOfRangeException(nameof(totalSessions));
            }

            TotalSessions = totalSessions;
            CompletedSessions = completedSessions;
        }
    }
}