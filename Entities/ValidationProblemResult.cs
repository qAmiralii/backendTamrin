using System;
using System.Reflection;
using Microsoft.AspNetCore.Http.Metadata;

namespace Tamrin.Entities;

public sealed class ValidationProblemResult : IResult
{
    public required string ProblemDetails { get; set; }

    public Task ExecuteAsync(HttpContext httpContext)
    {
        throw new NotImplementedException();
    }
}
