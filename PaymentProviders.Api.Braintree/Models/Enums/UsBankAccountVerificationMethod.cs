namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>UsBankAccountVerificationMethod</c> enum.</summary>
public static class UsBankAccountVerificationMethod
{
	public const string IndependentCheck = "INDEPENDENT_CHECK";

	public const string InstantVerificationAccountValidation = "INSTANT_VERIFICATION_ACCOUNT_VALIDATION";

	public const string MicroTransfers = "MICRO_TRANSFERS";

	public const string NetworkCheck = "NETWORK_CHECK";

	public const string TokenizedCheck = "TOKENIZED_CHECK";
}
