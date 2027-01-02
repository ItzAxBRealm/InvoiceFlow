namespace InvoiceFlow.Domain.Validation;

public static class Abn
{
    private static readonly int[] Weights = [10, 1, 3, 5, 7, 9, 11, 13, 15, 17, 19];

    public static string? Normalise(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : string.Concat(value.Where(c => !char.IsWhiteSpace(c)));

    public static bool IsValid(string? value)
    {
        var abn = Normalise(value);
        if (abn is null || abn.Length != Weights.Length || !abn.All(char.IsAsciiDigit))
            return false;

        var digits = abn.Select(c => c - '0').ToArray();
        digits[0] -= 1;
        return digits.Zip(Weights, (digit, weight) => digit * weight).Sum() % 89 == 0;
    }
}
