using System;

// <Violation>
class CA1884ViolationExample
{
    // Parses an endpoint such as "localhost:8080".
    public static int GetPort(string endpoint)
    {
        string[] parts = endpoint.Split(':', 2);
        if (parts.Length != 2)
        {
            throw new FormatException();
        }

        return int.Parse(parts[1]);
    }
}
// </Violation>

// <Fix>
class CA1884FixExample
{
    // Parses an endpoint such as "localhost:8080".
    public static int GetPort(string endpoint)
    {
        ReadOnlySpan<char> text = endpoint;
        Span<Range> parts = stackalloc Range[2];
        if (text.Split(parts, ':') != 2)
        {
            throw new FormatException();
        }

        return int.Parse(text[parts[1]]);
    }
}
// </Fix>
