using Application.DTOs.Response;
using Application.Resources;
using MediatR;
using Microsoft.Extensions.Logging;
using Application.DTOs.Accounts;
using Application.InterfacesServices;
using Microsoft.Extensions.Localization;

namespace Application.UseCases.Auth.Queries;

public class LoginQuery(LoginRequestDto dto) : IRequest<BaseApiResponse<LoginResponseDto>>
{
    public LoginRequestDto Dto { get; set; } = dto;
}

public class LoginQueryHandler(IAuthService Repository, ILogger<LoginQueryHandler> Logger, IStringLocalizer<SharedResource> localizer) : IRequestHandler<LoginQuery, BaseApiResponse<LoginResponseDto>>
{
    public async Task<BaseApiResponse<LoginResponseDto>> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Login in process");
        var value = await Repository.Login(request.Dto);
        return BaseApiResponse<LoginResponseDto>.Success(value, localizer["Loged in successfully"]);
    }
}


