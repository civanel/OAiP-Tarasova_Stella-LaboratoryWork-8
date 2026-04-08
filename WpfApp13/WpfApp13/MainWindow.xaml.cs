using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace WpfApp13
{
    public partial class MainWindow : Window
    {
        private LinkedList <string> deque = new LinkedList<string>();

        public MainWindow()
        {
            InitializeComponent();
            HistoryTextBox.Text = " Список друзей \r\n";
            HistoryTextBox.Text += "Доступные команды:\r\n";
            HistoryTextBox.Text += "add <name> - добавить обычного друга в конец\r\n";
            HistoryTextBox.Text += "vip <name> - добавить VIP-друга в начало\r\n";
            HistoryTextBox.Text += "pop-first - удалить первого друга из списка\r\n";
            HistoryTextBox.Text += "pop-last - удалить последнего дпуга из списка\r\n";
            HistoryTextBox.Text += "------------------------\r\n";
        }

        private void CommandTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string command = CommandTextBox.Text.Trim();
                CommandTextBox.Clear();
                ProcessCommand(command);
            }
        }

        private void ProcessCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
                return;

            HistoryTextBox.Text += $"> {command}\r\n";

            string[] parts = command.Split(' ');
            string cmd = parts[0].ToLower();

            switch (cmd)
            {

                case "add":
                    if (parts.Length > 1)
                    {
                        string name = parts[1];
                        deque.AddLast(name);
                        HistoryTextBox.Text += $"{name} встал(а) в конец\r\n";
                    }
                    else
                    {
                        HistoryTextBox.Text += "Ошибка: укажите имя\r\n";
                    }
                    break;

                case "vip":
                    if (parts.Length > 1)
                    {
                        string name = parts[1];
                        deque.AddFirst(name);
                        HistoryTextBox.Text += $"{name} встал(а) в начало\r\n";
                    }
                    else
                    {
                        HistoryTextBox.Text += "Ошибка: укажите имя\r\n";
                    }
                    break;

                case "pop-first":
                    if (deque.Count > 0)
                    {
                        string removed = deque.First.Value;
                        deque.RemoveFirst();
                        HistoryTextBox.Text += $"Удален первый: {removed}\r\n";
                    }
                    else
                    {
                        HistoryTextBox.Text += "Друзей нету(\r\n";
                    }
                    break;

                case "pop-last":
                    if (deque.Count > 0)
                    {
                        string removed = deque.Last.Value;
                        deque.RemoveLast();
                        HistoryTextBox.Text += $"Удален последний: {removed}\r\n";
                    }
                    else
                    {
                        HistoryTextBox.Text += "Друзей нету(\r\n";
                    }
                    break;

                default:
                    HistoryTextBox.Text += $"Неизвестная команда: {cmd}\r\n";
                    break;
            }

            LinkedListTextBox.ItemsSource = null;
            LinkedListTextBox.ItemsSource = deque.ToList();

            HistoryTextBox.ScrollToEnd();
        }
    }
}