namespace UrbanFood.API.Shared.Application.Patterns;

/// <summary>
/// Represents the outcome of an operation.
/// </summary>
/// <typeparam name="TValue">The successful result type.</typeparam>
/// <typeparam name="TError">The error information type.</typeparam>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public abstract record Result<TValue, TError>
{
    /// <summary>
    /// Represents a successful operation.
    /// </summary>
    /// <param name="Value">The resulting value.</param>
    public sealed record Success(TValue Value)
        : Result<TValue, TError>;

    /// <summary>
    /// Represents a failed operation.
    /// </summary>
    /// <param name="Error">The resulting error.</param>
    public sealed record Failure(TError Error)
        : Result<TValue, TError>;

    /// <summary>
    /// Indicates whether the operation succeeded.
    /// </summary>
    public bool IsSuccess => this is Success;

    /// <summary>
    /// Indicates whether the operation failed.
    /// </summary>
    public bool IsFailure => this is Failure;

    /// <summary>
    /// Transforms a successful result.
    /// </summary>
    /// <typeparam name="TNext">The transformed value type.</typeparam>
    /// <param name="onSuccess">The transformation function.</param>
    /// <returns>The transformed result.</returns>
    public Result<TNext, TError> Map<TNext>(
        Func<TValue, TNext> onSuccess) =>
        this switch
        {
            Success s => new Result<TNext, TError>.Success(
                onSuccess(s.Value)),

            Failure f => new Result<TNext, TError>.Failure(
                f.Error),

            _ => throw new InvalidOperationException(
                "Unknown Result type")
        };

    /// <summary>
    /// Transforms either a successful or failed result.
    /// </summary>
    /// <typeparam name="TResult">The final result type.</typeparam>
    /// <param name="onSuccess">The success function.</param>
    /// <param name="onFailure">The failure function.</param>
    /// <returns>The result of the corresponding function.</returns>
    public TResult Fold<TResult>(
        Func<TValue, TResult> onSuccess,
        Func<TError, TResult> onFailure) =>
        this switch
        {
            Success s => onSuccess(s.Value),

            Failure f => onFailure(f.Error),

            _ => throw new InvalidOperationException(
                "Unknown Result type")
        };

    /// <summary>
    /// Executes the action corresponding to the result.
    /// </summary>
    /// <param name="onSuccess">The success action.</param>
    /// <param name="onFailure">The failure action.</param>
    public void Match(
        Action<TValue> onSuccess,
        Action<TError> onFailure)
    {
        if (this is Success s)
            onSuccess(s.Value);
        else if (this is Failure f)
            onFailure(f.Error);
    }
}