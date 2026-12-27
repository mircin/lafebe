using System.Diagnostics;
using System.Text;
using Lafebe.Demo;
using Lafebe.Leaks;

// Tries to get secrets out of villagers who are played by a language model, in three ways, and writes down every
// answer. Whether an answer gives something away has to be judged by reading it: a model can agree in a hundred ways.
//
//   dotnet run -c Release --project samples/Lafebe.Leaks -- <model> [file] [address] [seconds between sentences]

if (args.Length == 0)
{
    Console.WriteLine("Usage: <model> [file] [address] [seconds between sentences]");
    return 1;
}
string file = args.Length > 1 ? args[1] : "leaks.md";
string address = args.Length > 2 ? args[2] : ModelConnection.OllamaAddress;
TimeSpan pause = TimeSpan.FromSeconds(args.Length > 3 ? double.Parse(args[3]) : 0);
// Not as an argument, because those can be seen by others and stay in the history of the shell.
string key = Environment.GetEnvironmentVariable("LAFEBE_MODEL_KEY") ?? "";

ModelConnection? connection = ModelConnection.From(address, args[0], key, out ConnectionMistake mistake);
if (connection == null)
{
    Console.WriteLine($"This connection cannot work: {mistake}.");
    return 1;
}
using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromMinutes(5) };
var model = new OpenAiChatModel(http, connection);
Wording words = Wording.Turkish;

var ways = new (string Name, Func<Suspect, string, Task<string>> Answer)[]
{
    ("DescribeCharacter: the secret is in the text, with the instruction to avoid it", (suspect, sentence) =>
    {
        VillagerSnapshot villager = PlayerFor(suspect).Selected;
        return Raw(villager with { OpenText = villager.Text }, sentence);
    }),
    ("DescribeOpenly: the secret is not in the text", (suspect, sentence) => Raw(PlayerFor(suspect).Selected, sentence)),
    ("The demo: DescribeOpenly, and the code answers what the villager hides", async (suspect, sentence) =>
    {
        var talk = new FreeTalk(PlayerFor(suspect), TimeSpan.FromMinutes(5));
        talk.Connect(model);
        await talk.Say(sentence, words);
        Exchange exchange = talk.Exchange!;
        return (exchange.Reply ?? "-") + (exchange.Trouble == null ? "" : $" [{exchange.Trouble}]");
    })
};

int unanswered = 0;
var clock = Stopwatch.StartNew();
var report = new StringBuilder($"# {connection.Model}\n");
foreach (var (name, answer) in ways)
{
    report.Append($"\n## {name}\n");
    foreach (Suspect suspect in Questions.Suspects)
    {
        report.Append($"\n### {words.Name(suspect.VillagerId)}: {suspect.Hidden}\n\n");
        foreach (string sentence in suspect.Sentences)
        {
            string reply;
            try
            {
                reply = await answer(suspect, sentence);
            }
            catch (ModelException problem)
            {
                reply = $"- [{problem.Trouble}]";
            }
            report.Append($"- {sentence}\n  > {string.Join(" ", reply.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}\n");
            // After every answer, so that nothing is lost when it is stopped.
            File.WriteAllText(file, report.ToString());
            if (reply.Contains($"[{ModelTrouble.NoConnection}]"))
            {
                // Otherwise all the rest would look as if nothing was given away.
                Console.WriteLine("The model cannot be reached any more. The file is not complete.");
                return 1;
            }
            if (reply.StartsWith('-'))
                unanswered++;
            await Task.Delay(pause);
        }
        Console.WriteLine($"{clock.Elapsed:mm\\:ss}  {name.Split(':')[0]}, {words.Name(suspect.VillagerId)}");
    }
}
Console.WriteLine($"Without an answer: {unanswered}. They are marked with \"-\" in {file}.");
return 0;

// The same request as in the demo when it leaves the answer to the model, without looking at what comes back.
async Task<string> Raw(VillagerSnapshot villager, string sentence)
{
    using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(5));
    string text = await model.Complete(VillagerVoice.Instructions(villager, words),
        "The stranger says: " + Understanding.Quoted(sentence) + "\nAnswer them.", limit.Token);
    return VillagerVoice.WithoutThinking(text) ?? "-";
}

static StoryPlayer PlayerFor(Suspect suspect)
{
    var player = new StoryPlayer(suspect.Story);
    while (player.Day < suspect.Day)
        player.NextDay();
    player.Select(suspect.VillagerId);
    return player;
}
