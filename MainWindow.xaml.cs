using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TaskManager
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public int TotalTasks => Tasks.Count;
        public int ActiveTasks => Tasks.Count(t => !t.IsCompleted);
        public int CompletedTasks => Tasks.Count(t => t.IsCompleted);

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            Tasks.CollectionChanged += Tasks_CollectionChanged;
        }

        private void Tasks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (TaskItem item in e.NewItems)
                    item.PropertyChanged += TaskItem_PropertyChanged;
            }

            if (e.OldItems != null)
            {
                foreach (TaskItem item in e.OldItems)
                    item.PropertyChanged -= TaskItem_PropertyChanged;
            }

            OnCountsChanged();
        }

        private void TaskItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
                OnCountsChanged();
        }

        private void AddTask()
        {
            string text = NewTaskTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(text))
                return;

            Tasks.Add(new TaskItem
            {
                Text = text,
                IsCompleted = false,
                CreatedAt = DateTime.Now
            });

            NewTaskTextBox.Clear();
            NewTaskTextBox.Focus();
            OnCountsChanged();
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            AddTask();
        }

        private void NewTaskTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddTask();
                e.Handled = true;
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is TaskItem task)
            {
                Tasks.Remove(task);
                OnCountsChanged();
            }
        }

        private void OnCountsChanged()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(ActiveTasks));
            OnPropertyChanged(nameof(CompletedTasks));
        }

        private void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}