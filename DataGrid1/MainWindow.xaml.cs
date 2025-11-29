
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace DataGrid1
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Student> Students { get; set; }
            = new ObservableCollection<Student>();

        public MainWindow()
        {
            InitializeComponent();
            MyDataGrid.ItemsSource = Students;
        }

        private void ReadFile_Click(object sender, RoutedEventArgs e)
        {
            // Вибір файлу
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Текстові файли|*.txt;*.csv|Усі файли|*.*";

            if (dialog.ShowDialog() == true)
            {
                Students.Clear();

                string[] lines = File.ReadAllLines(dialog.FileName);

                foreach (var line in lines)
                {
                    string[] parts = line.Split(';'); 

                    if (parts.Length == 3)
                    {
                        Students.Add(new Student
                        {
                            Id = int.Parse(parts[0]),
                            Name = parts[1],
                            Age = int.Parse(parts[2])
                        });
                    }
                }
            }
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
