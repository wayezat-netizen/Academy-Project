using Microsoft.EntityFrameworkCore;
using ZamZamAcademy.Data;
using ZamZamAcademy.Models;

namespace ZamZamAcademy.Services;

public class EnrollmentService(ApplicationDbContext db, ILogger<EnrollmentService> log)
{
    public async Task<List<Enrollment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.Enrollments
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to load enrollments.");
            return [];
        }
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.Enrollments.CountAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to count enrollments.");
            return 0;
        }
    }

    public async Task<Enrollment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await db.Enrollments.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<(bool Ok, string Msg)> CreateAsync(Enrollment e, CancellationToken cancellationToken = default)
    {
        try
        {
            // Form models use DataAnnotations before reaching this service; this guard adds a basic spam throttle.
            var now = DateTime.UtcNow;
            if (!e.CameFromTrial)
            {
                var recentDuplicate = await db.Enrollments.AnyAsync(x =>
                    x.Email == e.Email && x.EnrolledAt >= now.AddSeconds(-60), cancellationToken);
                if (recentDuplicate)
                    return (false, "Please wait a minute before submitting again.");
            }
            else if (!string.IsNullOrWhiteSpace(e.AdminNotes))
            {
                var alreadyConverted = await db.Enrollments.AnyAsync(x =>
                    x.CameFromTrial && x.AdminNotes == e.AdminNotes, cancellationToken);
                if (alreadyConverted)
                    return (true, "Enrollment already exists for this trial.");
            }

            e.EnrolledAt = now;
            e.Status ??= AppConstants.EnrollmentStatus.PendingReview;
            db.Enrollments.Add(e);
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Enrollment submitted successfully.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            log.LogError(ex, "Database error while creating enrollment for {Email}.", e.Email);
            return (false, "Unable to submit the enrollment right now.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unexpected error while creating enrollment for {Email}.", e.Email);
            return (false, "Failed to submit enrollment. Please try again.");
        }
    }

    public async Task<(bool Ok, string Msg)> UpdateAsync(int id, string status, string? adminNotes, CancellationToken cancellationToken = default, int? assignedTutorId = null, bool updateAssignedTutor = false)
    {
        try
        {
            var e = await db.Enrollments.FindAsync([id], cancellationToken);
            if (e is null)
            {
                return (false, "Record not found.");
            }

            e.Status = status;
            e.AdminNotes = adminNotes;
            if (updateAssignedTutor) e.AssignedTutorId = assignedTutorId;
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Updated.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            log.LogError(ex, "Database error while updating enrollment {Id}.", id);
            return (false, "Unable to update the enrollment right now.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unexpected error while updating enrollment {Id}.", id);
            return (false, "Failed to update. Please try again.");
        }
    }

    public async Task<(bool Ok, string Msg)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var e = await db.Enrollments.FindAsync([id], cancellationToken);
            if (e is null)
            {
                return (false, "Record not found.");
            }

            db.Enrollments.Remove(e);
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Enrollment deleted.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            log.LogError(ex, "Database error while deleting enrollment {Id}.", id);
            return (false, "Unable to delete the enrollment right now.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unexpected error while deleting enrollment {Id}.", id);
            return (false, "Failed to delete. Please try again.");
        }
    }
}
