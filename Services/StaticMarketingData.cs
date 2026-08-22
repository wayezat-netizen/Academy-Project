namespace ZamZamAcademy.Services;

public static class StaticMarketingData
{
    public record Testimonial(string Code, string Country, string Quote);
    public record FaqItem(string Q, string A);
    public record HiringStep(string Number, string Icon, string Title, string Text);
    public record TeacherProfile(string Name, string Speciality, string Country, int Experience, int Students, string Qualification, string Languages, string Bio, string Timezone);

    public static readonly IReadOnlyList<Testimonial> Testimonials =
    [
        new("UK", "United Kingdom", "My daughter reads Quran more confidently now. The teacher corrects gently and sends progress notes after class."),
        new("AE", "United Arab Emirates", "We changed timings twice and the admin team handled it smoothly. My son actually looks forward to class."),
        new("CA", "Canada", "The O Level maths support was practical and focused. Past paper practice made the biggest difference."),
        new("PK", "Pakistan", "The trial was organized, the Meet link arrived on time, and the tutor knew exactly how to assess my child."),
        new("US", "United States", "The timezone support helped a lot. Evening classes fit perfectly after school."),
        new("QA", "Qatar", "The Quran teacher was patient with pronunciation and kept the lesson calm. We could see improvement within the first month."),
        new("SA", "Saudi Arabia", "My child needed help with science before exams. The tutor broke topics into simple revision tasks and followed up after every class."),
        new("AU", "Australia", "The timing flexibility was the main reason we stayed. Classes fit after school without making the day stressful."),
        new("MY", "Malaysia", "The admin team helped us choose between Quran reading and Tajweed first. That guidance made the start much easier."),
        new("OM", "Oman", "We tried the free class first and it felt organized from the first message to the Meet link. Very smooth experience."),
    ];

    public static readonly IReadOnlyList<FaqItem> Faqs =
    [
        new("How is the free trial arranged?", "After you submit the form, our admin confirms the course, preferred timing, tutor preference, and Google Meet link on WhatsApp."),
        new("Are classes one-to-one or group based?", "Classes are usually one-to-one so the tutor can adjust speed, corrections, homework, and revision to the student."),
        new("What happens if the tutor is not a good fit?", "You can request a tutor change. We review the reason, availability, gender preference, and schedule before reassigning."),
        new("How does Quran pricing work?", "The standard Quran package is 16 sessions per month, 4 days a week, 30 minutes per class, for £60/month."),
        new("How are academic classes billed?", "Grade 1-8 is £10/hour, O Level or IGCSE is £12/hour, and A Level is £15/hour."),
        new("Can timings be morning, evening, or night?", "Yes. You can choose a timezone and a preferred session window. The admin team then confirms an exact slot with the tutor."),
    ];

    public static readonly IReadOnlyList<HiringStep> HiringSteps =
    [
        new("01", "bi-file-earmark-check-fill", "Application Review", "We review the tutor's subject area, teaching background, language comfort, and availability before shortlisting."),
        new("02", "bi-award-fill", "Qualification Check", "Tutors must show strong knowledge in Quran, Tajweed, school subjects, or exam-board content before they teach students."),
        new("03", "bi-camera-video-fill", "Demo Lesson", "Shortlisted tutors complete a demo class so the admin can judge clarity, pacing, patience, and online teaching style."),
        new("04", "bi-shield-check", "Trial Period", "New tutors start carefully, with parent feedback and admin review before receiving more regular assignments."),
        new("05", "bi-clipboard2-check-fill", "Ongoing Monitoring", "Attendance, communication, feedback, and progress are monitored so quality does not drop after hiring.")
    ];

    public static readonly IReadOnlyList<TeacherProfile> Teachers =
    [
        new("Hamza Rashed", "Quran & Tajweed", "Egypt", 6, 180, "Ijazah in Hafs Recitation", "Arabic, English", "Focuses on Tajweed correction and structured Hifz plans for children and adults.", "GMT+2"),
        new("Sarah Khan", "O Level Mathematics", "Pakistan", 5, 140, "BSc Mathematics", "English, Urdu", "Builds exam confidence through clear, step-by-step problem solving.", "GMT+5"),
        new("Omar Ahmed", "Physics & Chemistry", "UAE", 7, 210, "MSc Physics", "English, Arabic", "Makes O and A Level science approachable with real-world examples.", "GMT+4"),
        new("Aisha Siddiqui", "Quran & Hifz", "Saudi Arabia", 8, 240, "Ijazah in Hifz (10 Qira'at)", "Arabic, English", "Guides full memorization with structured revision cycles for lasting retention.", "GMT+3"),
        new("Yusuf Bello", "Tajweed & Qira'at", "Nigeria", 9, 260, "Ijazah in Hafs & Warsh", "English, Arabic, Hausa", "Specialises in precise Tajweed rules and makhaarij for learners of all ages.", "GMT+1"),
        new("Fatima Noor", "Noorani Qaida & Kids Quran", "Pakistan", 6, 300, "Certified Female Quran Teacher", "Urdu, English", "Patient, kid-friendly foundation teaching for young beginners.", "GMT+5"),
        new("Bilal Hassan", "Arabic Language", "Jordan", 7, 190, "BA Arabic Language & Literature", "Arabic, English", "Teaches conversational and Classical Arabic through clear, structured levels.", "GMT+3"),
        new("Mariam Abdullah", "Islamic Studies", "United Kingdom", 5, 150, "BA Islamic Studies", "English, Arabic", "Covers aqeedah, seerah, and fiqh with age-appropriate, engaging lessons.", "GMT+0"),
        new("Ibrahim Sultan", "Quran for Adults", "Turkey", 10, 220, "Ijazah in Hafs Recitation", "Turkish, English, Arabic", "Helps adult learners restart Quran reading and build confidence at their own pace.", "GMT+3"),
        new("Zainab Ali", "Tajweed & Nazra", "Egypt", 4, 120, "Ijazah in Hafs (Female)", "Arabic, English", "Focuses on fluent Nazra reading with gentle, consistent correction.", "GMT+2")
    ];
}
