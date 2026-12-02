namespace GymTracker.Api.Contracts.Categories;

public sealed record CategoryResponse(long Id, string Name);

public sealed record CreateCategoryRequest(string Name);

public sealed record UpdateCategoryRequest(string Name);