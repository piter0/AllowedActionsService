namespace Application.UseCases
{
    public record GetAllowedActionsResult(
        string CardNumber,
        IEnumerable<string> AllowedActions);
}
