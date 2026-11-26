namespace Clothess.Core;

public sealed record Error(string ErrorTitle, string? Details, Exception? Ex);
