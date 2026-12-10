using Laconiq.Input;
using Laconiq.UITK;
using UnityEngine.UIElements;

// The key rebinding panel (com.laconiq.input), the same in the main menu and in the pause: device tabs, one line per
// action with two keys, a reset per line and for all.
public sealed class ControlsScreen
{
    private readonly VisualElement _panel;
    private readonly Button _back;
    private readonly ScrollView _list;
    private readonly NavigationGrid _grid;
    private RebindView _view;

    public ControlsScreen(VisualElement panel, Button back)
    {
        _panel = panel;
        _back = back;
        _panel.AddToClassList("rebind");

        var tabs = new VisualElement();
        tabs.AddToClassList("rebind__tabs");
        tabs.Add(Tab(RebindView.KeyboardTabName, "Keyboard"));
        tabs.Add(Tab(RebindView.GamepadTabName, "Gamepad"));
        _panel.Add(tabs);

        _list = new ScrollView { name = RebindView.ListName };
        _list.AddToClassList("rebind__list");
        // Keeps the focused key in view while moving through the list
        _list.RegisterCallback<FocusInEvent>(focused =>
        {
            if (focused.target is VisualElement element) _list.ScrollTo(element);
        });
        _panel.Add(_list);

        var footer = new VisualElement();
        footer.AddToClassList("rebind__footer");
        var status = new Label { name = RebindView.StatusName };
        status.AddToClassList("rebind__status");
        footer.Add(status);
        var resetAll = new Button { name = RebindView.ResetAllName, text = "Reset all" };
        resetAll.AddToClassList("rebind__reset-all");
        footer.Add(resetAll);
        _panel.Add(footer);

        _grid = new NavigationGrid(_panel.parent ?? _panel).WrapRows();
    }

    public void Open()
    {
        _view = new RebindView(_panel, GameControls.Layout);
        _view.Rebuilt += Rebuild;
        Rebuild();
        UIFocus.FocusFirst(_list);
    }

    public void Close()
    {
        if (_view == null) return;
        _view.Rebuilt -= Rebuild;
        _view.Dispose();
        _view = null;
    }

    // The keys are new buttons after each change: the navigation reads them again
    private void Rebuild()
    {
        _grid.Clear();
        _grid.Row(_panel.Q<Button>(RebindView.KeyboardTabName), _panel.Q<Button>(RebindView.GamepadTabName));
        _list.Query(className: RebindView.RowClass).ForEach(row =>
        {
            Button[] buttons = row.Query<Button>().ToList().ToArray();
            if (buttons.Length > 0) _grid.Row(buttons);
        });
        _grid.Row(_panel.Q<Button>(RebindView.ResetAllName));
        _grid.Row(_back);
    }

    private static Button Tab(string name, string text)
    {
        var tab = new Button { name = name, text = text };
        tab.AddToClassList("rebind-tab");
        return tab;
    }
}
