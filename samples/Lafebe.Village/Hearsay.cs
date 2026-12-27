using System.Text;
using System.Text.RegularExpressions;

namespace Lafebe.Village
{
    /// <summary>
    /// Takes "they say" off a rumor. Whoever passes it on says that themselves; otherwise they would say that people say
    /// that people say it.
    /// </summary>
    internal static class Hearsay
    {
        // All patterns read small letters without the special ones of Turkish; see Simple.
        private static readonly Regex TurkishEnd = new Regex(
            @"[\s,;:'’]+(oyle )?(diyolar(mis)?|diyorlar(mis)?|deniyor(mus)?|deniliyor(mus)?|derler(mis)?"
            + @"|diye (duydum|duymustum|konusuluyor|konusuyorlar|soyleniyor|soyluyorlar|anlatiyorlar))(?=[\s.,;:!?…'’]*$)",
            RegexOptions.CultureInvariant);

        private static readonly Regex TurkishStart = new Regex(
            @"^[\s'’]*((herkes|millet|koyde|koylu|koyluler)? ?(diyor|diyolar|diyorlar|derler|deniyor|duydum) ki|duyduguma gore|soylenene gore|dediklerine gore)[\s,:]+",
            RegexOptions.CultureInvariant);

        private static readonly Regex EnglishEnd = new Regex(
            @",\s*(or so )?((they|people|folks|some|some people) (say|are saying)|i('ve| have)? heard)(?=[\s.,;:!?…'’]*$)", RegexOptions.CultureInvariant);

        // "People say bad things about Cemal" is not hearsay but the rumor itself.
        private static readonly Regex EnglishStart = new Regex(
            @"^[\s'’]*(((they|people|folks|some|some people|everybody|everyone) (say|says|are saying|is saying)|it is said|it's said|rumou?r has it|word is)( that)?"
            + @"|i('ve| have)? heard that)([\s,:]+(?!(\S+ ){0,3}(things?|words?|lies|hello)\b)|$)", RegexOptions.CultureInvariant);

        private static readonly Regex Nothing = new Regex(
            @"^\W*(diyolar(mis)?|diyorlar(mis)?|deniyor(mus)?|deniliyor(mus)?|derler(mis)?|(they|people|folks|some people) (say|are saying))( ki| that)?\W*$",
            RegexOptions.CultureInvariant);

        // "Cemal'e hirsiz diyorlar" says what they call somebody: without its verb nothing would be left of it.
        private static readonly Regex Called = new Regex(
            @"(?<![\w'’])(bana|sana|ona|bize|size|onlara|buna|suna|\w{2,}(na|ne|ya|ye)|\w+['’]y?[ae]|(halil|duran)e|(halil|duran)a|zeynepe|rusteme|nazliya|cemale|asiyeye|idrise|veliye|haticeye)(?![\w'’])",
            RegexOptions.CultureInvariant);

        private static readonly Regex HasVerb = new Regex(
            @"(?<!\w)(?!(cadi|kadi|kedi)$)\w*(m[iu]s|yor|[dt][iu]|aca[k]|ece[k]|yor(mus|du)|maz|mez|[iu]rmis|var|yok|degil)(lar|ler|t[iu]r|d[iu]r)?[\s.,;:!?…'’]*$",
            RegexOptions.CultureInvariant);

        /// <summary>The rumor alone; empty if there is nothing but "they say".</summary>
        public static string Without(string text)
        {
            while (true)
            {
                string simple = Simple(text);
                if (Nothing.IsMatch(simple))
                    return "";
                Match end = TurkishEnd.Match(simple);
                if (end.Success && Called.IsMatch(simple.Substring(0, end.Index)) && !HasVerb.IsMatch(simple.Substring(0, end.Index)))
                    end = Match.Empty;
                if (!end.Success)
                    end = EnglishEnd.Match(simple);
                if (end.Success)
                {
                    text = Unquoted(text.Substring(0, end.Index) + text.Substring(end.Index + end.Length));
                    continue;
                }
                Match start = TurkishStart.Match(simple);
                bool isTurkish = start.Success;
                if (!isTurkish)
                    start = EnglishStart.Match(simple);
                if (!start.Success)
                    return text;
                text = Unquoted(text.Substring(start.Length));
                if (text != "")
                    text = (isTurkish && text[0] == 'i' ? 'İ' : char.ToUpperInvariant(text[0])) + text.Substring(1);
            }
        }

        // "'Veli gitmis' diyorlar": the marks belong to the saying.
        private static string Unquoted(string text)
        {
            text = text.Trim();
            string inside = text.TrimEnd('.', '!', '?', '…', ' ');
            if (inside.Length > 2 && inside[0] == '\'' && (inside[inside.Length - 1] == '\'' || inside.IndexOf('\'', 1) < 0))
                return (inside.Trim('\'') + text.Substring(inside.Length)).Trim();
            return text;
        }

        /// <summary>Small letters, each in the place of the one it stands for.</summary>
        private static string Simple(string text)
        {
            const string special = "ıİIüÜöÖşŞçÇğĞ", plain = "iiiuuoossccgg";
            var simple = new StringBuilder(text.Length);
            foreach (char sign in text)
            {
                int at = special.IndexOf(sign);
                simple.Append(at >= 0 ? plain[at] : char.ToLowerInvariant(sign));
            }
            return simple.ToString();
        }
    }
}
