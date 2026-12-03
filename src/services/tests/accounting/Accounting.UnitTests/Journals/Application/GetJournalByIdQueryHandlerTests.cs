using Accounting.Core.Application.Journals.Queries.GetJournalById;
using Accounting.Core.Contracts.Journals;
using Accounting.Core.Domain.Journals;
using Accounting.Core.Domain.Journals.Enums;
using Accounting.Core.RequestResponse.Journals.Queries.GetJournalById;
using BuildingBlocks.Common.Errors;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Accounting.UnitTests.Journals.Application;

public class GetJournalByIdQueryHandlerTests
{
    private readonly Mock<IJournalRepository> _repository = new(MockBehavior.Strict);
    private readonly Guid _journalId = Guid.NewGuid();
    private readonly DateOnly _date = new(2026, 1, 15);

    [Fact]
    public async Task Handle_WhenJournalIsPosted_ShouldReturnDetailsLinesAndTotals()
    {
        // Arrange
        var debitAccountId = Guid.NewGuid();
        var creditAccountId = Guid.NewGuid();
        var journal = JournalEntry.Create(_journalId, _date, "Opening balances", JournalType.Opening.Value);
        journal.AddLine(debitAccountId, debit: 125.75m, credit: 0);
        journal.AddLine(debitAccountId, debit: 24.25m, credit: 0);
        journal.AddLine(creditAccountId, debit: 0, credit: 150m);
        journal.Post();

        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;
        _repository.Setup(repository => repository.GetByIdAsync(_journalId, null, cancellationToken))
            .ReturnsAsync(journal);
        var handler = new GetJournalByIdQueryHandler(
            NullLogger<GetJournalByIdQueryHandler>.Instance, _repository.Object);

        // Act
        var result = await handler.Handle(new GetJournalByIdQuery(_journalId), cancellationToken);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var response = result.Value;
        response.Id.Should().Be(_journalId);
        response.Date.Should().Be(_date);
        response.Description.Should().Be("Opening balances");
        response.JournalTypeId.Should().Be(JournalType.Opening.Value);
        response.JournalTypeName.Should().Be(JournalType.Opening.Name);
        response.Status.Should().Be(JournalStatus.Posted.Name);
        response.Lines.Should().Equal(
            new JournalLineResponse(journal.Lines[0].Id, debitAccountId, 125.75m, 0),
            new JournalLineResponse(journal.Lines[1].Id, debitAccountId, 24.25m, 0),
            new JournalLineResponse(journal.Lines[2].Id, creditAccountId, 0, 150m));
        response.TotalDebit.Should().Be(150m);
        response.TotalCredit.Should().Be(150m);
    }

    [Fact]
    public async Task Handle_WhenDraftJournalHasNoLines_ShouldReturnEmptyLinesAndZeroTotals()
    {
        // Arrange
        var journal = JournalEntry.Create(_journalId, _date, "Draft entry", JournalType.General.Value);
        _repository.Setup(repository => repository.GetByIdAsync(_journalId, null, CancellationToken.None))
            .ReturnsAsync(journal);
        var handler = new GetJournalByIdQueryHandler(
            NullLogger<GetJournalByIdQueryHandler>.Instance, _repository.Object);

        // Act
        var result = await handler.Handle(new GetJournalByIdQuery(_journalId), CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var response = result.Value;
        response.Status.Should().Be(JournalStatus.Draft.Name);
        response.Lines.Should().BeEmpty();
        response.TotalDebit.Should().Be(0);
        response.TotalCredit.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WhenJournalDoesNotExist_ShouldReturnNotFoundError()
    {
        // Arrange
        _repository.Setup(repository => repository.GetByIdAsync(_journalId, null, CancellationToken.None))
            .ReturnsAsync((JournalEntry?)null);
        var handler = new GetJournalByIdQueryHandler(
            NullLogger<GetJournalByIdQueryHandler>.Instance, _repository.Object);

        // Act
        var result = await handler.Handle(new GetJournalByIdQuery(_journalId), CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.NotFound);
        result.Error.Code.Should().Be("JournalEntry.NotFound");
    }
}
