using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LolCLI_V3;

namespace LolWPF_V3;

public partial class MainWindow : Window
{
    private List<Hos> _allHeroes = [];
    private List<Hos> _shownHeroes = [];

    public MainWindow()
    {
        InitializeComponent();
        Opened += MainWindow_Opened;
    }

    private async void MainWindow_Opened(object? sender, EventArgs e)
    {
        try
        {
            var lines = File.ReadAllLines("champions2017_V3.txt");

            _allHeroes = lines
                .Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => new Hos(line))
                .ToList();

            CategoryComboBox.ItemsSource = _allHeroes
                .Select(h => h.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ShowHeroes(_allHeroes);
        }
        catch (Exception ex)
        {
            await ShowMessage("Hiba", ex.Message);
        }
    }

    private void ShowHeroes(List<Hos> heroes)
    {
        _shownHeroes = heroes;
        HeroesDataGrid.ItemsSource = _shownHeroes;
    }

    private void CategoryComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var category = CategoryComboBox.SelectedItem as string;

        if (string.IsNullOrWhiteSpace(category))
        {
            ShowHeroes(_allHeroes);
            return;
        }

        ShowHeroes(_allHeroes.Where(h => h.Category == category).ToList());
    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        CategoryComboBox.SelectedItem = null;
        ShowHeroes(_allHeroes);
    }

    private async void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var category = CategoryComboBox.SelectedItem as string;
            var fileName = string.IsNullOrWhiteSpace(category) ? "teljes.txt" : $"{category}.txt";

            using var writer = new StreamWriter(fileName);

            foreach (var hero in _shownHeroes)
            {
                writer.WriteLine($"{hero.Name};{hero.Armor.ToString(CultureInfo.InvariantCulture)}");
            }

            await ShowMessage("Mentés", "Sikeres mentés");
        }
        catch (Exception ex)
        {
            await ShowMessage("Hiba", ex.Message);
        }
    }

    private async System.Threading.Tasks.Task ShowMessage(string title, string message)
    {
        var messageWindow = new Window
        {
            Title = title,
            Width = 300,
            Height = 150
        };

        var okButton = new Button
        {
            Content = "OK"
        };

        okButton.Click += (_, _) => messageWindow.Close();

        messageWindow.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(10),
            Spacing = 10,
            Children =
            {
                new TextBlock { Text = message },
                okButton
            }
        };

        await messageWindow.ShowDialog(this);
    }
}