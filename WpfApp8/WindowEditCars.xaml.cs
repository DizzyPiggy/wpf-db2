using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp8
{
    /// <summary>
    /// Логика взаимодействия для WindowEditCars.xaml
    /// </summary>
    public partial class WindowEditCars : Window
    {
        private TictonicEntities context = new TictonicEntities();
        public Cars selected;

        public WindowEditCars()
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
                    var obj = context.Cars.First(x => x.ID == selected.ID);

                    obj.Brand = TextBox1.Text;
                    obj.Power_ = result;

                    context.SaveChanges();
                    this.DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Power принимает только натуральные числа!");
                }
            }
            else
            {
                MessageBox.Show("Значения не могут быть пустыми!");
            }
        }
    }
}
