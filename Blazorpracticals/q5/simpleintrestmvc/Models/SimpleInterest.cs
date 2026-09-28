namespace Simpleintrestmvc.Models
{
    public class SimpleInterest
    {
        public double PrincipalAmount { get; set; }

        public double RateOfInterest { get; set; }

        public int NoOfYears { get; set; }

        public double SimpleInterestValue
        {
            get
            {
                return (PrincipalAmount * RateOfInterest * NoOfYears) / 100;
            }
        }

        public double TotalAmount
        {
            get
            {
                return PrincipalAmount + SimpleInterestValue;
            }
        }
    }
}