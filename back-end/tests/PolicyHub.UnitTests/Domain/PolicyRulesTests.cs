using back_end.src.PolicyHub.Domain.Enums;
using FluentAssertions;

namespace PolicyHub.UnitTests.Domain;

public class PolicyRulesTests
{
    [Theory]
    [InlineData(StatusTypeEnum.Draft, StatusTypeEnum.Active, true)]
    [InlineData(StatusTypeEnum.Draft, StatusTypeEnum.Cancelled, true)]
    [InlineData(StatusTypeEnum.Active, StatusTypeEnum.Cancelled, true)]
    [InlineData(StatusTypeEnum.Active, StatusTypeEnum.Expired, true)]
    [InlineData(StatusTypeEnum.Draft, StatusTypeEnum.Expired, false)]
    [InlineData(StatusTypeEnum.Draft, StatusTypeEnum.Draft, false)]
    [InlineData(StatusTypeEnum.Active, StatusTypeEnum.Active, false)]
    [InlineData(StatusTypeEnum.Active, StatusTypeEnum.Draft, false)]
    [InlineData(StatusTypeEnum.Cancelled, StatusTypeEnum.Active, false)]
    [InlineData(StatusTypeEnum.Cancelled, StatusTypeEnum.Draft, false)]
    [InlineData(StatusTypeEnum.Cancelled, StatusTypeEnum.Expired, false)]
    [InlineData(StatusTypeEnum.Expired, StatusTypeEnum.Active, false)]
    [InlineData(StatusTypeEnum.Expired, StatusTypeEnum.Cancelled, false)]
    [InlineData(StatusTypeEnum.Expired, StatusTypeEnum.Draft, false)]
    public void CanTransition_ShouldReturnExpected(StatusTypeEnum from, StatusTypeEnum to, bool expected)
    {
        PolicyRules.CanTransition(from, to).Should().Be(expected);
    }

    [Fact]
    public void AgeAt_BirthdayNotReachedYet_ShouldReturnAgeMinusOne()
    {
        var dob = new DateOnly(2000, 6, 15);
        var atDate = new DateOnly(2026, 6, 14);

        PolicyRules.AgeAt(dob, atDate).Should().Be(25);
    }

    [Fact]
    public void AgeAt_OnBirthday_ShouldReturnExactAge()
    {
        var dob = new DateOnly(2000, 6, 15);
        var atDate = new DateOnly(2026, 6, 15);

        PolicyRules.AgeAt(dob, atDate).Should().Be(26);
    }

    [Fact]
    public void AgeAt_BornOnFeb29_AtFeb28NonLeapYear_ShouldCountAsBirthdayPassed()
    {
        var dob = new DateOnly(2000, 2, 29);
        var atDate = new DateOnly(2025, 2, 28);

        PolicyRules.AgeAt(dob, atDate).Should().Be(25);
    }

    [Fact]
    public void AgeAt_BornOnFeb29_AtMar1NonLeapYear_ShouldBe25()
    {
        var dob = new DateOnly(2000, 2, 29);
        var atDate = new DateOnly(2025, 3, 1);

        PolicyRules.AgeAt(dob, atDate).Should().Be(25);
    }
}
