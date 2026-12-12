using Refit;

namespace HyRest.OnBase.WorkView;

/// <summary>
/// OnBase refused to create, change or delete a WorkView object: a value was invalid, a unique attribute
/// was duplicated, a script or event cancelled the change, or the user lacks the rights.
/// </summary>
public sealed class WorkViewValidationException : Exception
{
    /// <summary>Wraps the problem OnBase returned.</summary>
    public WorkViewValidationException(ValidationProblemModel problem, Exception? innerException = null)
        : base(Describe(problem), innerException)
    {
        Problem = problem;
    }

    /// <summary>What OnBase returned.</summary>
    public ValidationProblemModel Problem { get; }

    /// <summary>Why the change failed, such as <see cref="ObjectMaintenanceReturnCode.DuplicateUniqueAttribute"/>.</summary>
    public ObjectMaintenanceReturnCode ReturnCode => Problem.ReturnCode;

    /// <summary>The attribute values OnBase rejected, and why.</summary>
    public IReadOnlyList<ValidationItemDetailModel> Details => Problem.ValidationDetail?.ToList() ?? [];

    /// <summary>
    /// Turns a 400 response carrying a validation problem into a <see cref="WorkViewValidationException"/>;
    /// returns <see langword="null"/> for any other failure, which the caller should rethrow.
    /// </summary>
    public static async Task<WorkViewValidationException?> FromAsync(ApiException exception)
    {
        if (exception.StatusCode != System.Net.HttpStatusCode.BadRequest || string.IsNullOrWhiteSpace(exception.Content))
            return null;
        try
        {
            var problem = await exception.GetContentAsAsync<ValidationProblemModel>().ConfigureAwait(false);
            return problem is null ? null : new WorkViewValidationException(problem, exception);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static string Describe(ValidationProblemModel problem)
    {
        var details = problem.ValidationDetail?
            .Select(d => $"{d.AttributeName ?? d.DataAddress}: {d.ProblemDescription}")
            .ToList() ?? [];
        var head = problem.Detail ?? problem.Title ?? "OnBase rejected the WorkView object change.";
        return details.Count == 0
            ? $"{head} ({problem.ReturnCode})"
            : $"{head} ({problem.ReturnCode}): {string.Join("; ", details)}";
    }
}
