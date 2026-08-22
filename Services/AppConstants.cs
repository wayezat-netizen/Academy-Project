namespace ZamZamAcademy.Services;

public static class AppConstants
{
    public const string Quran = "Quran";
    public const string Academic = "Academic";
    public const string Unassigned = "Unassigned";

    public static class EnrollmentStatus
    {
        public const string PendingReview = "Pending Review";
        public const string Active = "Active";
        public const string OnHold = "On Hold";
        public const string Completed = "Completed";
        public const string Dropped = "Dropped";
    }

    public static class TrialStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Scheduled = "Scheduled";
        public const string TrialCompleted = "Trial Completed";
        public const string FollowUpSent = "Follow Up Sent";
        public const string Enrolled = "Enrolled";
        public const string Closed = "Closed";
        public const string NotInterested = "Not Interested";
    }
}
