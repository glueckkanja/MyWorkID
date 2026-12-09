using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Identity.Web;
using MyWorkID.Server.Common;
using MyWorkID.Server.Features.GenerateTap.Entities;
using MyWorkID.Server.Features.VerifiedId.Entities;
using MyWorkID.Server.Filters;
using MyWorkID.Server.Options;

namespace MyWorkID.Server.Features.GenerateTap.Commands
{
    /// <summary>
    /// Handles the generation of a Temporary Access Pass (TAP) for a user.
    /// </summary>
    public class GenerateTap : IEndpoint
    {
        /// <summary>
        /// Maps the endpoint for generating a TAP.
        /// </summary>
        /// <param name="endpoints">The endpoint route builder.</param>
        public static void MapEndpoint(IEndpointRouteBuilder endpoints)
        {
            endpoints
                .MapPutWithOpenApi("api/me/generatetap", HandleAsync)
                .RequireAuthorization()
                .AddEndpointFilter<CheckGenerateTapAppConfigurationEndpointFilter>()
                .AddEndpointFilter<GenerateTapAuthContextEndpointFilter>()
                .AddEndpointFilter<CheckForObjectIdEndpointFilter>()
                .RequireRecentVerifiedId(VerifiedIdAction.GenerateTemporaryAccessPass)
                .WithTags(nameof(GenerateTap));
        }

        /// <summary>
        /// Handles the request to generate a TAP.
        /// </summary>
        /// <param name="user">The claims principal representing the user.</param>
        /// <param name="graphClient">The Graph service client.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The generated TAP or an error response.</returns>
        [Authorize(Roles = Strings.CREATE_TAP_ROLE)]
        public static async Task<IResult> HandleAsync(
            ClaimsPrincipal user,
            GraphServiceClient graphClient,
            IOptions<TapOptions> tapOptions,
            CancellationToken cancellationToken
        )
        {
            string? userId = user.GetObjectId();
            TapOptions tapSettings = tapOptions.Value;
            TemporaryAccessPassAuthenticationMethod tapRequest =
                new TemporaryAccessPassAuthenticationMethod();

            if (tapSettings.LifetimeInMinutes.HasValue)
            {
                tapRequest.LifetimeInMinutes = tapSettings.LifetimeInMinutes;
            }

            if (tapSettings.IsUsableOnce.HasValue)
            {
                tapRequest.IsUsableOnce = tapSettings.IsUsableOnce;
            }

            TemporaryAccessPassAuthenticationMethod? tapResponse = await graphClient
                .Users[userId]
                .Authentication.TemporaryAccessPassMethods.PostAsync(
                    tapRequest,
                    cancellationToken: cancellationToken
                );
            if (tapResponse?.TemporaryAccessPass == null || tapResponse?.Id == null)
            {
                return TypedResults.Problem(
                    detail: Strings.ERROR_UNABLE_TO_GENERATE_TAP,
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
            return TypedResults.Ok(
                new GenerateTapResponse(
                    tapResponse.Id,
                    tapResponse.TemporaryAccessPass,
                    tapResponse.LifetimeInMinutes,
                    tapResponse.IsUsableOnce
                )
            );
        }
    }
}
