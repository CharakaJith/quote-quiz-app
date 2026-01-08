namespace server.Helpers
{
    public static class StringHelpers
    {
        /// <summary>
        /// Converts the first character of a string to camel case.
        /// </summary>
        /// <param name="str">String to convert</param>
        /// <returns>Camel case string</returns>
        public static string ToCamelCase(string str)
        {
            if (string.IsNullOrEmpty(str) || !char.IsUpper(str[0]))
                return str;

            return char.ToLowerInvariant(str[0]) + str.Substring(1);
        }
    }
}