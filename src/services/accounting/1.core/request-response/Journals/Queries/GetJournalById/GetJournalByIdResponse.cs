namespace Accounting.Core.RequestResponse.Journals.Queries.GetJournalById;

public sealed record GetJournalByIdResponse(
    Guid Id,
    DateOnly Date,
    string Description,
    int JournalTypeId,
    string JournalTypeName,
    string Status,
    IReadOnlyList<JournalLineResponse> Lines,
    decimal TotalDebit,
    decimal TotalCredit);

public sealed record JournalLineResponse(Guid Id, Guid AccountId, decimal Debit, decimal Credit);
