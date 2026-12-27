using GameCont.Plugins;

namespace GameCont.Plugin.Search;

public sealed class SearchPlugin : IGameFilter
{
    public FilterPlacement Placement => FilterPlacement.Header;
    public IGameFilterControl Create(IGameFilterHost host) => new SearchControl(host);
}
