namespace CP.Report.Domain.Shared.Consts
{
    public enum TypeRuleComponentEnum
    {
        // serial
        RandomNumber,
        RandomLetter,
        RandomNumberAndLetter,
        FixedString,
        MonthXX,
        MonthXAndXYZ,
        MonthXAndABC,
        YearYYYY,
        YearYY,

        // activation code
        MonthABC,
        YearABC,
    }

    public static class SerialProducerStatus
    {
        public const string New = "New";
        public const string Produced = "Produced";
        public const string Imported = "Imported";
    }
}
