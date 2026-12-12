namespace HyRest;

/// <summary>A typed HTTP client for one Hyland API.</summary>
public interface IHylandApiClient
{
    /// <summary>The underlying HTTP client.</summary>
    HttpClient HttpClient { get; }
}