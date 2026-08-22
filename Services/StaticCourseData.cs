namespace ZamZamAcademy.Services;

public static class StaticCourseData
{
    public record FormCourse(string Name, string Desc, string Ages);
    public record CategoryInfo(string Icon, string Title, string Desc, string Ages);
    public record CoursePageCourse(string Name, string Desc, string Ages, string Price);

    public static readonly IReadOnlyDictionary<string, CategoryInfo> CourseCategories =
        new Dictionary<string, CategoryInfo>
        {
            ["Quran"] = new("bi-book-half", "Quran & Arabic",
                "Structured Quran, Tajweed, and Arabic learning for all levels — from beginner Nazra to full Hifz.", "All Ages"),
            ["OLevel"] = new("bi-mortarboard-fill", "O Level & A Level",
                "Cambridge & Edexcel tutoring for IGCSE, O Level and A Level — with separate O and A level pricing.", "Ages 14-19"),
            ["Grade"] = new("bi-journal-bookmark-fill", "Grade 1-8",
                "Strong foundations in core subjects for primary and middle school students.", "Ages 5-14"),
        };

    public static IReadOnlyList<FormCourse> EnrollmentCourses(string courseType) => courseType switch
    {
        "Quran" =>
        [
            new("Quran Reading (Nazra)", "Correct pronunciation and fluent recitation.", "All Ages"),
            new("Quran Memorisation (Hifz)", "Structured Hifz with regular revision tracking.", "All Ages"),
            new("Tajweed Rules", "Master the rules of proper Quranic recitation.", "All Ages"),
            new("Islamic Studies", "Pillars of Islam, Seerah, and Islamic values.", "All Ages"),
            new("Arabic Language", "Conversational and classical Arabic.", "All Ages"),
            new("Duas & Sunnah", "Essential daily duas and Islamic manners.", "All Ages"),
        ],
        "Academic" =>
        [
            new("Mathematics (O/A Level)", "O & A Level exam preparation.", "Ages 14-19"),
            new("Physics (O/A Level)", "O & A Level structured tutoring.", "Ages 14-19"),
            new("Chemistry (O/A Level)", "O & A Level exam focused.", "Ages 14-19"),
            new("Biology (O Level)", "O Level complete syllabus.", "Ages 14-19"),
            new("English Language & Literature", "Cambridge and Edexcel.", "Ages 14-19"),
            new("Computer Science", "Theory and practical.", "Ages 14-19"),
            new("Business Studies (O/A Level)", "O & A Level.", "Ages 14-19"),
            new("Mathematics (Grade 1-8)", "Strong numeracy foundations.", "Ages 5-14"),
            new("Science (Grade 1-8)", "Curiosity-led science learning.", "Ages 5-14"),
            new("English (Grade 1-8)", "Reading, writing, and comprehension.", "Ages 5-14"),
            new("Computer Basics", "Digital literacy for young learners.", "Ages 5-14"),
        ],
        _ => []
    };

    public static IReadOnlyList<FormCourse> TrialCourses(string courseType) => courseType switch
    {
        "Quran" =>
        [
            new("Quran Reading (Nazra)", "Fluent recitation with correct pronunciation.", "All Ages"),
            new("Quran Memorisation (Hifz)", "Structured memorisation with revision.", "All Ages"),
            new("Tajweed Rules", "Proper rules of Quranic recitation.", "All Ages"),
            new("Islamic Studies", "Seerah, Fiqh, and Islamic values.", "All Ages"),
            new("Arabic Language", "Conversational and classical Arabic.", "All Ages"),
            new("Duas & Sunnah", "Daily duas and Islamic manners.", "All Ages"),
        ],
        "Academic" =>
        [
            new("Mathematics (O/A Level)", "Exam preparation.", "Ages 14-19"),
            new("Physics (O/A Level)", "Structured tutoring.", "Ages 14-19"),
            new("Chemistry (O/A Level)", "Exam focused.", "Ages 14-19"),
            new("Biology (O Level)", "Complete syllabus.", "Ages 14-19"),
            new("English Language", "Cambridge & Edexcel.", "Ages 14-19"),
            new("Computer Science", "Theory and practical.", "Ages 14-19"),
            new("Business Studies", "O & A Level.", "Ages 14-19"),
            new("Maths (Grade 1-8)", "Numeracy foundations.", "Ages 5-14"),
            new("Science (Grade 1-8)", "Curiosity-led learning.", "Ages 5-14"),
            new("English (Grade 1-8)", "Reading & writing.", "Ages 5-14"),
            new("Computer Basics", "Digital literacy.", "Ages 5-14"),
        ],
        _ => []
    };

    public static IReadOnlyList<CoursePageCourse> CoursePageCourses(string category) => category switch
    {
        "Quran" =>
        [
            new("Quran Reading (Nazra)", "Correct pronunciation and fluent recitation with proper Tajweed.", "All Ages", "£60 / month"),
            new("Quran Memorisation (Hifz)", "Structured Hifz with regular revision tracking and certification.", "All Ages", "£60 / month"),
            new("Tajweed Rules", "Master the rules of proper Quranic recitation in depth.", "All Ages", "£60 / month"),
            new("Islamic Studies", "Pillars of Islam, Seerah, and Islamic values for all ages.", "All Ages", "£60 / month"),
            new("Arabic Language", "Conversational and classical Arabic for learners.", "All Ages", "£60 / month"),
            new("Duas & Sunnah", "Essential daily duas and Islamic manners education.", "All Ages", "£60 / month"),
        ],
        // O/A level prices carry two segments (split on '|' in the UI) so the
        // course card shows O Level and A Level pricing as separate chips.
        "OLevel" =>
        [
            new("Mathematics", "O & A Level exam preparation with past papers.", "Ages 14-19", "O Level · £12/hr|A Level · £15/hr"),
            new("Physics", "O & A Level structured tutoring with practicals.", "Ages 14-19", "O Level · £12/hr|A Level · £15/hr"),
            new("Chemistry", "O & A Level exam focused with lab demonstrations.", "Ages 14-19", "O Level · £12/hr|A Level · £15/hr"),
            new("Biology", "O Level complete syllabus with interactive learning.", "Ages 14-16", "O Level · £12/hr"),
            new("English Language & Literature", "Cambridge and Edexcel focused instruction.", "Ages 14-19", "O Level · £12/hr|A Level · £15/hr"),
            new("Computer Science", "Theory and practical programming skills.", "Ages 14-19", "O Level · £12/hr|A Level · £15/hr"),
            new("Business Studies", "O & A Level business and economics.", "Ages 14-19", "O Level · £12/hr|A Level · £15/hr"),
        ],
        "Grade" =>
        [
            new("Mathematics", "Strong numeracy foundations and problem-solving.", "Ages 5-14", "£10 / hour"),
            new("Science", "Curiosity-led science learning with experiments.", "Ages 5-14", "£10 / hour"),
            new("English Language", "Reading, writing, and comprehension mastery.", "Ages 5-14", "£10 / hour"),
            new("Computer Basics", "Digital literacy and coding for young learners.", "Ages 5-14", "£10 / hour"),
        ],
        _ => []
    };
}
