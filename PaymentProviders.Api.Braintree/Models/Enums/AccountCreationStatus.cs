namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>AccountCreationStatus</c> enum.</summary>
public static class AccountCreationStatus
{
	public const string Completed = "COMPLETED";

	public const string Declined = "DECLINED";

	public const string InSetup = "IN_SETUP";

	public const string InVetting = "IN_VETTING";

	public const string Submitted = "SUBMITTED";
}
