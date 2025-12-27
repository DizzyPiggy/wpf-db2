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
    /// Логика взаимодействия для WindowEditUsers.xaml
    /// </summary>
    public partial class WindowEditUsers : Window
    {
        private TictonicEntities context = new TictonicEntities();
        public Users selected;

        public WindowEditUsers()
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
                var obj = context.Users.First(x => x.ID == selected.ID);

                obj.Name_ = TextBox1.Text;
                obj.Password_ = TextBox2.Text;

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
