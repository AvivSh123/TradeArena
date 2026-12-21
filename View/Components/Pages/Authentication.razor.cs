using Microsoft.AspNetCore.Components;

namespace View.Components.Pages;

public partial class Authentication
{
    private static readonly Step[] RegistrationSteps =
    [
        new(1, "Pick a stock", "Choose a company you want to follow."),
        new(2, "Place a practice order", "Decide how much virtual money to invest."),
        new(3, "Review the outcome", "See how the trade affects your practice account.")
    ];

    private static readonly Step[] LoginSteps =
    [
        new(1, "Check your balance", "See how much virtual money you can invest."),
        new(2, "Review your investments", "See how the stocks you own are doing."),
        new(3, "Try your next trade", "Test a new idea with your practice account.")
    ];

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private bool IsRegistration => new Uri(Navigation.Uri).AbsolutePath.TrimEnd('/')
        .EndsWith("/create-account", StringComparison.OrdinalIgnoreCase);

    private string FormTitle => IsRegistration ? "Create your account" : "Log in to TradeArena";
    private IReadOnlyList<Step> Steps => IsRegistration ? RegistrationSteps : LoginSteps;

    private sealed record Step(int Number, string Title, string Description);
}
