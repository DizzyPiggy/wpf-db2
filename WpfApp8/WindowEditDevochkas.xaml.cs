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
using System.Windows.Shapes;

namespace WpfApp8
{
    /// <summary>
    /// Логика взаимодействия для WindowEditDevochkas.xaml
    /// </summary>
    public partial class WindowEditDevochkas : Window
    {
        private TictonicEntities context = new TictonicEntities();
        public Devochkas selected;

        public WindowEditDevochkas()
        {
            InitializeComponent();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (TextBox1.Text != "" && TextBox2.Text != "")
            {
                if (int.TryParse(TextBox2.Text, out int result) && result > 0)
                {
                    var obj = context.Devochkas.First(x => x.ID == selected.ID);

                    obj.Name_ = TextBox1.Text;
                    obj.Dad = (bool)CheckBox1.IsChecked;
                    obj.Age = result;

                    context.SaveChanges();
                    this.DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Age принимает только натуральные числа!");
                }
            }
            else
            {
                MessageBox.Show("Значения не могут быть пустыми!");
            }
        }
    }
}
