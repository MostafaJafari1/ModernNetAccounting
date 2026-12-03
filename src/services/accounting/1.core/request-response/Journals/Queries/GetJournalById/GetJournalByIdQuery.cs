using BuildingBlocks.Contracts.Application.CQRS.Queries;

namespace Accounting.Core.RequestResponse.Journals.Queries.GetJournalById;

public sealed record GetJournalByIdQuery(Guid JournalEntryId) : IQuery<GetJournalByIdResponse>;
