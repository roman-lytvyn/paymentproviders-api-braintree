namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ExternalPaymentStatus</c> enum.</summary>
public static class ExternalPaymentStatus
{
	public const string Decline = "DECLINE";

	public const string Error = "ERROR";

	public const string Rejected = "REJECTED";

	public const string Success = "SUCCESS";
}
