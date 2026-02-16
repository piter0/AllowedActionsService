using Domain.Enums;

namespace Domain.Entities;

public record CardDetails(
    string CardNumber,
    CardType CardType,
    CardStatus CardStatus,
    bool IsPinSet);