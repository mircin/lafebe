namespace Lafebe.Demo;

/// <summary>
/// The card that the visitor opens by hand and fills in without a model. It belongs to one villager in one run of the
/// story and closes when either changes.
/// </summary>
public sealed class OwnCard
{
    private readonly StoryPlayer _player;
    private (string VillagerId, object Playthrough) _openedFor;

    public OwnCard(StoryPlayer player) => _player = player;

    /// <summary>What is on the card; null while it is closed.</summary>
    public RumorDraft? Draft { get; private set; }

    private (string, object) Now => (_player.SelectedId, _player.Playthrough);

    /// <summary>Opens an empty card, or closes the open one.</summary>
    public void Toggle()
    {
        Draft = Draft == null ? new RumorDraft() : null;
        _openedFor = Now;
    }

    public void Close() => Draft = null;

    /// <summary>Closes a card of another villager or run, or once something else was whispered today. To be called whenever the page is drawn.</summary>
    public void Refresh()
    {
        if (_openedFor != Now || (!_player.IsLookingBack && _player.Today.Whisper != null))
            Close();
    }

    /// <summary>The visitor confirms the card. False, and nothing happens, while something is missing.</summary>
    public bool Tell()
    {
        if (Draft?.Finish() is not { } rumor || !_player.CanWhisper)
            return false;
        _player.Whisper(rumor);
        Close();
        return true;
    }
}
