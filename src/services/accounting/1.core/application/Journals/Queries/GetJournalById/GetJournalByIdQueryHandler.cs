using Accounting.Core.RequestResponse.Journals.Queries.GetJournalById;
using BuildingBlocks.Application.CQRS.Queries;

namespace Accounting.Core.Application.Journals.Queries.GetJournalById;

public sealed class GetJournalByIdQueryHandler(
    ILogger<GetJournalByIdQueryHandler> logger,
    IJournalRepository journalRepository)
    : BaseQueryHandler<GetJournalByIdQuery, GetJournalByIdResponse>(logger)
{
    protected override async Task<Result<GetJournalByIdResponse>> HandleAsync(
        GetJournalByIdQuery query,
        CancellationToken cancellationToken)
    {
        var journal = await journalRepository.GetByIdAsync(
            query.JournalEntryId,
            cancellationToken: cancellationToken);

        if (journal is null)
        {
            return Result<GetJournalByIdResponse>.Failure(Error.NotFound(
                "JournalEntry.NotFound",
                $"Journal entry with ID '{query.JournalEntryId}' was not found."));
        }

        var lines = journal.Lines
            .Select(line => new JournalLineResponse(line.Id, line.AccountId, line.Debit, line.Credit))
            .ToList();

        return Result<GetJournalByIdResponse>.Success(new GetJournalByIdResponse(
            journal.Id,
            journal.Date,
            journal.Description.Value,
            journal.Type.Value,
            journal.Type.Name,
            journal.Status.Name,
            lines,
            lines.Sum(line => line.Debit),
            lines.Sum(line => line.Credit)));
    }
}
