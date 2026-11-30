using System.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Teleprompter.ViewModels;
using Windows.UI.Core;

namespace Teleprompter.Views;

public sealed partial class MainPage : Page
{
    private MainViewModel _wiredViewModel;
    private SystemNavigationManager _navigation;

    public MainPage()
    {
        DataContextChanged += (_, _) => WireViewModel();

        Loaded += (_, _) =>
        {
            WireViewModel();
            WireSystemBack();
        };

        Unloaded += (_, _) =>
        {
            UnwireViewModel();
            UnwireSystemBack();
        };

        //Escape goes back to the editor; a key the focused control used never gets here
        KeyDown += OnKeyDown;

        this.InitializeComponent(); //Leave this line last
    }

    private MainViewModel ViewModel => DataContext as MainViewModel;

    private void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (!e.Handled && ViewModel?.HandleKey(e.Key) == true) { e.Handled = true; }
    }

    #region | Watching the view model |

    private void WireViewModel()
    {
        var viewModel = ViewModel;
        if (ReferenceEquals(viewModel, _wiredViewModel)) { return; }

        UnwireViewModel();
        if (viewModel == null) { return; }

        _wiredViewModel = viewModel;
        _wiredViewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void UnwireViewModel()
    {
        if (_wiredViewModel == null) { return; }

        _wiredViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        _wiredViewModel = null;
    }

    //Moving between the views moves the keyboard focus with them, so Escape and Tab keep working
    private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(MainViewModel.IsPrompting)) { return; }

        if (ViewModel?.IsPrompting == true) { Prompter.FocusBackButton(); }
        else { Editor.FocusScript(); }
    }

    #endregion

    #region | The system Back (Android's back button and gesture) |

    private void WireSystemBack()
    {
        if (_navigation != null) { return; }

        _navigation = SystemNavigationManager.GetForCurrentView();
        _navigation.BackRequested += OnBackRequested;
    }

    private void UnwireSystemBack()
    {
        if (_navigation == null) { return; }

        _navigation.BackRequested -= OnBackRequested;
        _navigation = null;
    }

    //In the prompter, Back returns to the editor; in the editor it is left to the system (which leaves the app)
    private void OnBackRequested(object sender, BackRequestedEventArgs e)
    {
        var back = ViewModel?.BackCommand;
        if (e.Handled || back == null || !back.CanExecute(null)) { return; }

        back.Execute(null);
        e.Handled = true;
    }

    #endregion
}
