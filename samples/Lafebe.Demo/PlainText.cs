using System.Text;

namespace Lafebe.Demo;

/// <summary>Reads the text files that people without any knowledge of code can edit.</summary>
internal static class PlainText
{
    /// <summary>The content of a file. It is part of the program, so nothing has to be loaded for it.</summary>
    public static byte[] Read(string name)
    {
        using Stream stream = typeof(PlainText).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"{name} is not part of the program.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    /// <summary>
    /// The lines with their numbers, without spaces around them. Empty lines and lines that start with # do not count.
    /// </summary>
    /// <param name="notUtf8">What to throw for the line with this number if its letters cannot be read.</param>
    public static IEnumerable<(int Number, string Line)> Lines(byte[] content, Func<int, FormatException> notUtf8)
    {
        // Line by line, to be able to say where it is. Letters outside of ASCII never contain the byte of a line break.
        int number = 0;
        for (int start = 0; start <= content.Length;)
        {
            number++;
            int end = Array.IndexOf(content, (byte)'\n', start);
            if (end < 0)
                end = content.Length;
            string line = Encoding.UTF8.GetString(content, start, end - start);
            // What takes the place of a letter that cannot be read, and what is left of UTF-16.
            if (line.IndexOfAny(new[] { '\uFFFD', '\0' }) >= 0)
                throw notUtf8(number);
            line = line.Trim().Trim('\uFEFF').Trim();
            if (line != "" && line[0] != '#')
                yield return (number, line);
            start = end + 1;
        }
    }
}
