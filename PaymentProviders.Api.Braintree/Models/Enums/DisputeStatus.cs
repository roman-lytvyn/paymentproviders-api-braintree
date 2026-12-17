namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>DisputeStatus</c> enum.</summary>
public static class DisputeStatus
{
	public const string Accepted = "ACCEPTED";

	public const string AutoAccepted = "AUTO_ACCEPTED";

	public const string Disputed = "DISPUTED";

	public const string Expired = "EXPIRED";

	public const string Lost = "LOST";

	public const string Open = "OPEN";

	public const string UnderReview = "UNDER_REVIEW";

	public const string Won = "WON";
}
