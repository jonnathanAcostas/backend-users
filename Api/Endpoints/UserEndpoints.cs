using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using backend_user.Api.Requests;
using backend_user.Application.DTOs;
using backend_user.Application.Services;

namespace backend_user.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users")
            .WithTags("Users")
            .WithOpenApi();

        group.MapGet("/", GetUsers)
            .WithName("GetUsers")
            .WithSummary("Get all users")
            .Produces<IReadOnlyList<UserResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetUserById)
            .WithName("GetUserById")
            .WithSummary("Get user by ID")
            .Produces<UserResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateUser)
            .WithName("CreateUser")
            .WithSummary("Create a new user")
            .Produces<UserResponseDto>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", UpdateUser)
            .WithName("UpdateUser")
            .WithSummary("Update an existing user")
            .Produces<UserResponseDto>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", DeleteUser)
            .WithName("DeleteUser")
            .WithSummary("Delete user by ID")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetUsers(IUserService userService, CancellationToken ct)
    {
        var users = await userService.GetAllAsync(ct);
        return Results.Ok(users);
    }

    private static async Task<IResult> GetUserById(Guid id, IUserService userService, CancellationToken ct)
    {
        var user = await userService.GetByIdAsync(id, ct);
        return Results.Ok(user);
    }

    private static async Task<IResult> CreateUser(
        [FromBody] CreateUserRequest request,
        IUserService userService,
        IValidator<CreateUserRequest> validator,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return Results.ValidationProblem(errors);
        }

        var dto = new CreateUserDto(request.FirstName, request.LastName, request.Email);
        var created = await userService.CreateAsync(dto, ct);
        return Results.Created($"/users/{created.Id}", created);
    }

    private static async Task<IResult> UpdateUser(
        Guid id,
        [FromBody] UpdateUserRequest request,
        IUserService userService,
        IValidator<UpdateUserRequest> validator,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return Results.ValidationProblem(errors);
        }

        var dto = new UpdateUserDto(id, request.FirstName, request.LastName, request.Email);
        var updated = await userService.UpdateAsync(dto, ct);
        return Results.Ok(updated);
    }

    private static async Task<IResult> DeleteUser(Guid id, IUserService userService, CancellationToken ct)
    {
        await userService.DeleteAsync(id, ct);
        return Results.NoContent();
    }
}
