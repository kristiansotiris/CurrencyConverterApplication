using System.Data;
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

namespace CurrencyConverterApplication
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            BindCurrency();
        }

        private void BindCurrency()
        {
            DataTable dbcurrency = new DataTable();
            dbcurrency.Columns.Add("Country");
            dbcurrency.Columns.Add("Currency");


            dbcurrency.Rows.Add("Select", 0);
            dbcurrency.Rows.Add("INR", 1);
            dbcurrency.Rows.Add("USD", 75);
            dbcurrency.Rows.Add("EUR", 85);
            dbcurrency.Rows.Add("SAR", 20);

            cmbFromCurrency.ItemsSource = dbcurrency.DefaultView;
            cmbFromCurrency.DisplayMemberPath = "Country";
            cmbFromCurrency.SelectedValue = "Currency";
            cmbFromCurrency.SelectedIndex = 0;

            cmbToCurrency.ItemsSource = dbcurrency.DefaultView;
            cmbToCurrency.DisplayMemberPath = "Country";
            cmbToCurrency.SelectedValue = "Currency";
            cmbToCurrency.SelectedIndex = 0;
        }

        private void btnSwap_Click(object sender, RoutedEventArgs e)
        {
            double ConvertedValue;

            if(txtCurrency.Text == null || txtCurrency.Text.Trim() == "")
            {
                MessageBox.Show("Amount of Currency is Required !", "No amount for currency", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCurrency.Focus();
                return;
            }

            else if(cmbFromCurrency.SelectedValue == null || cmbFromCurrency.SelectedIndex == 0)
            {
                MessageBox.Show("You Have to Select From Currency", "From Combo Box Not Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            else if(cmbToCurrency.SelectedValue == null || cmbToCurrency.SelectedIndex == 0)
            {
                MessageBox.Show("You Have to Select To Currenct");
                cmbToCurrency.Focus();
                return;
            }

            else if(cmbFromCurrency.Text == cmbToCurrency.Text)
            {
                MessageBox.Show("You Can't Pass The same Currency");
                return;
            }

            double amountEntered = double.Parse(txtCurrency.Text);
            DataRowView fromRow = (DataRowView)cmbFromCurrency.SelectedItem;
            DataRowView toRow = (DataRowView)cmbToCurrency.SelectedItem;

            double fromRate = double.Parse(fromRow["Currency"].ToString() ?? "");
            double toRate = double.Parse(toRow["Currency"].ToString() ?? "");

            ConvertedValue = fromRate * amountEntered / toRate ;

            if( ConvertedValue < 0 )
            {
                MessageBox.Show("Theres was an Error while Converting Text..");
            }

            lblResult.Content = ConvertedValue.ToString("N2");
        }

        private void txtCurrency_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextNumeric(e.Text);
        }

        private bool IsTextNumeric(string text)
        {
            foreach(char c in text)
            {
                if(!char.IsDigit(c) && c != '.')
                {
                    return false;
                }

            }
                return true;
        }
    }
}