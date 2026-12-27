using System.Collections.Generic;
using System.Linq;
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
            + @"|i('ve| have)? heard that)([\s,:]+(?!(\S+ ){0,3}(things?|words?|lies|hello|yes|no|nothing|so)\b)|$)", RegexOptions.CultureInvariant);

        private static readonly Regex Nothing = new Regex(
            @"^\W*(oyle )?(diyolar(mis)?|diyorlar(mis)?|deniyor(mus)?|deniliyor(mus)?|derler(mis)?|(they|people|folks|some people) (say|are saying))( ki| that)?\W*$",
            RegexOptions.CultureInvariant);

        // "Bu yemege keskek derler", "Cemal icin neler diyorlar": there the saying is the verb of the rumor itself.
        private static readonly Regex Verb = new Regex(
            @"^(\w{2,}(m[iu]s|yor|[dt][iu]|[ae]ca[k]|[ae]ce[k])(lar|ler)?(m[iu]s|[dt][iu]|[dt][iu]r)?(lar|ler)?|var|yok|degil|(var|yok|degil)(m[iu]s|d[iu]))$",
            RegexOptions.CultureInvariant);

        // Endings that many nouns have too: "pazar", "seker".
        private static readonly Regex VerbOrNoun = new Regex(@"^\w{2,}([aeiu]r|maz|mez)(lar|ler)?(m[iu]s|d[iu])?$", RegexOptions.CultureInvariant);

        private static readonly HashSet<string> NoVerbs = new HashSet<string>
        {
            "gumus", "yemis", "dolmus", "ermis", "gecmis", "kurumus", "durmus", "kedi", "simdi", "yedi", "kendi", "cadi", "kadi", "hindi", "efendi",
            "alti", "parti", "kutu", "ordu", "yiyecek", "giyecek", "icecek", "alacak", "gelecek"
        };

        private static readonly HashSet<string> ToSomebody = new HashSet<string>
        {
            "bana", "sana", "ona", "bize", "size", "onlara", "buna", "suna", "bunlara", "buraya", "oraya", "suraya"
        };

        // "Veli hirsiz", "Veli cok zengin": a sentence without a verb.
        private static readonly Regex NameAndNoun = new Regex(
            @"^\w+ ((cok|pek|tam|bir|tam bir|buyuk|gizli|gercek|en) )?(?!(ne|neler|sey|seyler|oyle|boyle|soyle|bir|cok|pek|hep|icin|hakkinda) )\w+ $",
            RegexOptions.CultureInvariant);

        private static readonly HashSet<string> Names = new HashSet<string>(VillageData.People.SelectMany(person => new[] { Simple(person.Name), person.Id }));

        /// <summary>
        /// Whether this could be said without "they say" after it. In doubt it could not: a "they say" too many does less harm
        /// than a rumor without its verb.
        /// </summary>
        private static bool IsSentence(string simple)
        {
            string[] words = Regex.Matches(simple, @"\w+(?:['’]\w+)*").Cast<Match>().Select(match => match.Value).ToArray();
            if (words.Length < 2 || ToSomebody.Contains(words[0]) || words[1] == "icin" || words[1] == "hakkinda")
                return false;
            string last = words[words.Length - 1];
            if (Said.IsMatch(last))
                return true;
            // "Cemal'e delirmis diyorlar": said to Cemal, not done to them.
            bool isToFirst = words.Length == 2 && IsTo(words[0]);
            if (Verb.IsMatch(last) && !NoVerbs.Contains(last))
                return !isToFirst;
            return Names.Contains(words[0]) && last != "neler" && last != "seyler" && ((VerbOrNoun.IsMatch(last) && !words.Skip(1).Take(words.Length - 2).Any(IsTo))
                || NameAndNoun.IsMatch(string.Join(" ", words) + " "));
        }

        // Also words that only look like it, such as "para".
        private static bool IsTo(string word) => word.Length > 2 && (word.EndsWith("a") || word.EndsWith("e")) && !Names.Contains(word);

        private static readonly Regex Said = new Regex("^(diyolar|diyorlar|deniyor|deniliyor|derler)(mis|mus)?$", RegexOptions.CultureInvariant);

        /// <summary>The rumor alone; empty if there is nothing but "they say".</summary>
        public static string Without(string text)
        {
            while (true)
            {
                string simple = Simple(text);
                if (Nothing.IsMatch(simple))
                    return "";
                Match end = TurkishEnd.Match(simple);
                if (end.Success && !IsSentence(simple.Substring(0, end.Index)))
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
