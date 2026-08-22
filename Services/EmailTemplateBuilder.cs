using ZamZamAcademy.Models;

namespace ZamZamAcademy.Services;

public static class EmailTemplateBuilder
{
    public static (string Subject, string Body) Trial(int template, TrialRequest trial, string tutor)
    {
        var name = trial.StudentName;
        var parent = AppHelpers.Display(trial.ParentName, name);
        var course = AppHelpers.Display(trial.CourseOfInterest, "your selected course");
        var time = AppHelpers.Display(trial.PreferredTime, "to be confirmed");
        var link = AppHelpers.Display(trial.MeetLink, "[Google Meet link here]");
        var submitted = AppHelpers.FormatLocal(trial.RequestedAt);
        var statusUpdated = trial.StatusUpdatedAt is null ? "Not updated yet" : AppHelpers.FormatLocal(trial.StatusUpdatedAt.Value);

        return template switch
        {
            1 => (
                "Your Free Trial Class is Confirmed - Zam Zam Academy",
                $"Dear {parent},\n\n{name}'s free trial class has been approved.\n\nTrial details:\nStudent: {name}\nCourse: {course}\nPreferred time: {time}\nAssigned tutor: {tutor}\nGoogle Meet: {link}\nRequest submitted: {submitted}\n\nPlease join on time and keep WhatsApp available in case the tutor needs to contact you.\n\nRegards,\nZam Zam Academy Team"),
            2 => (
                "Trial Class Reminder - Zam Zam Academy",
                $"Dear {parent},\n\nThis is a reminder for {name}'s Zam Zam Academy trial class.\n\nCourse: {course}\nPreferred time: {time}\nAssigned tutor: {tutor}\nGoogle Meet: {link}\nCurrent status: {trial.Status}\n\nPlease reply on WhatsApp if you need to adjust the time.\n\nRegards,\nZam Zam Academy Team"),
            3 => (
                "How Was Your Trial Class? - Zam Zam Academy",
                $"Dear {parent},\n\nWe hope {name} enjoyed the trial class for {course}.\n\nTutor: {tutor}\nTrial status updated: {statusUpdated}\n\nPlease reply with your feedback, preferred class days, and suitable timing so we can help you continue with enrollment.\n\nRegards,\nZam Zam Academy Team"),
            4 => (
                "Welcome to Zam Zam Academy - Enrollment Confirmed",
                $"Dear {parent},\n\nWelcome to Zam Zam Academy. {name}'s enrollment has been confirmed after the trial class.\n\nCourse: {course}\nAssigned tutor: {tutor}\nPreferred time: {time}\n\nOur team will share the final schedule and payment details on WhatsApp.\n\nRegards,\nZam Zam Academy Team"),
            _ => ("", "")
        };
    }

    public static (string Subject, string Body) Enrollment(int template, Enrollment enrollment, string tutor)
    {
        var preferredTime = AppHelpers.Display(enrollment.PreferredClassTime, "to be confirmed");
        var submitted = AppHelpers.FormatLocal(enrollment.EnrolledAt);
        var course = AppHelpers.Display(enrollment.SelectedCourse, enrollment.Subject);

        return template switch
        {
            1 => (
                $"Enrollment confirmed for {enrollment.StudentName} - Zam Zam Academy",
                $"Dear {enrollment.ParentName},\n\nThank you for enrolling {enrollment.StudentName} with Zam Zam Academy.\n\nEnrollment details:\nStudent: {enrollment.StudentName}\nCourse: {course}\nProgramme: {enrollment.CourseType}\nPreferred time: {preferredTime}\nTutor preference: {enrollment.TutorPreference}\nAssigned tutor: {tutor}\nSubmitted: {submitted}\n\nOur admin team will confirm the final class schedule and next steps on WhatsApp.\n\nRegards,\nZam Zam Academy Team"),
            2 => (
                $"Teacher assigned for {enrollment.StudentName} - Zam Zam Academy",
                $"Dear {enrollment.ParentName},\n\nWe have assigned {tutor} for {enrollment.StudentName}'s {course} classes.\n\nPreferred class time: {preferredTime}\nEnrollment submitted: {submitted}\n\nPlease reply if you would like any change in teacher preference or timing.\n\nRegards,\nZam Zam Academy Team"),
            3 => (
                "Schedule and payment follow-up - Zam Zam Academy",
                $"Dear {enrollment.ParentName},\n\nThis is a follow-up for {enrollment.StudentName}'s enrollment.\n\nCourse: {course}\nPreferred time: {preferredTime}\nAssigned tutor: {tutor}\n\nPlease confirm your available schedule on WhatsApp so we can finalize classes and payment details.\n\nRegards,\nZam Zam Academy Team"),
            _ => ("", "")
        };
    }
}
