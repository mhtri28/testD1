using MediatR;

namespace SM.Application.UseCases.AuthUC.Queries.GetProfile;

public record GetProfileQuery : IRequest<GetProfileResult> {
}