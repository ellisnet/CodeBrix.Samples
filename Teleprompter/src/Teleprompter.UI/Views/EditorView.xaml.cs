using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Teleprompter.Views;

/// <summary>The first view: the large text box the script is pasted into, any directive problems, and Start.</summary>
public sealed partial class EditorView : UserControl
{
    public EditorView()
    {
        this.InitializeComponent(); //Leave this line last
    }

    /// <summary>Puts the keyboard focus back in the text box (on returning from the prompter).</summary>
    public void FocusScript() => ScriptBox.Focus(FocusState.Programmatic);
}
