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
    /// Логика взаимодействия для WindowEditPhones.xaml
    /// </summary>
    public partial class WindowEditPhones : Window
    {
        private TictonicEntities context = new TictonicEntities();
        public Phones selected;

        public WindowEditPhones()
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
                var obj = context.Phones.First(x => x.ID == selected.ID);

                obj.Brand = TextBox1.Text;
                obj.Model = TextBox2.Text;

                context.SaveChanges();
                this.DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Значения не могут быть пустыми!");
            }
        }
    }
}
