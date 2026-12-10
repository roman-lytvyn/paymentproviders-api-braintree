using System.Globalization;
using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>Builds a <see cref="BraintreeWebhookNotification"/> from the XML Braintree sends.</summary>
internal static class BraintreeWebhookNotificationReader
{
	internal static BraintreeWebhookNotification Read(XElement root)
	{
		var subject = root.Element("subject");
		var time = (string?)root.Element("timestamp");

		return new BraintreeWebhookNotification
		{
			Kind = (string?)root.Element("kind"),
			Timestamp = DateTimeOffset.TryParse(time, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var timestamp)
				? timestamp
				: null,
			SourceMerchantId = (string?)root.Element("source-merchant-id"),
			Subject = subject?.Element("api-error-response") ?? subject,
			Xml = root
		};
	}
}
