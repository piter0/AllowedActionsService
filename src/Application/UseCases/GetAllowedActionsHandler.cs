using Application.Abstractions;
using Domain.Services;

namespace Application.UseCases;

public class GetAllowedActionsHandler
{
    private readonly ICardDetailsProvider _provider;

    public GetAllowedActionsHandler(ICardDetailsProvider provider)
    {
        _provider = provider;
    }

    public async Task<GetAllowedActionsResult?> Handle(GetAllowedActionsQuery query)
    {
        var card = await _provider.GetCardDetails(query.UserId, query.CardNumber);

        if (card is null)
        {
            return null;
        }

        var actions = CardActionPolicy.GetAllowedActions(card);

        return new GetAllowedActionsResult(card.CardNumber, actions);
    }
}