using System.Reflection;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// The kinds of <see cref="BraintreeWebhookKinds"/> no test can have delivered, each with the reason.
/// Each kind in <see cref="Delivered"/> is triggered by an API call and received through the webhook inbox, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The kinds the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[]
	{
		BraintreeWebhookKinds.DisputeOpened, BraintreeWebhookKinds.DisputeAccepted, BraintreeWebhookKinds.DisputeDisputed,
		BraintreeWebhookKinds.SubscriptionWentActive, BraintreeWebhookKinds.SubscriptionChargedSuccessfully, BraintreeWebhookKinds.SubscriptionCanceled
	};

	public static IReadOnlyDictionary<string, string> Reasons { get; } = LibraryKinds().Except(Delivered).ToDictionary(kind => kind, Reason);

	private static string Reason(string kind)
	{
		if (kind.StartsWith("transaction_", StringComparison.Ordinal))
			return "Not sent for sandbox transactions, including ones moved with sandboxSettleTransaction; Braintree sends it for real settlement, disbursement or review, which the sandbox does not run on demand.";
		if (kind.StartsWith("dispute_", StringComparison.Ordinal))
			return "Follows a dispute outcome the sandbox does not produce on demand (a won, lost, expired or reviewed dispute needs Braintree or the card network to decide).";
		if (kind.StartsWith("subscription_", StringComparison.Ordinal))
			return "Follows a billing cycle event (renewal, trial end, past due, expiry) that the sandbox does not produce on demand.";
		if (kind.StartsWith("local_payment_", StringComparison.Ordinal) || kind.StartsWith("partner_merchant_", StringComparison.Ordinal)
			|| kind.StartsWith("oauth_", StringComparison.Ordinal) || kind.StartsWith("connected_merchant_", StringComparison.Ordinal))
			return "Follows an action of a buyer wallet or a partner account that no test can perform.";
		return "Follows an action no test of the account performs.";
	}

	/// <summary>Every kind constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryKinds() =>
		typeof(BraintreeWebhookKinds).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
