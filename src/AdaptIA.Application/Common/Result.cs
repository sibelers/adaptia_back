namespace AdaptIA.Application.Common;

/// <summary>
/// Result pattern — encapsula sucesso ou falha sem lançar exceções para fluxos de negócio.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, AppError error)
    {
        if (isSuccess && error != AppError.None)
            throw new InvalidOperationException("Um resultado bem-sucedido não pode conter um erro.");
        if (!isSuccess && error == AppError.None)
            throw new InvalidOperationException("Um resultado de falha deve conter um erro.");

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public AppError Error { get; }

    public static Result Success() => new(true, AppError.None);
    public static Result Failure(AppError error) => new(false, error);
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(AppError error) => Result<T>.Failure(error);
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value) : base(true, AppError.None) => _value = value;
    private Result(AppError error) : base(false, error) => _value = default;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Não é possível acessar o valor de um resultado de falha.");

    public static Result<T> Success(T value) => new(value);
    public new static Result<T> Failure(AppError error) => new(error);

    /// <summary>Mapeia o valor interno sem sair do contexto Result.</summary>
    public Result<TOut> Map<TOut>(Func<T, TOut> mapper) =>
        IsSuccess ? Result<TOut>.Success(mapper(Value)) : Result<TOut>.Failure(Error);
}
