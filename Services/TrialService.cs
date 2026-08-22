using Microsoft.EntityFrameworkCore;
using ZamZamAcademy.Data;
using ZamZamAcademy.Models;

namespace ZamZamAcademy.Services;

public class TrialService(ApplicationDbContext db, ILogger<TrialService> log)
{
    public async Task<List<TrialRequest>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await PurgeExpiredRecycleItemsAsync(cancellationToken);

            return await db.TrialRequests
                .OrderByDescending(t => t.RequestedAt)
                .ToListAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to load trial requests.");
            return [];
        }
    }

    private async Task PurgeExpiredRecycleItemsAsync(CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow.AddDays(-15);
        var expiredRows = await db.TrialRequests
            .Where(t =>
                (t.Status == AppConstants.TrialStatus.Closed || t.Status == AppConstants.TrialStatus.NotInterested) &&
                (t.StatusUpdatedAt ?? t.RequestedAt) <= cutoff)
            .ToListAsync(cancellationToken);

        if (expiredRows.Count == 0) return;

        db.TrialRequests.RemoveRange(expiredRows);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.TrialRequests.CountAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to count trial requests.");
            return 0;
        }
    }

    public async Task<TrialRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await db.TrialRequests.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<int> PendingCountAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.TrialRequests.CountAsync(t => t.Status == AppConstants.TrialStatus.Pending, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Failed to count pending trial requests.");
            return 0;
        }
    }

    public async Task<(bool Ok, string Msg)> CreateAsync(TrialRequest r, CancellationToken cancellationToken = default)
    {
        try
        {
            // Form models use DataAnnotations before reaching this service; this guard adds a basic spam throttle.
            var now = DateTime.UtcNow;
            var recentDuplicate = await db.TrialRequests.AnyAsync(x =>
                x.Email == r.Email && x.RequestedAt >= now.AddSeconds(-60), cancellationToken);
            if (recentDuplicate)
                return (false, "Please wait a minute before submitting again.");

            r.RequestedAt = now;
            r.Status = AppConstants.TrialStatus.Pending;
            db.TrialRequests.Add(r);
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Trial request submitted successfully.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            log.LogError(ex, "Database error while creating trial request for {Email}.", r.Email);
            return (false, "Unable to submit the trial request right now.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unexpected error while creating trial request for {Email}.", r.Email);
            return (false, "Failed to submit request. Please try again.");
        }
    }

    public async Task<(bool Ok, string Msg)> UpdateAsync(int id, string status, string? meetLink, string? adminNotes, CancellationToken cancellationToken = default, int? assignedTutorId = null, bool updateAssignedTutor = false)
    {
        try
        {
            var r = await db.TrialRequests.FindAsync([id], cancellationToken);
            if (r is null)
            {
                return (false, "Record not found.");
            }

            r.Status = status;
            r.MeetLink = meetLink;
            r.AdminNotes = adminNotes;
            if (updateAssignedTutor) r.AssignedTutorId = assignedTutorId;
            r.StatusUpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Updated.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            log.LogError(ex, "Database error while updating trial request {Id}.", id);
            return (false, "Unable to update the trial request right now.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unexpected error while updating trial request {Id}.", id);
            return (false, "Failed to update. Please try again.");
        }
    }

    public async Task<(bool Ok, string Msg)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var r = await db.TrialRequests.FindAsync([id], cancellationToken);
            if (r is null)
            {
                return (false, "Record not found.");
            }

            db.TrialRequests.Remove(r);
            await db.SaveChangesAsync(cancellationToken);
            return (true, "Trial request deleted.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException ex)
        {
            log.LogError(ex, "Database error while deleting trial request {Id}.", id);
            return (false, "Unable to delete the trial request right now.");
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unexpected error while deleting trial request {Id}.", id);
            return (false, "Failed to delete. Please try again.");
        }
    }
}
