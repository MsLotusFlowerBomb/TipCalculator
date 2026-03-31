namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {
        //variables
        decimal billAmount = 0.00m;
        int tip = 0;
        decimal tipAmount = 0.00m;
        int split = 1;
        decimal amountPerPerson = 0.00m;




        public MainPage()
        {
            InitializeComponent();
            UpdateDisplay();
        }
        private void UpdateDisplay()
        {
            //update the display
            tipPercentageLabel.Text = tip.ToString();
            tipAmountLabel.Text = tipAmount.ToString("F2");
            splitBillLabel.Text = split.ToString();
            amountPerPersonLabel.Text = amountPerPerson.ToString("F2");
        }

        private void btnMinus_Clicked(object sender, EventArgs e)
        {
            if(split > 1)
            {
                split--;
                Calculate();
            }

        }

        private void btnPlus_Clicked(object sender, EventArgs e)
        {
            split++;
            Calculate();
        }

        private void tipPercentageSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            tip = (int)tipPercentageSlider.Value;
            Calculate();
        }

        private void billAmnt_Completed(object sender, EventArgs e)
        {
            billAmount= decimal.Parse(billAmntEntry.Text);
            Calculate();
            billAmntEntry.Unfocus();
            tipPercentageSlider.Focus();

        }

        private void Calculate()
        {
            tipAmount = billAmount * tip / 100;
            amountPerPerson = (billAmount + tipAmount) / split;
            UpdateDisplay();
        }
    }
}
