namespace SimRacingSdk.DataManager.Shared.Catalog;

// An editor with a nested list (e.g. a track's layouts). Saving reloads the editor, so the page uses this
// to return to the nested item being edited instead of jumping to the first one.
public interface INestedListEditor
{
    int SelectedNestedIndex { get; set; }
}
