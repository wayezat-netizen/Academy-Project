namespace ZamZamAcademy.Services;

public static class UiCss
{
    public static string EnrollmentStatus(string? status) => status switch
    {
        AppConstants.EnrollmentStatus.Active => "active",
        AppConstants.EnrollmentStatus.PendingReview => "pending",
        AppConstants.EnrollmentStatus.OnHold => "hold",
        AppConstants.EnrollmentStatus.Completed => "completed",
        AppConstants.EnrollmentStatus.Dropped => "closed",
        _ => "neutral"
    };

    public static string TrialStatus(string? status) => status switch
    {
        AppConstants.TrialStatus.Approved => "approved",
        AppConstants.TrialStatus.Enrolled => "enrolled",
        AppConstants.TrialStatus.Pending => "pending",
        AppConstants.TrialStatus.Scheduled or
        AppConstants.TrialStatus.TrialCompleted or
        AppConstants.TrialStatus.FollowUpSent => "hold",
        AppConstants.TrialStatus.Closed or
        AppConstants.TrialStatus.NotInterested => "closed",
        _ => "neutral"
    };

    public static string EnrollmentRow(string? status) => status switch
    {
        AppConstants.EnrollmentStatus.Active or
        AppConstants.EnrollmentStatus.Completed => "row-active",
        AppConstants.EnrollmentStatus.PendingReview => "row-pending",
        AppConstants.EnrollmentStatus.OnHold => "row-hold",
        AppConstants.EnrollmentStatus.Dropped => "row-closed",
        _ => "row-neutral"
    };

    public static string TrialRow(string? status) => status switch
    {
        AppConstants.TrialStatus.Approved => "row-approved",
        AppConstants.TrialStatus.Enrolled => "row-active",
        AppConstants.TrialStatus.Pending => "row-pending",
        AppConstants.TrialStatus.Scheduled or
        AppConstants.TrialStatus.TrialCompleted or
        AppConstants.TrialStatus.FollowUpSent => "row-hold",
        AppConstants.TrialStatus.Closed or
        AppConstants.TrialStatus.NotInterested => "row-closed",
        _ => "row-neutral"
    };

    public static string StatusBg(string? status) => status switch
    {
        AppConstants.EnrollmentStatus.Active or
        AppConstants.TrialStatus.Enrolled => "rgba(20,184,166,.12)",
        AppConstants.TrialStatus.Pending or
        AppConstants.EnrollmentStatus.PendingReview => "rgba(37,99,235,.1)",
        AppConstants.TrialStatus.Approved => "rgba(34,197,94,.12)",
        AppConstants.TrialStatus.Scheduled or
        AppConstants.TrialStatus.TrialCompleted or
        AppConstants.TrialStatus.FollowUpSent or
        AppConstants.EnrollmentStatus.OnHold => "rgba(245,158,11,.14)",
        AppConstants.TrialStatus.Closed or
        AppConstants.TrialStatus.NotInterested or
        AppConstants.EnrollmentStatus.Dropped => "rgba(239,68,68,.1)",
        _ => "rgba(91,127,155,.12)"
    };

    public static string StatusColor(string? status) => status switch
    {
        AppConstants.EnrollmentStatus.Active or
        AppConstants.TrialStatus.Approved or
        AppConstants.TrialStatus.Enrolled => "var(--ea-cyan)",
        AppConstants.TrialStatus.Pending or
        AppConstants.EnrollmentStatus.PendingReview or
        AppConstants.EnrollmentStatus.OnHold => "var(--ea-electric)",
        AppConstants.TrialStatus.Scheduled or
        AppConstants.TrialStatus.TrialCompleted or
        AppConstants.TrialStatus.FollowUpSent => "#B8860B",
        AppConstants.TrialStatus.Closed or
        AppConstants.TrialStatus.NotInterested or
        AppConstants.EnrollmentStatus.Dropped => "#dc2626",
        _ => "var(--ea-steel)"
    };

    public static string TutorBg(string preference) => preference switch
    {
        "Male" => "var(--ea-bg-subtle)",
        "Female" => "rgba(0,184,204,.1)",
        _ => "var(--ea-bg-surface)"
    };

    public static string TutorColor(string preference) => preference switch
    {
        "Male" => "var(--ea-electric)",
        "Female" => "var(--ea-cyan)",
        _ => "var(--ea-steel)"
    };

    public static string TutorStatus(string? status) => status switch
    {
        "Available" => "success",
        "Busy" or "On Leave" => "warning",
        "Inactive" => "danger",
        _ => "neutral"
    };
}
