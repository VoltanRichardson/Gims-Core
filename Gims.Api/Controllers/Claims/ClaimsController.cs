using Gims.Contracts.Claims.Requests;
using Gims.Contracts.Claims.Dtos;
using Gims.Infrastructure.EF;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Gims.Core.Claims.Enums;
using Gims.App.Claims.Handlers;
using Gims.App.Claims.Commands;

namespace Gims.Api.Controllers.Claims;

[ApiController]
[Route("api/claims")]
public sealed class ClaimsController : ControllerBase
{
    private readonly AssessClaimHandler _assess;
    private readonly AcceptClaimHandler _accept;
    private readonly DenyClaimHandler _deny;
    private readonly CloseClaimHandler _close;
    private readonly GimsDbContext _db;

    public ClaimsController(
        AssessClaimHandler assess,
        AcceptClaimHandler accept,
        DenyClaimHandler deny,
        CloseClaimHandler close,
        GimsDbContext db)
    {
        _assess = assess;
        _accept = accept;
        _deny = deny;
        _close = close;
        _db = db;
    }

    [HttpPost("{id:guid}/assess")]
    public async Task<IActionResult> Assess(Guid id, [FromBody] AssessClaimRequest request, CancellationToken ct)
    {
        var cmd = new AssessClaimCommand(
            ClaimId: id,
            AllocationSnapshotId: request.AllocationSnapshotId,
            AssessmentNotes: request.AssessmentNotes,
            CoverageInterpretationNotes: request.CoverageInterpretationNotes,
            Actor: request.Actor
        );

        await _assess.Handle(cmd, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, [FromBody] AcceptClaimRequest request, CancellationToken ct)
    {
        var cmd = new AcceptClaimCommand(
            ClaimId: id,
            Actor: request.Actor
        );

        await _accept.Handle(cmd, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/deny")]
    public async Task<IActionResult> Deny(Guid id, [FromBody] DenyClaimRequest request, CancellationToken ct)
    {
        var cmd = new DenyClaimCommand(
            ClaimId: id,
            DenialReason: request.DenialReason,
            Actor: request.Actor
        );

        await _deny.Handle(cmd, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, [FromBody] CloseClaimRequest request, CancellationToken ct)
    {
        var cmd = new CloseClaimCommand(
            ClaimId: id,
            Actor: request.Actor
        );

        await _close.Handle(cmd, ct);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var claim = await _db.Claims
            .Where(x => x.Id == id)
            .Select(x => new ClaimViewDto
            {
                Id = x.Id,
                PolicyNumber = x.PolicyNumber,
                Status = x.Status.ToString(),
                LossDate = x.LossDate,
                IncidentTypeCode = x.IncidentTypeCode,
                Description = x.Description,
                AllocationSnapshotId = x.AllocationSnapshotId,
                AssessedBy = x.AssessedBy,
                AssessedAtUtc = x.AssessedAtUtc,
                DenialReason = x.DenialReason
            })
            .FirstOrDefaultAsync(ct);

        return claim is null ? NotFound() : Ok(claim);
    }

    // ----------------------------
    // Get all Claims (filter + paginate)
    // GET /api/claims?status=Assessed&policyNumber=POL-TEST&page=1&pageSize=25
    // ----------------------------
    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery(Name = "status")] string? status,
    [FromQuery(Name = "policyNumber")] string? policyNumber,
    [FromQuery(Name = "incidentTypeCode")] string? incidentTypeCode,
    [FromQuery(Name = "lossDateFromUtc")] DateTime? lossDateFromUtc,
    [FromQuery(Name = "lossDateToUtc")] DateTime? lossDateToUtc,
    [FromQuery(Name = "reportedFromUtc")] DateTime? reportedFromUtc,
    [FromQuery(Name = "reportedToUtc")] DateTime? reportedToUtc,
    [FromQuery(Name = "sortBy")] string? sortBy,
    [FromQuery(Name = "sortDir")] string? sortDir,
    [FromQuery(Name = "page")] int page = 1,
    [FromQuery(Name = "pageSize")] int pageSize = 25,
    CancellationToken ct = default)
    {
        // normalize paging
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 25;
        if (pageSize > 200) pageSize = 200;

        var query = _db.Claims.AsNoTracking().AsQueryable();

        // --- Filtering ---
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<ClaimStatus>(status.Trim(), ignoreCase: true, out var statusEnum))
                return BadRequest(new { error = $"Invalid status '{status}'. Valid: Registered, Assessed, Accepted, Denied, Closed." });

            query = query.Where(x => x.Status == statusEnum);
        }

        if (!string.IsNullOrWhiteSpace(policyNumber))
            query = query.Where(x => x.PolicyNumber.Contains(policyNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(incidentTypeCode))
            query = query.Where(x => x.IncidentTypeCode.Contains(incidentTypeCode.Trim()));

        if (lossDateFromUtc.HasValue)
        {
            var from = DateOnly.FromDateTime(lossDateFromUtc.Value);
            query = query.Where(x => x.LossDate >= from);
        }

        if (lossDateToUtc.HasValue)
        {
            var to = DateOnly.FromDateTime(lossDateToUtc.Value);
            query = query.Where(x => x.LossDate <= to);
        }

        if (reportedFromUtc.HasValue)
            query = query.Where(x => x.ReportedAtUtc >= reportedFromUtc.Value);

        if (reportedToUtc.HasValue)
            query = query.Where(x => x.ReportedAtUtc <= reportedToUtc.Value);

        // count before paging
        var totalCount = await query.CountAsync(ct);

        // --- Sorting ---
        sortBy = (sortBy ?? "reported").Trim().ToLowerInvariant();
        var desc = !string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);

        query = (sortBy, desc) switch
        {
            ("loss", true) => query.OrderByDescending(x => x.LossDate),
            ("loss", false) => query.OrderBy(x => x.LossDate),

            ("policy", true) => query.OrderByDescending(x => x.PolicyNumber),
            ("policy", false) => query.OrderBy(x => x.PolicyNumber),

            ("status", true) => query.OrderByDescending(x => x.Status),
            ("status", false) => query.OrderBy(x => x.Status),

            (_, true) => query.OrderByDescending(x => x.ReportedAtUtc),
            (_, false) => query.OrderBy(x => x.ReportedAtUtc),
        };

        // --- Paging ---
        var skip = (page - 1) * pageSize;

        var items = await query
            .Skip(skip)
            .Take(pageSize)
            .Select(x => new ClaimViewDto
            {
                Id = x.Id,
                PolicyNumber = x.PolicyNumber,
                Status = x.Status.ToString(),
                LossDate = x.LossDate,
                IncidentTypeCode = x.IncidentTypeCode,
                Description = x.Description,
                AllocationSnapshotId = x.AllocationSnapshotId,
                AssessedBy = x.AssessedBy,
                AssessedAtUtc = x.AssessedAtUtc,
                DenialReason = x.DenialReason
            })
            .ToListAsync(ct);

        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            items
        });
    }

    [HttpGet("{id:guid}/history")]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken ct)
    {
        var history = await _db.ClaimHistories
            .Where(x => x.ClaimId == id)
            .OrderBy(x => x.OccurredAtUtc)
            .Select(x => new ClaimHistoryDto
            {
                FromStatus = x.FromStatus.ToString(),
                ToStatus = x.ToStatus.ToString(),
                OccurredAtUtc = x.OccurredAtUtc,
                Actor = x.Actor,
                Notes = x.Notes
            })
            .ToListAsync(ct);

        return Ok(history);
    }
}

