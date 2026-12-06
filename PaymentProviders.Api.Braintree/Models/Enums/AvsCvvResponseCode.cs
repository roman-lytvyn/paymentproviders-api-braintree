namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>AvsCvvResponseCode</c> enum.</summary>
public static class AvsCvvResponseCode
{
	public const string Bypass = "BYPASS";

	public const string DoesNotMatch = "DOES_NOT_MATCH";

	public const string IssuerDoesNotParticipate = "ISSUER_DOES_NOT_PARTICIPATE";

	public const string Matches = "MATCHES";

	public const string NotApplicable = "NOT_APPLICABLE";

	public const string NotProvided = "NOT_PROVIDED";

	public const string NotVerified = "NOT_VERIFIED";

	public const string SystemError = "SYSTEM_ERROR";
}
