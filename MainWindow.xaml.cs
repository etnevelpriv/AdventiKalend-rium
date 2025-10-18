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

namespace AdventiKalendárium
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int kovetkezoNap = 1;

        private List<string> ajandekok = new List<string>(){
       "egy csoki 🍫", "egy forró tea ☕", "egy mosoly 😊", "egy hópihe ❄️",
       "egy ölelés 🤗", "egy karácsonyi zene 🎶", "egy meleg pulcsi 🧶",
       "egy gyertyafény 🕯️", "egy finom süti 🍪", "egy séta a hóban 🚶‍♀️",
       "egy csillagfény ✨", "egy bögre forralt bor 🍷", "egy boldog emlék 💭",
       "egy karácsonyi mese 📖", "egy szaloncukor 🍬", "egy kis pihenés 😌",
       "egy új remény 💫", "egy meglepetés 🎁", "egy baráti üzenet 💌",
       "egy tábla csoki 🍫", "egy nevetés 😂", "egy dal 🎵", "egy ölelés 💖",
       "egy karácsonyi csoda 🌟"
        };

        private List<string> szinek = new List<string>()
        {
            "Red", "Green", "Blue", "Yellow", "Orange", "Purple", "Pink", "Cyan", "Magenta", "Lime", "Teal", "Lavender", "Brown", "Beige", "Maroon", "Olive", "Coral", "Navy", "Grey", "White", "Silver", "Gold"
        };

        public MainWindow()
        {
            InitializeComponent();
            KeszitsKalendariumot();
        }

        private void KeszitsKalendariumot()
        {
            int sorokSzama = 6;
            int oszlopokSzáma = 4;

            for (int i = 0; i < sorokSzama; i++)
            {
                mainGrid.RowDefinitions.Add(new RowDefinition());
            }
            for (int i = 0; i < oszlopokSzáma; i++)
            {
                mainGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            List<int>napok = Enumerable.Range(1,24).ToList(); //rendezett lista
            Random r = new Random();
            napok = napok.OrderBy(i => r.Next()).ToList();
            int index = 0;
            for (int i = 0; i < sorokSzama; i++)
            {
                for (int j = 0; j<oszlopokSzáma; j++)
                {
                    Random random = new Random();

                    var colorName = szinek[random.Next(szinek.Count)];
                    var color = (Color)ColorConverter.ConvertFromString(colorName);
                    var randomSzin = new SolidColorBrush(color);

                    Button btn = new Button();
                    btn.Content = napok[index];//napok[index].ToString();
                    btn.FontSize = 18;
                    btn.Margin = new Thickness(5);
                    btn.Background = randomSzin;
                    btn.Click += Button_Click;

                    Grid.SetRow(btn, i);
                    Grid.SetColumn(btn, j);
                    mainGrid.Children.Add(btn);
                    index++;

                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            int nap = int.Parse(b.Content.ToString());
            int napokszama = ajandekok.Count;

            if (nap == kovetkezoNap)
            {
                MessageBox.Show($"A mai napi ajándékod: {nap}", "Adventi ajándék", MessageBoxButton.OK, MessageBoxImage.Information);
                tb_info.Text = $"A mai napi ajándékod: {ajandekok[nap - 1]}";
                kovetkezoNap += 1;
            }

            else if (nap < kovetkezoNap)
            {
                MessageBox.Show("Ezt az ablakot már kinyitottad!", "Már kinyitva", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            else
            {
                MessageBox.Show("Még nem nyithatod ki ezt az ablakot!", "Várj még!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    } 
}