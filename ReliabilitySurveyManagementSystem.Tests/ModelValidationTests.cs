using System.ComponentModel.DataAnnotations;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Tests;

public class ModelValidationTests
{
    // Run the same data-annotation validation used by MVC forms.
    private static List<ValidationResult> Validate(object value)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(value, new ValidationContext(value), results, true);
        return results;
    }

    [Fact]
    public void Customer_requires_name() => Assert.Contains(Validate(new Customer()), x => x.MemberNames.Contains(nameof(Customer.CustomerName)));

    [Fact]
    public void Survey_with_required_fields_is_valid()
    {
        var survey = new Survey { FacilityId = 1, UserId = 1, SurveyTitle = "Annual Reliability Survey", SurveyDate = DateTime.Today };
        Assert.Empty(Validate(survey));
    }

    [Fact]
    public void Finding_requires_description()
    {
        var finding = new Finding { SurveyId = 1, AssetId = 1, Severity = "High" };
        Assert.Contains(Validate(finding), x => x.MemberNames.Contains(nameof(Finding.FindingDescription)));
    }

    [Fact]
    public void Recommendation_defaults_to_open_status()
        => Assert.Equal("Open", new Recommendation().Status);
}
