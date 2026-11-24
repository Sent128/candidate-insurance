using back_end.src.PolicyHub.Domain.Enums;

public static class PolicyRules
{
    public static bool CanTransition(StatusTypeEnum from, StatusTypeEnum to) =>
        (from, to) switch
        {
            (StatusTypeEnum.Draft, StatusTypeEnum.Active) => true,
            (StatusTypeEnum.Draft, StatusTypeEnum.Cancelled) => true,
            (StatusTypeEnum.Active, StatusTypeEnum.Cancelled) => true,
            (StatusTypeEnum.Active, StatusTypeEnum.Expired) => true, // batch เท่านั้น
            _ => false
        };

    public static int AgeAt(DateOnly dob, DateOnly atDate)
    {
        var age = atDate.Year - dob.Year;
        if (atDate < dob.AddYears(age)) age--;
        return age;
    }
}