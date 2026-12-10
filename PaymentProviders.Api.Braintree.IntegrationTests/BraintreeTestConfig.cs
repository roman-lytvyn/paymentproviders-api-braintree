using System.Text.Json;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// Settings of the Braintree sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>BRAINTREE_KEY_FILE</c> and holds the members
/// named in brackets:
/// <list type="bullet">
/// <item><c>BRAINTREE_MERCHANT_ID</c> [<c>merchantId</c>] - the merchant id of the sandbox account; never written to the test output.</item>
/// <item><c>BRAINTREE_PUBLIC_KEY</c> [<c>publicKey</c>] - the public key of an API key of the sandbox control panel.</item>
/// <item><c>BRAINTREE_PRIVATE_KEY</c> [<c>privateKey</c>] - the private key of the same pair.</item>
/// <item><c>BRAINTREE_WEBHOOK_CHANNEL</c> [<c>webhookChannel</c>] - optional: the channel of the webhook inbox that a
/// webhook destination of the sandbox account points to, see <see cref="WebhookInbox"/>.</item>
/// </list>
/// </summary>
public static class BraintreeTestConfig
{
	public static string? MerchantId => Read("BRAINTREE_MERCHANT_ID", "merchantId");

	public static string? PublicKey => Read("BRAINTREE_PUBLIC_KEY", "publicKey");

	public static string? PrivateKey => Read("BRAINTREE_PRIVATE_KEY", "privateKey");

	public static string? WebhookChannel => Read("BRAINTREE_WEBHOOK_CHANNEL", "webhookChannel");

	public static bool IsComplete => PublicKey != null && PrivateKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("BRAINTREE_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
