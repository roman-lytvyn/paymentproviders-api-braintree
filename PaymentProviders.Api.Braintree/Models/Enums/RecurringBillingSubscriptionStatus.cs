namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>RecurringBillingSubscriptionStatus</c> enum.</summary>
public static class RecurringBillingSubscriptionStatus
{
	public const string Active = "ACTIVE";

	public const string Canceled = "CANCELED";

	public const string Expired = "EXPIRED";

	public const string PastDue = "PAST_DUE";

	public const string Pending = "PENDING";
}
