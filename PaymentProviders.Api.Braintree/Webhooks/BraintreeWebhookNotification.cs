using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>A verified Braintree webhook notification. Its content is the XML Braintree sends.</summary>
public class BraintreeWebhookNotification
{
	/// <summary>What happened, see <see cref="BraintreeWebhookKinds"/>.</summary>
	public string? Kind { get; set; }

	public DateTimeOffset? Timestamp { get; set; }

	/// <summary>Merchant the notification is about, when it is not the receiving one.</summary>
	public string? SourceMerchantId { get; set; }

	/// <summary>
	/// The object the notification is about: an element such as <c>transaction</c>, <c>subscription</c> or
	/// <c>dispute</c> under <c>subject</c>. An <c>api-error-response</c> wrapper is already removed.
	/// </summary>
	public XElement? Subject { get; set; }

	/// <summary>The whole notification.</summary>
	public XElement Xml { get; set; } = null!;
}
