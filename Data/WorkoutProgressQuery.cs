using NEA_Rowing_Calculation_Website.Model;
using Microsoft.EntityFrameworkCore;

namespace NEA_Rowing_Calculation_Website.Data
{
    internal static class WorkoutProgressQuery
    {
        ///////////////////////
        /// Cross-table SQL ///
        ///////////////////////
        public static Task<WorkoutProgress?> ForPlanAsync(
            ApplicationDbContext db, int workoutId, string userId)
        {
            return db.Database.SqlQuery<WorkoutProgress>($"""
                SELECT COUNT(WorkoutSessions.WorkoutSessionID) AS TotalSessions,
                       COUNT(CASE WHEN WorkoutSessions.Done = 1 THEN 1 END) AS CompletedSessions
                FROM Workouts
                LEFT JOIN WorkoutSessions ON WorkoutSessions.WorkoutID = Workouts.WorkoutID
                WHERE Workouts.WorkoutID = {workoutId}
                  AND Workouts.UserID = {userId}
                  AND Workouts.Abandoned = 0
                """).SingleOrDefaultAsync();
        }
    }
}