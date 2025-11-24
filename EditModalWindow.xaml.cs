using OOP3.ViewModels;
namespace OOP3;

public partial class EditModalWindow : ContentPage
{
    public EditModalWindow(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}