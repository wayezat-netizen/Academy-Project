using Microsoft.EntityFrameworkCore;
using ZamZamAcademy.Data;
using ZamZamAcademy.Models;

namespace ZamZamAcademy.Services;

public class TutorService(ApplicationDbContext db, ILogger<TutorService> log)
{
    public async Task<List<Tutor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.Tutors.OrderBy(t => t.Name).ToListAsync(cancellationToken);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to load tutors.");
            return [];
        }
    }

    public async Task<Tutor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await db.Tutors.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<(bool Ok, string Msg)> SaveAsync(Tutor tutor, CancellationToken cancellationToken = default)
    {
        try
        {
            if (tutor.Id == 0)
            {
                tutor.CreatedAt = DateTime.UtcNow;
                db.Tutors.Add(tutor);
            }
            else
            {
                var existing = await db.Tutors.FindAsync([tutor.Id], cancellationToken);
                if (existing is null) return (false, "Tutor not found.");
                existing.Name = tutor.Name;
                existing.Email = tutor.Email;
                existing.WhatsAppNumber = tutor.WhatsAppNumber;
                existing.Specialty = tutor.Specialty;
                existing.Gender = tutor.Gender;
                existing.Status = tutor.Status;
                existing.Timezone = tutor.Timezone;
                existing.Notes = tutor.Notes;
            }

            await db.SaveChangesAsync(cancellationToken);
            return (true, "Tutor saved.");
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to save tutor {Id}.", tutor.Id);
            return (false, "Unable to save tutor right now.");
        }
    }

    public async Task<(bool Ok, string Msg)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var tutor = await db.Tutors.FindAsync([id], cancellationToken);
            if (tutor is null) return (false, "Tutor not found.");

            await db.Enrollments
                .Where(e => e.AssignedTutorId == id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(e => e.AssignedTutorId, (int?)null), cancellationToken);

            await db.TrialRequests
                .Where(t => t.AssignedTutorId == id)
                .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.AssignedTutorId, (int?)null), cancellationToken);

            db.Tutors.Remove(tutor);
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Tutor deleted and related records were marked unassigned.");
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to delete tutor {Id}.", id);
            return (false, "Unable to delete tutor right now.");
        }
    }
}
