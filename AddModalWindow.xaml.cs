using OOP3.ViewModels;
namespace OOP3;

public partial class AddModalWindow : ContentPage
{
    public AddModalWindow(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}