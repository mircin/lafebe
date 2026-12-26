using System;
using System.Globalization;
using System.Text;

namespace Lafebe
{
    // The form of a saved world: one record per line, a keyword followed by its values, separated by single spaces.
    // Texts are quoted; "-" stands for a missing value. What the records mean is in KnowledgeWorld.Saving.cs.

    /// <summary>
    /// Writes records. The result has only ASCII characters, so that no file encoding can damage a name.
    /// </summary>
    internal sealed class SaveWriter
    {
        private readonly StringBuilder _text = new StringBuilder();

        public SaveWriter Record(string keyword)
        {
            _text.Append(keyword);
            return this;
        }

        public SaveWriter Word(string word)
        {
            _text.Append(' ').Append(word);
            return this;
        }

        public SaveWriter Number(int value) => Word(value.ToString(CultureInfo.InvariantCulture));

        public SaveWriter Number(ulong value) => Word(value.ToString(CultureInfo.InvariantCulture));

        public SaveWriter OptionalNumber(int? value) => value == null ? Word("-") : Number(value.Value);

        public SaveWriter OptionalText(string? value) => value == null ? Word("-") : Text(value);

        public SaveWriter Text(string value)
        {
            _text.Append(" \"");
            foreach (char character in value)
            {
                if (character == '"' || character == '\\')
                    _text.Append('\\').Append(character);
                else if (character >= ' ' && character <= '~')
                    _text.Append(character);
                else
                    _text.Append("\\u").Append(((int)character).ToString("x4", CultureInfo.InvariantCulture));
            }
            _text.Append('"');
            return this;
        }

        public void EndRecord() => _text.Append('\n');

        public override string ToString() => _text.ToString();
    }

    /// <summary>
    /// Reads records and trusts nothing: whatever is not as expected ends in a <see cref="FormatException"/> that names
    /// the line. Never reserves memory because of a number in the text.
    /// </summary>
    internal sealed class SaveReader
    {
        private readonly string _text;
        private int _position;
        private int _line = 1;

        public SaveReader(string text)
        {
            _text = text;
        }

        public bool AtEnd => _position == _text.Length;

        public FormatException Error(string problem) => new FormatException($"Line {_line} of the saved world: {problem}");

        /// <summary>Starts the record if the line has this keyword; otherwise stays where it is.</summary>
        public bool TryRecord(string keyword)
        {
            if (string.CompareOrdinal(_text, _position, keyword, 0, keyword.Length) != 0)
                return false;
            int after = _position + keyword.Length;
            if (after < _text.Length && !IsSeparator(_text[after]))
                return false;
            _position = after;
            return true;
        }

        public void Record(string keyword)
        {
            if (!TryRecord(keyword))
                throw AtEnd ? CutOff() : Error($"expected '{keyword}' but found {Shorten(NextToken())}.");
        }

        public void EndRecord()
        {
            if (AtEnd)
                throw CutOff();
            // A file written in text mode may have Windows line ends.
            if (_text[_position] == '\r')
                _position++;
            if (AtEnd || _text[_position] != '\n')
                throw Error("the line does not end where it should.");
            _position++;
            _line++;
        }

        public int Number(int min, int max)
        {
            ReadOnlySpan<char> token = Token();
            if (!int.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
                || value < min || value > max)
                throw Error($"expected a whole number from {min} to {max} but found {Shorten(token)}.");
            return value;
        }

        public int Percent() => Number(0, 100);

        public int Day() => Number(int.MinValue, int.MaxValue);

        public int? OptionalDay() => IsMissing() ? (int?)null : Day();

        public ulong LongNumber()
        {
            ReadOnlySpan<char> token = Token();
            if (!ulong.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value))
                throw Error($"expected a whole number from 0 to {ulong.MaxValue} but found {Shorten(token)}.");
            return value;
        }

        public void Word(string expected)
        {
            ReadOnlySpan<char> token = Token();
            if (!token.SequenceEqual(expected.AsSpan()))
                throw Error($"expected '{expected}' but found {Shorten(token)}.");
        }

        /// <summary>One of two words; true if it is the first.</summary>
        public bool Either(string first, string second)
        {
            ReadOnlySpan<char> token = Token();
            if (token.SequenceEqual(first.AsSpan()))
                return true;
            if (token.SequenceEqual(second.AsSpan()))
                return false;
            throw Error($"expected '{first}' or '{second}' but found {Shorten(token)}.");
        }

        public string? OptionalText() => IsMissing() ? null : Text();

        public string Text()
        {
            Space();
            if (AtEnd)
                throw CutOff();
            if (_text[_position] != '"')
                throw Error($"expected a text in quotes but found {Shorten(NextToken())}.");
            _position++;

            var value = new StringBuilder();
            while (true)
            {
                if (AtEnd)
                    throw CutOff();
                char character = _text[_position++];
                if (character == '"')
                    return value.ToString();
                if (character == '\n' || character == '\r')
                    throw Error("a text has no closing quote.");
                value.Append(character == '\\' ? Escaped() : character);
            }
        }

        /// <summary>What a backslash stands for; the position is behind it.</summary>
        private char Escaped()
        {
            if (AtEnd)
                throw CutOff();
            char kind = _text[_position++];
            if (kind == '"' || kind == '\\')
                return kind;
            if (kind == 'u' && _text.Length - _position >= 4 && ushort.TryParse(_text.AsSpan(_position, 4),
                NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ushort code))
            {
                _position += 4;
                return (char)code;
            }
            throw Error("a text has a backslash with nothing valid behind it.");
        }

        private bool IsMissing()
        {
            if (_text.Length - _position < 2 || _text[_position] != ' ' || _text[_position + 1] != '-')
                return false;
            int after = _position + 2;
            if (after < _text.Length && !IsSeparator(_text[after]))
                return false; // a negative number
            _position = after;
            return true;
        }

        private ReadOnlySpan<char> Token()
        {
            Space();
            ReadOnlySpan<char> token = NextToken();
            _position += token.Length;
            return token;
        }

        private void Space()
        {
            if (AtEnd)
                throw CutOff();
            if (_text[_position] != ' ')
                throw Error("a value is missing.");
            _position++;
        }

        private ReadOnlySpan<char> NextToken()
        {
            int end = _position;
            while (end < _text.Length && !IsSeparator(_text[end]))
                end++;
            return _text.AsSpan(_position, end - _position);
        }

        private static bool IsSeparator(char character) => character == ' ' || character == '\n' || character == '\r';

        private FormatException CutOff() => Error("the text ends too early.");

        /// <summary>For messages: a broken text can be one endless word.</summary>
        public static string Shorten(ReadOnlySpan<char> value)
        {
            return value.Length > 40 ? "'" + value.Slice(0, 40).ToString() + "...'" : "'" + value.ToString() + "'";
        }
    }
}
