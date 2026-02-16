using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Services;

public static class CardActionPolicy
{
    public static IReadOnlyCollection<string> GetAllowedActions(CardDetails card)
    {
        var actions = new List<string>();

        switch (card.CardType)
        {
            case CardType.Prepaid:
                ResolvePrepaid(card, actions);
                break;

            case CardType.Debit:
                ResolveDebit(card, actions);
                break;

            case CardType.Credit:
                ResolveCredit(card, actions);
                break;
        }

        return actions;
    }

    private static void ResolvePrepaid(CardDetails card, List<string> actions)
    {
        if (card.CardStatus == CardStatus.Closed)
        {
            actions.AddRange([
                AllowedAction.ACTION3,
                AllowedAction.ACTION4,
                AllowedAction.ACTION9
            ]);
        }
    }

    private static void ResolveDebit(CardDetails card, List<string> actions)
    {
        if (card.CardStatus == CardStatus.Active)
        {
            actions.AddRange([
                AllowedAction.ACTION1,
                AllowedAction.ACTION2,
                AllowedAction.ACTION3
            ]);
        }
    }

    private static void ResolveCredit(CardDetails card, List<string> actions)
    {
        if (card.CardStatus == CardStatus.Blocked)
        {
            actions.AddRange([
                AllowedAction.ACTION3,
                AllowedAction.ACTION4,
                AllowedAction.ACTION5,
                AllowedAction.ACTION8,
                AllowedAction.ACTION9
            ]);

            if (card.IsPinSet)
            {
                actions.Add(AllowedAction.ACTION6);
                actions.Add(AllowedAction.ACTION7);
            }
        }
    }
}