
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ScientificCalculator
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<HistoryItem> _history =
            new ObservableCollection<HistoryItem>();

        private bool _isResultDisplayed = false;
        private bool _isHistoryVisible = true;
        private bool _isDarkTheme = true;

        public MainWindow()
        {
            InitializeComponent();
            HistoryList.ItemsSource = _history;
        }

        // CALCULATOR INPUT

        private void Input_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            string value = button.Tag?.ToString() ?? "";

            if (string.IsNullOrEmpty(value))
                return;

            if (_isResultDisplayed)
            {
                if (char.IsDigit(value[0]) || value == "." ||
                    value == "pi" || value == "e" || value == "(")
                {
                    ExpressionBox.Text = "";
                }

                _isResultDisplayed = false;
            }

            if (ExpressionBox.Text == "0")
                ExpressionBox.Text = "";

            ExpressionBox.Text += value;
            ResultText.Text = "0";
        }

        private void Function_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            string value = button.Tag?.ToString() ?? "";

            if (string.IsNullOrEmpty(value))
                return;

            if (_isResultDisplayed)
            {
                string previousResult = ResultText.Text;

                if (value == "1/(")
                    ExpressionBox.Text = "1/(" + previousResult + ")";
                else
                    ExpressionBox.Text = value + previousResult + ")";

                _isResultDisplayed = false;
                ResultText.Text = "0";
                return;
            }

            if (ExpressionBox.Text == "0")
                ExpressionBox.Text = "";

            ExpressionBox.Text += value;
            ResultText.Text = "0";
        }

        // CLEAR AND BACKSPACE

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ExpressionBox.Text = "0";
            ResultText.Text = "0";
            _isResultDisplayed = false;
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (_isResultDisplayed)
            {
                Clear_Click(sender, e);
                return;
            }

            string expression = ExpressionBox.Text;

            if (string.IsNullOrEmpty(expression) || expression.Length <= 1)
            {
                ExpressionBox.Text = "0";
            }
            else
            {
                ExpressionBox.Text = expression.Substring(
                    0, expression.Length - 1);
            }

            ResultText.Text = "0";
        }

        // CALCULATE RESULT

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            CalculateExpression();
        }

        private void CalculateExpression()
        {
            string expression = ExpressionBox.Text;

            if (string.IsNullOrWhiteSpace(expression) || expression == "0")
                return;

            try
            {
                CalculatorParser parser = new CalculatorParser(expression);
                double result = parser.Parse();

                if (double.IsNaN(result) || double.IsInfinity(result))
                    throw new Exception("Invalid calculation.");

                string formattedResult = result.ToString(
                    "G15", CultureInfo.InvariantCulture);

                ResultText.Text = formattedResult;

                _history.Insert(0, new HistoryItem
                {
                    Expression = expression,
                    Result = formattedResult
                });

                HistoryList.SelectedIndex = -1;
                _isResultDisplayed = true;
            }
            catch
            {
                ResultText.Text = "Error";
                _isResultDisplayed = false;
            }
        }

        // HISTORY PANEL

        private void History_Toggle_Click(object sender, RoutedEventArgs e)
        {
            _isHistoryVisible = !_isHistoryVisible;

            if (_isHistoryVisible)
            {
                HistoryPanel.Visibility = Visibility.Visible;
                HistoryColumn.Width = new GridLength(300);
                MainCalculatorPanel.Margin = new Thickness(0, 0, 16, 0);
            }
            else
            {
                HistoryPanel.Visibility = Visibility.Collapsed;
                HistoryColumn.Width = new GridLength(0);
                MainCalculatorPanel.Margin = new Thickness(0);
            }
        }

        private void ClearHistory_Click(object sender, RoutedEventArgs e)
        {
            _history.Clear();
            HistoryList.SelectedIndex = -1;
        }

        private void HistoryList_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (HistoryList.SelectedItem is HistoryItem item)
            {
                ExpressionBox.Text = item.Expression;
                ResultText.Text = item.Result;
                _isResultDisplayed = true;
                HistoryList.SelectedIndex = -1;
            }
        }

        // THEME SWITCHING

        private void Theme_Click(object sender, RoutedEventArgs e)
        {
            _isDarkTheme = !_isDarkTheme;

            if (_isDarkTheme)
            {
                SetBrush("WindowBackground", "#10131C");
                SetBrush("PanelBackground", "#1A2030");
                SetBrush("DisplayBackground", "#111827");
                SetBrush("ForegroundBrush", "#F4F6FC");
                SetBrush("MutedBrush", "#9AA5B8");
                SetBrush("ButtonBackground", "#252D40");
                SetBrush("FunctionBackground", "#303B54");
                SetBrush("ButtonHover", "#3B4967");
                SetBrush("BorderBrush", "#344057");
                SetBrush("AccentBrush", "#6C8CFF");
                SetBrush("AccentForeground", "#FFFFFF");
            }
            else
            {
                SetBrush("WindowBackground", "#E9EDF5");
                SetBrush("PanelBackground", "#FFFFFF");
                SetBrush("DisplayBackground", "#F5F7FC");
                SetBrush("ForegroundBrush", "#20283A");
                SetBrush("MutedBrush", "#737F95");
                SetBrush("ButtonBackground", "#F0F3FA");
                SetBrush("FunctionBackground", "#E2E9F8");
                SetBrush("ButtonHover", "#D5DFF2");
                SetBrush("BorderBrush", "#D5DCE9");
                SetBrush("AccentBrush", "#4169E1");
                SetBrush("AccentForeground", "#FFFFFF");
            }
        }

        private void SetBrush(string resourceName, string color)
        {
            Application.Current.Resources[resourceName] =
                new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString(color));
        }

        // ABOUT WINDOW

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Scientific Calculator\n\n" +
                "Version: 1.0.0\n" +
                "Release: Stable Release\n\n" +
                "A scientific calculator for Windows.\n\n" +
                "Features:\n" +
                "• Basic arithmetic operations\n" +
                "• Scientific calculations\n" +
                "• Trigonometric functions\n" +
                "• Logarithms and square roots\n" +
                "• Calculation history\n" +
                "• Dark and light themes\n\n" +
                "Developed by: Ali Imran Khan\n" +
                "Technology: C# / .NET 11 WPF\n\n" +
                "Copyright © 2026 Ali Imran Khan",
                "About Scientific Calculator",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // KEYBOARD SUPPORT

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CalculateExpression();
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Escape)
            {
                Clear_Click(this, new RoutedEventArgs());
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Back)
            {
                Backspace_Click(this, new RoutedEventArgs());
                e.Handled = true;
                return;
            }

            string? value = null;

            switch (e.Key)
            {
                case Key.D0:
                case Key.NumPad0: value = "0"; break;
                case Key.D1:
                case Key.NumPad1: value = "1"; break;
                case Key.D2:
                case Key.NumPad2: value = "2"; break;
                case Key.D3:
                case Key.NumPad3: value = "3"; break;
                case Key.D4:
                case Key.NumPad4: value = "4"; break;
                case Key.D5:
                case Key.NumPad5: value = "5"; break;
                case Key.D6:
                case Key.NumPad6: value = "6"; break;
                case Key.D7:
                case Key.NumPad7: value = "7"; break;
                case Key.D8:
                case Key.NumPad8: value = "8"; break;
                case Key.D9:
                case Key.NumPad9: value = "9"; break;
                case Key.Add: value = "+"; break;
                case Key.Subtract: value = "-"; break;
                case Key.Multiply: value = "*"; break;
                case Key.Divide: value = "/"; break;
                case Key.Decimal:
                case Key.OemPeriod: value = "."; break;
            }

            if (!string.IsNullOrEmpty(value))
            {
                if (_isResultDisplayed)
                {
                    if (char.IsDigit(value[0]) || value == ".")
                        ExpressionBox.Text = "";

                    _isResultDisplayed = false;
                }

                if (ExpressionBox.Text == "0")
                    ExpressionBox.Text = "";

                ExpressionBox.Text += value;
                ResultText.Text = "0";
                e.Handled = true;
            }
        }

        // MENU BUTTON
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.ContextMenu != null)
            {
                button.ContextMenu.PlacementTarget = button;
                button.ContextMenu.IsOpen = true;
            }
        }
    }

    // HISTORY ITEM MODEL

    public class HistoryItem
    {
        public string Expression { get; set; } = "";
        public string Result { get; set; } = "";
    }

    // SCIENTIFIC EXPRESSION PARSER

    public class CalculatorParser
    {
        private readonly string _text;
        private int _position;

        public CalculatorParser(string expression)
        {
            _text = expression.Replace("π", "pi")
                              .Replace("×", "*")
                              .Replace("÷", "/")
                              .Replace("−", "-");

            _position = 0;
        }

        public double Parse()
        {
            double result = ParseExpression();
            SkipSpaces();

            if (_position < _text.Length)
                throw new Exception("Unexpected character.");

            return result;
        }

        private double ParseExpression()
        {
            double value = ParseTerm();

            while (true)
            {
                SkipSpaces();

                if (Match('+'))
                    value += ParseTerm();
                else if (Match('-'))
                    value -= ParseTerm();
                else
                    break;
            }

            return value;
        }

        private double ParseTerm()
        {
            double value = ParseUnary();

            while (true)
            {
                SkipSpaces();

                if (Match('*'))
                    value *= ParseUnary();
                else if (Match('/'))
                {
                    double divisor = ParseUnary();

                    if (divisor == 0)
                        throw new DivideByZeroException();

                    value /= divisor;
                }
                else
                    break;
            }

            return value;
        }

        private double ParseUnary()
        {
            SkipSpaces();

            if (Match('+'))
                return ParseUnary();

            if (Match('-'))
                return -ParseUnary();

            return ParsePower();
        }

        private double ParsePower()
        {
            double value = ParsePostfix();
            SkipSpaces();

            if (Match('^'))
            {
                double exponent = ParseUnary();
                value = Math.Pow(value, exponent);
            }

            return value;
        }

        private double ParsePostfix()
        {
            double value = ParsePrimary();

            while (true)
            {
                SkipSpaces();

                if (Match('%'))
                    value /= 100.0;
                else if (Match('!'))
                    value = Factorial(value);
                else
                    break;
            }

            return value;
        }

        private double ParsePrimary()
        {
            SkipSpaces();

            if (Match('('))
            {
                double value = ParseExpression();
                SkipSpaces();

                if (!Match(')'))
                    throw new Exception("Missing closing bracket.");

                return value;
            }

            if (_position >= _text.Length)
                throw new Exception("Unexpected end of expression.");

            if (char.IsDigit(_text[_position]) || _text[_position] == '.')
                return ParseNumber();

            if (char.IsLetter(_text[_position]))
            {
                string name = ParseIdentifier().ToLowerInvariant();

                if (name == "pi")
                    return Math.PI;

                if (name == "e")
                    return Math.E;

                SkipSpaces();

                if (!Match('('))
                    throw new Exception("Function requires parentheses.");

                double argument = ParseExpression();
                SkipSpaces();

                if (!Match(')'))
                    throw new Exception("Missing closing bracket.");

                return ApplyFunction(name, argument);
            }

            throw new Exception("Invalid expression.");
        }

        private double ParseNumber()
        {
            int start = _position;
            bool hasDecimal = false;

            while (_position < _text.Length)
            {
                char c = _text[_position];

                if (char.IsDigit(c))
                    _position++;
                else if (c == '.' && !hasDecimal)
                {
                    hasDecimal = true;
                    _position++;
                }
                else
                    break;
            }

            string number = _text.Substring(start, _position - start);

            if (!double.TryParse(number, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double result))
                throw new Exception("Invalid number.");

            return result;
        }

        private string ParseIdentifier()
        {
            int start = _position;

            while (_position < _text.Length &&
                   char.IsLetter(_text[_position]))
                _position++;

            return _text.Substring(start, _position - start);
        }

        private double ApplyFunction(string name, double value)
        {
            switch (name)
            {
                case "sin": return Math.Sin(DegreesToRadians(value));
                case "cos": return Math.Cos(DegreesToRadians(value));
                case "tan": return Math.Tan(DegreesToRadians(value));
                case "asin": return RadiansToDegrees(Math.Asin(value));
                case "acos": return RadiansToDegrees(Math.Acos(value));
                case "atan": return RadiansToDegrees(Math.Atan(value));
                case "sqrt": return Math.Sqrt(value);
                case "ln": return Math.Log(value);
                case "log": return Math.Log10(value);

                default:
                    throw new Exception("Unknown function.");
            }
        }

        private double Factorial(double value)
        {
            if (value < 0 || value != Math.Floor(value) || value > 170)
                throw new Exception("Invalid factorial.");

            double result = 1;

            for (int i = 2; i <= (int)value; i++)
                result *= i;

            return result;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        private double RadiansToDegrees(double radians)
        {
            return radians * 180.0 / Math.PI;
        }

        private bool Match(char expected)
        {
            if (_position < _text.Length &&
                _text[_position] == expected)
            {
                _position++;
                return true;
            }

            return false;
        }

        private void SkipSpaces()
        {
            while (_position < _text.Length &&
                   char.IsWhiteSpace(_text[_position]))
            {
                _position++;
            }
        }
    }
}
