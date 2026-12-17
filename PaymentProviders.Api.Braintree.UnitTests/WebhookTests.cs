using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Braintree.UnitTests;

public class WebhookTests
{
	private static readonly BraintreeWebhook Webhook = new("test-public", "test-private");

	private static string Sign(string text)
	{
		var key = SHA1.HashData(Encoding.UTF8.GetBytes("test-private"));
		return Convert.ToHexString(HMACSHA1.HashData(key, Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
	}

	private static string Payload(string xml) => Convert.ToBase64String(Encoding.UTF8.GetBytes(xml));

	private static readonly string Notification = Payload(
		"<notification><timestamp type=\"datetime\">2026-01-31T12:00:00Z</timestamp><kind>transaction_settled</kind>" +
		"<subject><transaction><id>t1</id></transaction></subject></notification>");

	[Test]
	public void ReadsASignedNotification()
	{
		var signature = "other-public|0000&test-public|" + Sign(Notification);

		var notification = Webhook.Parse(signature, Notification)!;

		Assert.Multiple(() =>
		{
			Assert.That(notification.Kind, Is.EqualTo(BraintreeWebhookKinds.TransactionSettled));
			Assert.That(notification.Timestamp, Is.EqualTo(new DateTimeOffset(2026, 1, 31, 12, 0, 0, TimeSpan.Zero)));
			Assert.That((string?)notification.Subject!.Element("transaction")!.Element("id"), Is.EqualTo("t1"));
		});
	}

	[Test]
	public void AcceptsASignatureOfThePayloadWithATrailingNewLine() =>
		Assert.That(Webhook.Verify("test-public|" + Sign(Notification + "\n"), Notification), Is.True);

	[Test]
	public void UnwrapsAnErrorResponse()
	{
		var payload = Payload("<notification><kind>subscription_charged_unsuccessfully</kind>" +
			"<subject><api-error-response><message>Declined</message></api-error-response></subject></notification>");

		var notification = Webhook.Parse("test-public|" + Sign(payload), payload)!;

		Assert.That((string?)notification.Subject!.Element("message"), Is.EqualTo("Declined"));
	}

	[Test]
	public void RejectsWhatIsNotSignedWithTheKey()
	{
		Assert.Multiple(() =>
		{
			Assert.That(Webhook.Parse("test-public|" + new string('0', 40), Notification), Is.Null);
			Assert.That(Webhook.Parse("other-public|" + Sign(Notification), Notification), Is.Null);
			Assert.That(Webhook.Parse(null, Notification), Is.Null);
			Assert.That(Webhook.Verify("test-public|" + Sign("not base64!"), "not base64!"), Is.False);
		});
	}

	[Test]
	public void AnswersAChallenge()
	{
		const string challenge = "0123456789abcdef0123";

		Assert.Multiple(() =>
		{
			Assert.That(Webhook.AnswerChallenge(challenge), Is.EqualTo("test-public|" + Sign(challenge)));
			Assert.That(Webhook.AnswerChallenge("not-a-challenge"), Is.Null);
		});
	}
}
