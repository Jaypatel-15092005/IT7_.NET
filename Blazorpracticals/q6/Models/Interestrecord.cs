namespace q6.Models
{
    public class Interestrecord
    {
        public double PrincipalAmount { get; set; }
        public double RateOfInterest { get; set; }
        public double NoOfYears { get; set; }
        public double InterestAmount { get; set; }

        public double TotalAmount => PrincipalAmount + InterestAmount;
    }
}
