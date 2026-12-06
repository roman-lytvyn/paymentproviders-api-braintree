namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>VerificationStatus</c> enum.</summary>
public static class VerificationStatus
{
	public const string Failed = "FAILED";

	public const string GatewayRejected = "GATEWAY_REJECTED";

	public const string Pending = "PENDING";

	public const string ProcessorDeclined = "PROCESSOR_DECLINED";

	public const string Verified = "VERIFIED";

	public const string Verifying = "VERIFYING";
}
