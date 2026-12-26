namespace Sanet.Quest.Runtime;

/// <summary>Optional presentation port invoked by a session.</summary>
public interface IQuestPresenter
{
    /// <summary>Presents a completed session command outcome.</summary>
    void Present(InteractionOutcome outcome);

    /// <summary>Presents one semantic event.</summary>
    void Present(QuestEvent questEvent);
}
