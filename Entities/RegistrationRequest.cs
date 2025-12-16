using System;

namespace Tamrin.Entities;
/// <summary>
/// The request type for the "/register" endpoint added by <see cref="IdentityApiEndpointRouteBuilderExtensions.MapIdentityApi"/>.
/// </summary>
public sealed class RegistrationRequest
{
    public required string PhoneNumber { get; init; }

}
