using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TodoSample.Data.Daos;
using TodoSample.Data.Models;

namespace TodoSample;

public sealed class TodosViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Todo> Todos { get; } = [];

    private readonly ITodoDao _todoDao;

    public TodosViewModel(ITodoDao todoDao)
    {
        _todoDao = todoDao;

        SaveCommand = new Command(async void () => await SaveAsync(), () => CanSave);
        CancelEditCommand = new Command(CancelEdit, () => IsEditing);

        EditCommand = new Command<Todo>(BeginEdit);
        DeleteCommand = new Command<Todo>(async void (t) => await DeleteAsync(t));
    }
    
    private Todo? _editingTodo;

    public string TitleText
    {
        get;
        set
        {
            if (Set(ref field, value))
            {
                OnPropertyChanged(nameof(CanSave));
                RaiseCanExecuteChanged();
            }
        }
    } = "";

    public string DescriptionText
    {
        get;
        set => Set(ref field, value);
    } = "";

    public bool IsEditing
    {
        get;
        private set
        {
            if (Set(ref field, value))
            {
                OnPropertyChanged(nameof(FormTitle));
                OnPropertyChanged(nameof(PrimaryButtonText));
                ((Command)CancelEditCommand).ChangeCanExecute();
            }
        }
    }

    public bool CanSave => !string.IsNullOrWhiteSpace(TitleText);

    public string FormTitle => IsEditing ? "Edit Todo" : "Add Todo";
    public string PrimaryButtonText => IsEditing ? "Update" : "Add";
    

    public ICommand SaveCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    

    public async Task LoadAsync()
    {
        var items = await _todoDao.GetAllAsync();

        Todos.Clear();
        foreach (var t in items)
            Todos.Add(t);
    }

    private async Task SaveAsync()
    {
        if (!CanSave) return;

        if (_editingTodo is null)
        {
            // ADD
            var todo = new Todo
            {
                Title = TitleText.Trim(),
                Description = DescriptionText?.Trim()
            };

            await _todoDao.Insert(todo);

            // If InsertAsync sets Id on entity, this will include it.
            Todos.Insert(0, todo);
        }
        else
        {
            // UPDATE
            _editingTodo.Title = TitleText.Trim();
            _editingTodo.Description = DescriptionText?.Trim();

            await _todoDao.Update(_editingTodo);

            // If Todo doesn't implement INotifyPropertyChanged, force refresh:
            var idx = Todos.IndexOf(_editingTodo);
            if (idx >= 0)
            {
                Todos.RemoveAt(idx);
                Todos.Insert(idx, _editingTodo);
            }
        }

        CancelEdit();
    }

    private void BeginEdit(Todo? todo)
    {
        if (todo is null) return;

        _editingTodo = todo;
        TitleText = todo.Title ?? "";
        DescriptionText = todo.Description ?? "";
        IsEditing = true;

        RaiseCanExecuteChanged();
    }

    private async Task DeleteAsync(Todo? todo)
    {
        if (todo is null) return;

        // if deleting the currently edited item
        if (ReferenceEquals(_editingTodo, todo))
            CancelEdit();

        await _todoDao.Delete(todo);

        Todos.Remove(todo);
    }

    private void CancelEdit()
    {
        _editingTodo = null;
        TitleText = "";
        DescriptionText = "";
        IsEditing = false;

        RaiseCanExecuteChanged();
    }

    private void RaiseCanExecuteChanged()
    {
        ((Command)SaveCommand).ChangeCanExecute();
        ((Command)CancelEditCommand).ChangeCanExecute();
    }
    

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(name);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
