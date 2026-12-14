# Generic Menu System

A C# console-menu exercise that implements the same behavior using listener interfaces in one version and events and delegates in the other. Both support nested menus and actions.

The [demo program](Ex04.Menus.Test/Program.cs) runs both versions. Compare the [interface-based action](Ex04.Menus.Interfaces/ActionMenuItem.cs) with the [event-based action](Ex04.Menus.Events/ActionMenuItem.cs) to see how each dispatches a menu selection.
