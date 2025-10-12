namespace SM.Application.UseCases.UserUC.Queries.GetAllUser
{
    public record GetAllUserResult
    (
        Guid Id,
        string FullName,
        string UserName,
        string Roll,
        DateTime CreatedAt
    );
}
