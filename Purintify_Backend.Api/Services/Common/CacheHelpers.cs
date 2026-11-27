using Microsoft.Extensions.Caching.Hybrid;

namespace Purintify_Backend.Api.Services.Common;

public record PagedResult<T>(List<T> Items, int Total);

public static class Paging
{
    public static (int Page, int Size) Normalize(int page, int pageSize, int max = 100) => (Math.Max(page, 1), Math.Clamp(pageSize, 1 , max));
}

public static class CacheTags
{
    public const string ProjectLists = "project-lists";
    public static string Project(int projectId) => $"project:{projectId}";
    public static string User(int userId) => $"user:{userId}";
    public static string Board(int boardId) => $"board:{boardId}";
}

public static class CacheOptions
{
    public static HybridCacheEntryOptions Short { get; } = new() { Expiration = TimeSpan.FromSeconds(30), LocalCacheExpiration = TimeSpan.FromSeconds(15) };

    public static HybridCacheEntryOptions Access { get; } = new() { Expiration = TimeSpan.FromSeconds(2), LocalCacheExpiration = TimeSpan.FromSeconds(30)};
}
