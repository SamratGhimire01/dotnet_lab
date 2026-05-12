using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MyNewApp.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    public void OnRegisterClick(object sender, RoutedEventArgs e)
    {
        var nameInput = this.FindControl<TextBox>("NameInput");
        var maleRad = this.FindControl<RadioButton>("MaleRad");
        var output = this.FindControl<TextBlock>("StatusOutput");

        string name = nameInput?.Text ?? "";
        bool isMale = maleRad?.IsChecked ?? false;

        if (string.IsNullOrWhiteSpace(name))
        {
            if (output != null) output.Text = "Please enter a name!";
            return;
        }

        string title = isMale ? "Mr." : "Ms.";
        if (output != null) output.Text = $"Hello {title} {name}";
    }
}
