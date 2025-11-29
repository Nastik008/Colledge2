using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Colledge
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        pages.GroupPage groupPage = new pages.GroupPage();
        pages.StudentPage studentPage = new pages.StudentPage();
        private void Students_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(studentPage);
        }

        private void Groups_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(groupPage);
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            window.SettinsWindow settingsWindows = new window.SettinsWindow();
            settingsWindows.Show();
        }
    }
}
