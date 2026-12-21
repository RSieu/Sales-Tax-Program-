using System;
using System.Collections.Generic;
using System.Text;

namespace r_sieunarine_SalesTaxPayments
{
    internal class RSSalesTaxPayment
    {
        // part 1
        public const string NEW_YORK = "New York";
        public const string NEW_JERSEY = "New Jersey";
        public const string CONNECTICUT = "Connecticut";
        public string State { get; set; } = NEW_YORK;

        public string Month { get; set; }
        public decimal MonthlyTotalSales { get; set; }

        // part 2
        public decimal TaxRate { get; set; }
        public decimal TotalPaymentToState { get; set; }
        public static decimal NewYorkTaxRate { get; set; }
        public static decimal NewJerseyTaxRate { get; set; }
        public static decimal ConnecticutTaxRate { get; set; }

        public RSSalesTaxPayment(string month, decimal monthlyTotalSales, string state)
        {
            Month = month;
            MonthlyTotalSales = monthlyTotalSales;
            State = state;
            CalculateTotalPayment();
        }

        public void CalculateTotalPayment()
        {
            switch (State)
            {
                case NEW_YORK:
                    TaxRate = NewYorkTaxRate;
                    break;
                case NEW_JERSEY:
                    TaxRate = NewJerseyTaxRate;
                    break;
                case CONNECTICUT:
                    TaxRate = ConnecticutTaxRate;
                    break;
                default:
                    TaxRate = 0;
                    break;
            }

            TotalPaymentToState = MonthlyTotalSales * TaxRate;
        }

        public override string ToString()
        {
            return "Month: " + Month + "\n" +
                   "State Name: " + State + "\n" +
                   "State Sales Tax Rate: " + TaxRate + "\n" +
                   "Total Sales: " + MonthlyTotalSales.ToString("C") + "\n" +
                   "Total Payment to State: " + TotalPaymentToState.ToString("C");
        }
    }
}