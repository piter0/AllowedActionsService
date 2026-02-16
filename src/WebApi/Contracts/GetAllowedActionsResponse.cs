namespace Api.Contracts;
public record GetAllowedActionsResponse(
    string CardNumber,
    IEnumerable<string> AllowedActions);