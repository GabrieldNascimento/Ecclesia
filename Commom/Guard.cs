using System.Runtime.CompilerServices;

namespace Ecclesia.Commom
{
    public static class Guard
    {
        public static void AgainstNull<T>(T value, [CallerArgumentExpression("value")] string? parameterName = null) where T : class
        {
            if (value is null)
            {
                throw new ArgumentNullException(parameterName);
            }
        }

        public static void AgainstNullOrEmpty(string value, [CallerArgumentExpression("value")] string? parameterName = null)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Value cannot be null or empty.", parameterName);
            }
        }

        public static void AgainstNegativeOrZero(int value, [CallerArgumentExpression("value")] string? parameterName = null)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Value must be greater than zero.");
            }
        }
    }
}