using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCF_Valudation_1
{
    public partial class frmvaluation : Form
    {
        public frmvaluation()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           enterprise_value.ReadOnly = true;
            equity_value.ReadOnly = true;
            intrinsic_value.ReadOnly = true;
            reccomendation.ReadOnly = true;
        }

        private void pbcalc_Click(object sender, EventArgs e)
        {
            try
            {
                // Read values entered by the user
                decimal currentSharePrice =
                    decimal.Parse(currentprice.Text);

                decimal freeCashFlow =
                    decimal.Parse(freecashflow.Text);

                decimal growthRate =
                    decimal.Parse(growthrate.Text) / 100m;

                int forecastYears =
                    int.Parse(forecastyrs.Text);

                decimal waccRate =
                    decimal.Parse(wacc.Text) / 100m;

                decimal terminalGrowthRate =
                    decimal.Parse(terminalg.Text) / 100m;

                decimal numberOfShares =
                    decimal.Parse(sharesoutstanding.Text);

                decimal cashAmount =
                    decimal.Parse(cash.Text);

                decimal debtAmount =
                    decimal.Parse(debt.Text);

                // Validation
                if (freeCashFlow <= 0)
                {
                    MessageBox.Show(
                        "Free cash flow must be greater than zero.",
                        "Invalid Input",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (forecastYears <= 0)
                {
                    MessageBox.Show(
                        "Forecast years must be greater than zero.",
                        "Invalid Input",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (numberOfShares <= 0)
                {
                    MessageBox.Show(
                        "Shares outstanding must be greater than zero.",
                        "Invalid Input",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (waccRate <= terminalGrowthRate)
                {
                    MessageBox.Show(
                        "WACC must be higher than the terminal growth rate.",
                        "Invalid Input",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (waccRate <= 0)
                {
                    MessageBox.Show(
                        "WACC must be greater than zero.",
                        "Invalid Input",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Forecast cash flows
                decimal totalPresentValue = 0m;
                decimal forecastFCF = freeCashFlow;

                for (int year = 1; year <= forecastYears; year++)
                {
                    forecastFCF =
                        forecastFCF * (1m + growthRate);

                    decimal discountFactor =
                        (decimal)Math.Pow(
                            (double)(1m + waccRate),
                            year
                        );

                    decimal presentValue =
                        forecastFCF / discountFactor;

                    totalPresentValue += presentValue;
                }

                // Calculate terminal value
                decimal nextYearFCF =
                    forecastFCF *
                    (1m + terminalGrowthRate);

                decimal terminalValue =
                    nextYearFCF /
                    (waccRate - terminalGrowthRate);

                // Discount terminal value back to today
                decimal terminalDiscountFactor =
                    (decimal)Math.Pow(
                        (double)(1m + waccRate),
                        forecastYears
                    );

                decimal discountedTerminalValue =
                    terminalValue /
                    terminalDiscountFactor;

                // Calculate enterprise value
                decimal calculatedEnterpriseValue =
                    totalPresentValue +
                    discountedTerminalValue;

                // Calculate equity value
                decimal calculatedEquityValue =
                    calculatedEnterpriseValue +
                    cashAmount -
                    debtAmount;

                // Calculate value per share
                decimal calculatedIntrinsicValue =
                    calculatedEquityValue /
                    numberOfShares;

                // Display results
                enterprise_value.Text =
                    calculatedEnterpriseValue.ToString("N2");

                equity_value.Text =
                    calculatedEquityValue.ToString("N2");

                intrinsic_value.Text =
                    calculatedIntrinsicValue.ToString("N2");

                // Calculate recommendation
                decimal percentageDifference =
                    (calculatedIntrinsicValue -
                     currentSharePrice) /
                    currentSharePrice;

                if (percentageDifference >= 0.10m)
                {
                    reccomendation.Text =
                        "Potentially Undervalued";
                }
                else if (percentageDifference <= -0.10m)
                {
                    reccomendation.Text =
                        "Potentially Overvalued";
                }
                else
                {
                    reccomendation.Text =
                        "Near Fair Value";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Please enter valid numbers in every input box.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (OverflowException)
            {
                MessageBox.Show(
                    "One or more numbers are too large.",
                    "Number Too Large",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show(
                    "The calculation cannot divide by zero.",
                    "Calculation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            company.Text = "";
            currentprice.Text = "";
            freecashflow.Text = "";
            growthrate.Text = "";
            forecastyrs.Text = "";
            wacc.Text = "";
            terminalg.Text = "";
            sharesoutstanding.Text = "";
            cash.Text = "";
            debt.Text = "";

            enterprise_value.Text = "";
            equity_value.Text = "";
            intrinsic_value.Text = "";
            reccomendation.Text = "";
        }

        
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                // Create the file path
                string path =
     @"C:\Users\purir\source\repos\DCF Valudation 1\DCF Valudation 1\bin\Debug\valuations.txt";

                // Create one line of data
                string line =
     company.Text + "|" +
     currentprice.Text + "|" +
     freecashflow.Text + "|" +
     growthrate.Text + "|" +
     forecastyrs.Text + "|" +
     wacc.Text + "|" +
     terminalg.Text + "|" +
     sharesoutstanding.Text + "|" +
     cash.Text + "|" +
     debt.Text + "|" +
     enterprise_value.Text + "|" +
     equity_value.Text + "|" +
     intrinsic_value.Text + "|" +
     reccomendation.Text + "|" +
     DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                // Save the line
                File.AppendAllText(path, line + Environment.NewLine);

                MessageBox.Show(
                    "Valuation saved successfully!",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving valuation.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmmyvaluations newform = new frmmyvaluations();
            newform.Show();
        }
    }
}

