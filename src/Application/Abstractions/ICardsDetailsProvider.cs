using Domain.Entities;

namespace Application.Abstractions;

public interface ICardDetailsProvider
{
    Task<CardDetails?> GetCardDetails(string userId, string cardNumber);
}