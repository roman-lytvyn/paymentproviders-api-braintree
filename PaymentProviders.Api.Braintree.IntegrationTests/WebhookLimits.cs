using System.Reflection;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// The kinds of <see cref="BraintreeWebhookKinds"/> no test can have delivered, each with the reason.
/// Settling a sandbox transaction is an API call and is delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The kinds the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { BraintreeWebhookKinds.TransactionSettled };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = LibraryKinds().Except(Delivered).ToDictionary(kind => kind, Reason);

	private static string Reason(string kind)
	{
		if (kind.StartsWith("dispute_", StringComparison.Ordinal))
			return "Follows a dispute, which the sandbox raises only for special amounts and after a delay.";
		if (kind.StartsWith("subscription_", StringComparison.Ordinal))
			return "Follows a subscription, which needs a plan the sandbox account does not have.";
		if (kind.StartsWith("local_payment_", StringComparison.Ordinal) || kind.StartsWith("partner_merchant_", StringComparison.Ordinal)
			|| kind.StartsWith("oauth_", StringComparison.Ordinal) || kind.StartsWith("connected_merchant_", StringComparison.Ordinal))
			return "Follows an action of a buyer wallet or a partner account that no test can perform.";
		return "Follows an action no test of the account performs.";
	}

	/// <summary>Every kind constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryKinds() =>
		typeof(BraintreeWebhookKinds).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
