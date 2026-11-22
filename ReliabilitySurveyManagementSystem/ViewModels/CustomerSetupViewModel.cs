using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.ViewModels;

public class CustomerSetupViewModel
{
    // This form submits one customer with multiple facilities and assets.
    public Customer Customer { get; set; } = new();
    public List<FacilitySetupViewModel> Facilities { get; set; } = [new FacilitySetupViewModel()];
}

public class FacilitySetupViewModel
{
    public Facility Facility { get; set; } = new();
    public List<Asset> Assets { get; set; } = [];
}
