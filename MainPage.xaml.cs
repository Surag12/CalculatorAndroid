namespace CalculatorAndroid;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Read Number 1 and Number 2
    private bool TryGetNumbers(out double first, out double second)
    {
        bool firstOk = double.TryParse(Number1Entry.Text, out first);
        bool secondOk = double.TryParse(Number2Entry.Text, out second);

        if (!firstOk || !secondOk)
        {
            MessageLabel.Text = "Enter valid numbers in both boxes.";
            AnswerEntry.Text = "";
            return false;
        }

        MessageLabel.Text = "";
        return true;
    }

    // Read only Number 1
    private bool TryGetFirstNumber(out double number)
    {
        bool valid = double.TryParse(Number1Entry.Text, out number);

        if (!valid)
        {
            MessageLabel.Text = "Enter a valid Number 1.";
            AnswerEntry.Text = "";
            return false;
        }

        MessageLabel.Text = "";
        return true;
    }

    // Display the result
    private void ShowResult(double result)
    {
        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            MessageLabel.Text = "Invalid mathematical result.";
            AnswerEntry.Text = "";
            return;
        }

        AnswerEntry.Text = result.ToString("G");
        MessageLabel.Text = "";
    }

    // Basic calculations
    private void Calculate(char operation)
    {
        if (!TryGetNumbers(out double first, out double second))
            return;

        double result = 0;

        switch (operation)
        {
            case '+':
                result = first + second;
                break;

            case '-':
                result = first - second;
                break;

            case '*':
                result = first * second;
                break;

            case '/':
                if (second == 0)
                {
                    MessageLabel.Text = "Cannot divide by zero.";
                    AnswerEntry.Text = "";
                    return;
                }

                result = first / second;
                break;
        }

        ShowResult(result);
    }

    // Addition
    private void OnAddClicked(object sender, EventArgs e)
        => Calculate('+');

    // Subtraction
    private void OnSubtractClicked(object sender, EventArgs e)
        => Calculate('-');

    // Multiplication
    private void OnMultiplyClicked(object sender, EventArgs e)
        => Calculate('*');

    // Division
    private void OnDivideClicked(object sender, EventArgs e)
        => Calculate('/');

    // Percentage: Number 1% of Number 2
    private void OnPercentageClicked(object sender, EventArgs e)
    {
        if (!TryGetNumbers(out double first, out double second))
            return;

        ShowResult((first / 100) * second);
    }

    // Square
    private void OnSquareClicked(object sender, EventArgs e)
    {
        if (!TryGetFirstNumber(out double number))
            return;

        ShowResult(Math.Pow(number, 2));
    }

    // Square root
    private void OnSquareRootClicked(object sender, EventArgs e)
    {
        if (!TryGetFirstNumber(out double number))
            return;

        if (number < 0)
        {
            MessageLabel.Text = "Cannot calculate square root of a negative number.";
            AnswerEntry.Text = "";
            return;
        }

        ShowResult(Math.Sqrt(number));
    }

    // Convert degrees or use radians
    private double GetAngle(double number)
    {
        if (AngleModePicker.SelectedIndex == 0)
            return number * Math.PI / 180;

        return number;
    }

    // Sine
    private void OnSinClicked(object sender, EventArgs e)
    {
        if (!TryGetFirstNumber(out double number))
            return;

        ShowResult(Math.Sin(GetAngle(number)));
    }

    // Cosine
    private void OnCosClicked(object sender, EventArgs e)
    {
        if (!TryGetFirstNumber(out double number))
            return;

        ShowResult(Math.Cos(GetAngle(number)));
    }

    // Tangent
    private void OnTanClicked(object sender, EventArgs e)
    {
        if (!TryGetFirstNumber(out double number))
            return;

        double angle = GetAngle(number);

        if (Math.Abs(Math.Cos(angle)) < 0.0000000001)
        {
            MessageLabel.Text = "Tangent is undefined for this angle.";
            AnswerEntry.Text = "";
            return;
        }

        ShowResult(Math.Tan(angle));
    }

    // Clear all fields
    private void OnClearClicked(object sender, EventArgs e)
    {
        Number1Entry.Text = "";
        Number2Entry.Text = "";
        AnswerEntry.Text = "";
        MessageLabel.Text = "";
    }
}
