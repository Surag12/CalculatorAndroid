namespace CalculatorAndroid;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private bool TryGetNumbers(out double first, out double second)
    {
        bool firstOk = double.TryParse(Number1Entry.Text, out first);
        bool secondOk = double.TryParse(Number2Entry.Text, out second);

        if (!firstOk || !secondOk)
        {
            MessageLabel.Text = "Please enter valid numbers in both boxes.";
            AnswerEntry.Text = "";
            return false;
        }

        MessageLabel.Text = "";
        return true;
    }

    private void Calculate(char operation)
    {
        if (!TryGetNumbers(out double first, out double second))
            return;

        double result;

        switch (operation)
        {
            case '+': result = first + second; break;
            case '-': result = first - second; break;
            case '*': result = first * second; break;
            case '/':
                if (second == 0)
                {
                    MessageLabel.Text = "Cannot divide by zero.";
                    AnswerEntry.Text = "";
                    return;
                }
                result = first / second;
                break;
            default: return;
        }

        AnswerEntry.Text = result.ToString("G");
    }

    private void OnAddClicked(object sender, EventArgs e) => Calculate('+');
    private void OnSubtractClicked(object sender, EventArgs e) => Calculate('-');
    private void OnMultiplyClicked(object sender, EventArgs e) => Calculate('*');
    private void OnDivideClicked(object sender, EventArgs e) => Calculate('/');

    private void OnClearClicked(object sender, EventArgs e)
    {
        Number1Entry.Text = "";
        Number2Entry.Text = "";
        AnswerEntry.Text = "";
        MessageLabel.Text = "";
    }
}
