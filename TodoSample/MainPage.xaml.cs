

using System.Diagnostics;

namespace TodoSample;

public partial class MainPage : ContentPage
{
    private readonly TodosViewModel _vm;

    public MainPage(TodosViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        try
        {
            base.OnAppearing();
            await _vm.LoadAsync();
        }
        catch (Exception e)
        {
            Debug.Print("LOAD_TODOS: " + e.Message + "");
        }
    }
}