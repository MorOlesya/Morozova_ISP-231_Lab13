using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HomeWork
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private int _index = 0;

        List<string> textList = new List<string>
        {
            "Если всё идёт гладко, значит, где-то ты пропустил знак „Осторожно\"",
            "Беда не в том, что наверху врут, а в том, что внизу верят",
            "На финансовой подушке высыпаешься лучше, чем на ортопедической"
        };



        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _index++;
            if (_index >= textList.Count)
                _index = 0;
            string text = textList[_index];
            SomeText.Content = text;

        }
    }
}