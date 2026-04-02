namespace UppercaseCheckerLib
{
    public static class StringExtensions
    {
        public static bool StartsWithUpperCase(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return char.IsUpper(value[0]);
        }
    }
}