// Request DTOs
public sealed record AssessClaimRequest(Guid AllocationSnapshotId, string AssessmentNotes, string CoverageInterpretationNotes, string Actor);
public sealed record AcceptClaimRequest(string Actor);
public sealed record DenyClaimRequest(string DenialReason, string Actor);
public sealed record CloseClaimRequest(string Actor);

// Response DTO
public sealed class ClaimViewDto
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly LossDate { get; set; }
    public string IncidentTypeCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid? AllocationSnapshotId { get; set; }
    public string? AssessedBy { get; set; }
    public DateTime? AssessedAtUtc { get; set; }
    public string? DenialReason { get; set; }
}

public sealed class ClaimsListQuery
{
    // Filtering
    public string? Status { get; set; }
    public string? PolicyNumber { get; set; }
    public string? IncidentTypeCode { get; set; }

    // Date filters (use DateTime in query string; we convert to DateOnly for LossDate)
    public DateTime? LossDateFromUtc { get; set; }
    public DateTime? LossDateToUtc { get; set; }

    public DateTime? ReportedFromUtc { get; set; }
    public DateTime? ReportedToUtc { get; set; }

    // Sorting
    public string? SortBy { get; set; }     // reported | loss | policy | status
    public string? SortDir { get; set; }    // asc | desc

    // Pagination
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
