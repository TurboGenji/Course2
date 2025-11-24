using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace lab4_5.Controls
{
    public class NumericTextBox : TextBox
    {
        public static readonly DependencyProperty NumericValueProperty =
            DependencyProperty.Register(
                nameof(NumericValue),
                typeof(double),
                typeof(NumericTextBox),
                new FrameworkPropertyMetadata(
                    0.0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnNumericValueChanged,
                    CoerceNumericValue),
                ValidateNumericValue);

        public double NumericValue
        {
            get => (double)GetValue(NumericValueProperty);
            set => SetValue(NumericValueProperty, value);
        }

        private static bool ValidateNumericValue(object value)
        {
            if (value is double num)
            {
                return num >= 0;
            }
            return false;
        }

        private static object CoerceNumericValue(DependencyObject d, object baseValue)
        {
            if (baseValue is double num)
            {
                // Пример: округляем до 2 знаков после запятой
                return System.Math.Round(num, 2);
            }
            return 0.0;
        }

        private static void OnNumericValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is NumericTextBox textBox)
            {
                textBox.Text = e.NewValue.ToString();
            }
        }

        public NumericTextBox()
        {
            // Привязываем Text к NumericValue
            this.TextChanged += (s, e) =>
            {
                if (double.TryParse(this.Text, out double result))
                {
                    NumericValue = result;
                }
                else
                {
                    NumericValue = 0;
                }
            };
        }
    }
    public class IntegerTextBox : TextBox
    {
        public static readonly DependencyProperty IntValueProperty =
            DependencyProperty.Register(
                nameof(IntValue),
                typeof(int),
                typeof(IntegerTextBox),
                new FrameworkPropertyMetadata(
                    0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnIntValueChanged,
                    CoerceIntValue),
                ValidateIntValue);

        public int IntValue
        {
            get => (int)GetValue(IntValueProperty);
            set => SetValue(IntValueProperty, value);
        }

        private static bool ValidateIntValue(object value)
        {
            return value is int i && i >= 0;
        }

        private static object CoerceIntValue(DependencyObject d, object baseValue)
        {
            return (int)baseValue; 
        }

        private static void OnIntValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is IntegerTextBox textBox)
            {
                textBox.Text = e.NewValue.ToString();
            }
        }

        public IntegerTextBox()
        {
            this.TextChanged += (s, e) =>
            {
                if (int.TryParse(this.Text, out int result))
                {
                    IntValue = result;
                }
                else
                {
                    IntValue = 0;
                }
            };
        }
    }
}