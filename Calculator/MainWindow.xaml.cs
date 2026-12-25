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

namespace Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                Equal_Click(sender, e);
                e.Handled = true;
            }
            else if(e.Key >= Key.D0 && e.Key <= Key.D9)
            {
                string number = e.Key.ToString().Replace("D","");
                AddToNumber(number);
                e.Handled = true;
            }
            else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
            {
                string number = e.Key.ToString().Replace("NumPad","");
                AddToNumber(number);
                e.Handled = true;
            }
            else if(e.Key==Key.Add || e.Key == Key.OemPlus)
            {
                Add_Operator("+");
                e.Handled = true;
            }
            else if (e.Key == Key.Subtract || e.Key == Key.OemMinus)
            {
                Add_Operator("-");
                e.Handled = true;
            }
            else if (e.Key == Key.Multiply)
            {
                Add_Operator("×");
                e.Handled = true;
            }
            else if (e.Key == Key.Divide || e.Key == Key.Oem2)
            {
                Add_Operator("÷");
                e.Handled = true;
            }
            else if(e.Key == Key.Back)
            {
                Back_Click(sender, e);
                e.Handled = true;
            }
            else if(e.Key==Key.C)
            {
                Clear_Click(sender, e);
                e.Handled = true;
            }
            else if(e.Key== Key.Decimal || e.Key == Key.OemPeriod)
            {
                Dot_Click(sender, e);
                e.Handled = true;
            }
        }
        string CurrentNumber = "";
        List<float> Numbers = new List<float>();
        List<string> Operators = new List<string>();
        Core core = new Core();
        private void AddToNumber(string s)
        {
            CurrentNumber += s;
            ResultBox.Text += s;
        }
        private void Number_Click(object sender, RoutedEventArgs e)
        {
            
            if(ResultBox.Text == "Error")
            {
                ResultBox.Text = string.Empty;
                Clean();
            }
            Button button = (Button)sender;
            string number = button.Content.ToString();
            AddToNumber(number);
        }
        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string op = button.Content.ToString();
            Add_Operator(op);
        }
        private void Add_Operator(string op)
        {
            var number = ConvertNumber(CurrentNumber);
            if (number == null)
                return;
            Numbers.Add(number.Value);
            Operators.Add(op);
            ResultBox.Text += op;
            CurrentNumber = "";
        }
        private void Dot_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(CurrentNumber))
            {
                AddToNumber("0.");
            }
            else if(!CurrentNumber.Contains("."))
            {
                AddToNumber(".");

            }
        }

        float? ConvertNumber(string value)
        {
            if(float.TryParse(value,out float result))
            {
                return result;
            }
            return null;
        }
       
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            CurrentNumber = "";
            ResultBox.Text = string.Empty;
            Numbers.Clear();
            Operators.Clear();
        }

        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            var number = ConvertNumber(CurrentNumber);
            if(number!= null)
            {
                Numbers.Add(number.Value);
                float? result = core.Calculate(Numbers, Operators);
                if (result != null)
                {
                    ResultBox.Text = result.ToString();
                    Clean(result.ToString());
                }
                else
                    ResultBox.Text = "Error";
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentNumber.Length > 0)
            {
                CurrentNumber = CurrentNumber.Substring(0, CurrentNumber.Length - 1);
                ResultBox.Text = ResultBox.Text.Substring(0, ResultBox.Text.Length - 1);
            }
            else if (Operators.Count > 0 && Numbers.Count > 0)
            {
                CurrentNumber = Numbers[Numbers.Count - 1].ToString();

                Numbers.RemoveAt(Numbers.Count - 1);
                Operators.RemoveAt(Operators.Count - 1);

                ResultBox.Text = ResultBox.Text.Substring(0, ResultBox.Text.Length - 1);
            }
        }
        private void Clean(string currentnumbervalue = "")
        {
            Numbers.Clear();
            Operators.Clear();
            CurrentNumber = currentnumbervalue;
        }
        private void Reverse_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentNumber))
                return;
        
           if(CurrentNumber.StartsWith("-"))
           {
                CurrentNumber = CurrentNumber.Substring(1);
           }

           else if(CurrentNumber.StartsWith("+"))
           {
                CurrentNumber = "+" + CurrentNumber.Substring(1);
           }
           else
           {
                CurrentNumber = "-" + CurrentNumber;
           }
            ResultBox.Text = CurrentNumber; 
        }

        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            float? result = ConvertNumber(CurrentNumber);
            if (result == null)
                return;
            result /= 100;
            CurrentNumber = result.ToString();
            ResultBox.Text = CurrentNumber;
        }
    }
}
