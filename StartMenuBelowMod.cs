using System;
using Triforge.Api;

namespace StartMenuBelow;

/// <summary>The menu the game opens with Start, always there on the lower screen (the panel's third page).</summary>
public sealed class StartMenuBelowMod : Mod
{
    public override string Id => "StartMenuBelow";
    public override string Name => "Start menu on the lower screen";
    public override Version Version => new(1, 0, 0);
    public override string Author => "Krystovirus";
    public override string Description =>
        "The menu the game opens with Start, always there on the lower screen of a console with two (or under the game on a phone held upright): "
        + "the items, what Link can do, the pendants or the crystals, his equipment, the pieces of heart, and in a dungeon its map, compass and big key. "
        + "Touch an item to put it on Y, without stopping the game. "
        + "On the lower screen, touch the third tab, then choose \"Start menu\". In English and in Russian.";

    public override void LoadServer(ModServer server) { }

    public override void Load(ModContext context)
    {
        Words.Choose();
        context.AddMenu(Words.Menu, () => (ModHdScreen)new StartScreen());
    }
}
