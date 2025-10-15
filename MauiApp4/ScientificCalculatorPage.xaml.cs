using System;
using System.Globalization;

namespace MauiApp4;

public partial class ScientificCalculatorPage : ContentPage
{
    string currentEntry = "";  
    string operatorSymbol = "";  
    double firstNumber;  

    public ScientificCalculatorPage()
    {
        InitializeComponent();
    }

    void OnNumberClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        currentEntry += button.Text;
        OperationLabel.Text = currentEntry;
    }

    void OnOperatorClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out firstNumber))
        {
            operatorSymbol = button.Text;
            currentEntry = firstNumber.ToString(CultureInfo.CurrentCulture) + " " + operatorSymbol + " ";
        }
        else
        {
            // Eğer önceki giriş boşsa operatörü ekleme davranışı isteğe göre değiştirilebilir
            operatorSymbol = button.Text;
            currentEntry += " " + operatorSymbol + " ";
        }

        OperationLabel.Text = currentEntry;
    }

    void OnCalculateClicked(object sender, EventArgs e)
    {
        var parts = currentEntry.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 3
            && double.TryParse(parts[0], NumberStyles.Any, CultureInfo.CurrentCulture, out firstNumber)
            && double.TryParse(parts[2], NumberStyles.Any, CultureInfo.CurrentCulture, out double secondNumber))
        {
            try
            {
                double result = operatorSymbol switch
                {
                    "+" => firstNumber + secondNumber,
                    "-" => firstNumber - secondNumber,
                    "x" => firstNumber * secondNumber,
                    "÷" => secondNumber == 0 ? throw new DivideByZeroException() : firstNumber / secondNumber,
                    "^" => Math.Pow(firstNumber, secondNumber),
                    "mod" => firstNumber % secondNumber,
                    _ => 0
                };

                ResultLabel.Text = result.ToString(CultureInfo.CurrentCulture);
                currentEntry = result.ToString(CultureInfo.CurrentCulture);
            }
            catch (DivideByZeroException)
            {
                ResultLabel.Text = "0'a bölünemez!";
                currentEntry = "";
            }
        }
        else
        {
            ResultLabel.Text = "Hata: Geçersiz giriş!";
        }
    }

    void OnClearClicked(object sender, EventArgs e)
    {
        currentEntry = "";
        firstNumber = 0;
        operatorSymbol = "";
        OperationLabel.Text = "";
        ResultLabel.Text = "";
    }

    void OnPiClicked(object sender, EventArgs e)
    {
        currentEntry += Math.PI.ToString(CultureInfo.CurrentCulture);
        OperationLabel.Text = currentEntry;
    }

    void OnEClicked(object sender, EventArgs e)
    {
        currentEntry += Math.E.ToString(CultureInfo.CurrentCulture);
        OperationLabel.Text = currentEntry;
    }

    void OnTwoPowerClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double exponent))
        {
            double result = Math.Pow(2, exponent);
            ResultLabel.Text = result.ToString(CultureInfo.CurrentCulture);
            currentEntry = result.ToString(CultureInfo.CurrentCulture);
        }
        else
        {
            ResultLabel.Text = "Geçersiz giriş!";
        }
    }

    void OnAbsoluteValueClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number))
        {
            double result = Math.Abs(number);
            ResultLabel.Text = result.ToString(CultureInfo.CurrentCulture);
            currentEntry = result.ToString(CultureInfo.CurrentCulture);
        }
        else
        {
            ResultLabel.Text = "Geçersiz giriş!";
        }
    }

    void OnFactorialClicked(object sender, EventArgs e)
    {
        if (int.TryParse(currentEntry, NumberStyles.Integer, CultureInfo.CurrentCulture, out int number) && number >= 0)
        {
            long factorial = 1;
            for (int i = 1; i <= number; i++) factorial *= i;
            ResultLabel.Text = factorial.ToString(CultureInfo.CurrentCulture);
            currentEntry = ResultLabel.Text;
        }
        else
        {
            ResultLabel.Text = "Geçersiz giriş!";
        }
    }

    void OnOpenParenthesisClicked(object sender, EventArgs e)
    {
        currentEntry += "(";
        OperationLabel.Text = currentEntry;
    }

    void OnCloseParenthesisClicked(object sender, EventArgs e)
    {
        currentEntry += ")";
        OperationLabel.Text = currentEntry;
    }

    void OnSqrtClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number))
        {
            ResultLabel.Text = Math.Sqrt(number).ToString(CultureInfo.CurrentCulture);
            currentEntry = ResultLabel.Text;
        }
        else
        {
            ResultLabel.Text = "Geçersiz giriş!";
        }
    }

    void OnPowerClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out firstNumber))
        {
            operatorSymbol = "^";
            currentEntry = firstNumber.ToString(CultureInfo.CurrentCulture) + " " + operatorSymbol + " ";
            OperationLabel.Text = currentEntry;
        }
    }

    void OnExpClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number))
        {
            ResultLabel.Text = Math.Exp(number).ToString(CultureInfo.CurrentCulture);
            currentEntry = ResultLabel.Text;
        }
    }

    void OnSquareClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number))
        {
            double result = number * number;
            ResultLabel.Text = result.ToString(CultureInfo.CurrentCulture);
            currentEntry = result.ToString(CultureInfo.CurrentCulture);
        }
        else
        {
            ResultLabel.Text = "Hata: Geçersiz giriş!";
        }
    }

    void OnLnClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number) && number > 0)
        {
            ResultLabel.Text = Math.Log(number).ToString(CultureInfo.CurrentCulture);
            currentEntry = ResultLabel.Text;
        }
        else
        {
            ResultLabel.Text = "Geçersiz sayı!";
        }
    }

    void OnLogClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number) && number > 0)
        {
            ResultLabel.Text = Math.Log10(number).ToString(CultureInfo.CurrentCulture);
            currentEntry = ResultLabel.Text;
        }
        else
        {
            ResultLabel.Text = "Geçersiz sayı!";
        }
    }

    void OnDeleteClicked(object sender, EventArgs e)
    {
        if (currentEntry.Length > 0)
        {
            currentEntry = currentEntry.Substring(0, currentEntry.Length - 1);
            OperationLabel.Text = currentEntry;
        }
    }

    void OnPlusMinusClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number))
        {
            currentEntry = (-number).ToString(CultureInfo.CurrentCulture);
            ResultLabel.Text = currentEntry;
        }
    }

    void OnPowerOfTenClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double exponent))
        {
            double result = Math.Pow(10, exponent);
            ResultLabel.Text = result.ToString(CultureInfo.CurrentCulture);
            currentEntry = result.ToString(CultureInfo.CurrentCulture);
        }
        else
        {
            ResultLabel.Text = "Hata: Geçersiz giriş!";
        }
    }

    void OnInverseClicked(object sender, EventArgs e)
    {
        if (double.TryParse(currentEntry, NumberStyles.Any, CultureInfo.CurrentCulture, out double number) && number != 0)
        {
            currentEntry = (1 / number).ToString(CultureInfo.CurrentCulture);
            ResultLabel.Text = currentEntry;
        }
        else
        {
            ResultLabel.Text = "Hata: 0'a bölünemez!";
        }
    }

    void OnCommaClicked(object sender, EventArgs e)
    {
        var decimalSep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        if (!currentEntry.Contains(decimalSep))
        {
            currentEntry += decimalSep;
            ResultLabel.Text = currentEntry;
        }
    }

    double DegToRad(double angle) => angle * Math.PI / 180.0;
}
