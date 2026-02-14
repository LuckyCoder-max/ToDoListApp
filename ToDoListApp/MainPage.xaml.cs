using System.Collections.ObjectModel;

namespace ToDoListApp
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new ObservableCollection<TaskItem>();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;

            // sample
            Tasks.Add(new TaskItem { Text = "Finish project report" });
            Tasks.Add(new TaskItem { Text = "Buy groceries" });
        }

        private void OnAddTaskClicked(object? sender, EventArgs e)
        {
            var text = NewTaskEntry?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(text)) return;
            Tasks.Add(new TaskItem { Text = text });
            NewTaskEntry.Text = string.Empty;
        }

        private void OnClearCompletedClicked(object? sender, EventArgs e)
        {
            for (int i = Tasks.Count - 1; i >= 0; i--)
                if (Tasks[i].IsCompleted)
                    Tasks.RemoveAt(i);
        }

        private void OnDeleteTaskClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is TaskItem t)
            {
                if (Tasks.Contains(t)) Tasks.Remove(t);
            }
        }
    }

    public class TaskItem : System.ComponentModel.INotifyPropertyChanged
    {
        public string? Text { get; set; }
        public bool IsCompleted { get; set; }
        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    }
}
