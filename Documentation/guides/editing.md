# Editing and saving

Typed editors expose game fields through C# properties and operations. GFF remains
the underlying representation for many resources, while 2DA and TLK have their
own table/string workflows.

## A typical editing session

1. Read a resource into memory or extract a working copy.
2. Construct the matching editor with SDK game index `0` or `1`.
3. Supply the matching dialogue table or resource loader when the editor needs it.
4. Change typed properties and inspect validation errors.
5. Save to a deliberately chosen destination and reload that output to inspect it.

Editor families include creatures (`clsUTCEditor`), items (`clsUTIEditor`), doors
(`clsUTDEditor`), placeables (`clsUTPEditor`), triggers (`clsUTTEditor`), merchants
(`clsUTMEditor`), waypoints (`clsUTWEditor`) and sounds (`clsUTSEditor`). Their
constructors and save semantics differ; use the relevant reference entry.

Import editors from `Odyssey.Classes.Systems.Editor.<Subsystem>`. For dialogue
editing, use `Odyssey.Classes.Systems.Editor.Dialogue`; dialogue data types still
use `Odyssey.Classes.Systems.Dialogue`. Module-project options and XML settings
use `Odyssey.Classes.Systems.Editor.Modules`.

## File ownership

An editor constructed with a file path may remember that path and enter direct
editing mode. Calling `Save` can write back to the original file. `SaveAs` selects
another path but must not be assumed to refuse an existing destination. The
terminal's built-in save commands add their own overwrite protection; that policy
is not a universal SDK guarantee.

Stream constructor ownership is not yet consistently documented across all legacy
format classes. Where an overload's reference explicitly marks that gap, inspect
its implementation before sharing a stream with other readers. Byte-array input
is often simpler when the host needs clear file-handle ownership.

## Localized fields and tables

Names and descriptions may use embedded localized strings or references into
`dialog.tlk`. Load the TLK for the selected game and supply it to editors that
accept it. A numeric string reference alone does not contain the localized text.
2DA values can also be identifiers or sentinel values rather than display labels;
do not replace them with translated text without checking the field's meaning.

## Explore the workflow in the terminal

```text
editor new utw
editor set Tag MyWaypoint
editor set TemplateResRef my_waypoint
editor validate
help editor
sdk members Odyssey.Classes.Systems.Editor.Dialogue.clsDialogueEditor
sdk members Odyssey.Classes.Systems.Editor.Modules.ModuleEditorProjectSettings
```

These changes are in the terminal session until an explicit save command. Use
`sdk members clsUTWEditor` to inspect the API and `sdk examples Waypoint` to find
compiled workflows. The living examples include both in-memory edits and file
writing operations; read the selected example before invoking it.

## Validation limits

Validation expresses the checks implemented by that editor. It does not guarantee
that every mod combination, script, asset reference or game-engine rule is valid.
Some range, unit and null-handling contracts are still marked as undocumented in
the reference. Record confirmed constraints alongside the member when extending
an editor instead of relying solely on parameter names.
