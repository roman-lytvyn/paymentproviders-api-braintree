namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ConfirmMicroTransferAmountsStatus</c> enum.</summary>
public static class ConfirmMicroTransferAmountsStatus
{
	public const string AmountsDoNotMatch = "AMOUNTS_DO_NOT_MATCH";

	public const string Confirmed = "CONFIRMED";

	public const string TooManyAttempts = "TOO_MANY_ATTEMPTS";
}
