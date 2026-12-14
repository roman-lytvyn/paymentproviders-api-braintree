using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// Verifies and reads webhooks built and signed here with the keys of the sandbox merchant, the way Braintree signs
/// them. No delivery is needed, so these run without the webhook inbox.
/// </summary>
public class WebhookSignatureTests
{
	private BraintreeWebhook _webhook = null!;

	[SetUp]
	public void Configure()
	{
		if (!BraintreeTestConfig.IsComplete)
			Assert.Ignore("Set BRAINTREE_KEY_FILE to verify signatures with the sandbox keys.");
		_webhook = new BraintreeWebhook(BraintreeTestConfig.PublicKey!, BraintreeTestConfig.PrivateKey!);
	}

	private static string Sign(string text, string privateKey)
	{
		var key = SHA1.HashData(Encoding.UTF8.GetBytes(privateKey));
		return Convert.ToHexString(HMACSHA1.HashData(key, Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
	}

	private static string Payload(string kind, string subject) => Convert.ToBase64String(Encoding.UTF8.GetBytes(
		$"<notification><timestamp type=\"datetime\">2026-01-31T12:00:00Z</timestamp><kind>{kind}</kind><subject>{subject}</subject></notification>"));

	private static string Signature(string payload) => BraintreeTestConfig.PublicKey + "|" + Sign(payload, BraintreeTestConfig.PrivateKey!);

	[TestCase(BraintreeWebhookKinds.DisputeOpened, "<dispute><id>d1</id></dispute>")]
	[TestCase(BraintreeWebhookKinds.SubscriptionChargedSuccessfully, "<subscription><id>s1</id></subscription>")]
	[TestCase(BraintreeWebhookKinds.TransactionSettled, "<transaction><id>t1</id></transaction>")]
	public void SignedNotification_IsReadWithItsKindAndSubject(string kind, string subject)
	{
		var payload = Payload(kind, subject);

		var notification = _webhook.Parse(Signature(payload), payload);

		Assert.That(notification?.Kind, Is.EqualTo(kind));
		Assert.That(notification!.Subject, Is.Not.Null);
	}

	/// <summary>The form of Braintree's own sample notifications: a signed payload with the kind and a minimal subject.</summary>
	[TestCaseSource(typeof(WebhookLimits), nameof(WebhookLimits.LibraryKinds))]
	public void SampleNotificationOfEveryKind_IsVerifiedAndRead(string kind)
	{
		var payload = Payload(kind, "<sample><id>sample-id</id></sample>");

		var notification = _webhook.Parse(Signature(payload), payload);

		Assert.That(notification?.Kind, Is.EqualTo(kind));
	}

	[Test]
	public void TamperedPayload_IsRejected()
	{
		var payload = Payload(BraintreeWebhookKinds.DisputeOpened, "<dispute><id>d1</id></dispute>");
		var signature = Signature(payload);

		Assert.That(_webhook.Parse(signature, Payload(BraintreeWebhookKinds.DisputeOpened, "<dispute><id>d2</id></dispute>")), Is.Null);
	}

	[Test]
	public void SignatureOfAnotherKey_IsRejected()
	{
		var payload = Payload(BraintreeWebhookKinds.DisputeOpened, "<dispute><id>d1</id></dispute>");

		Assert.That(_webhook.Verify(BraintreeTestConfig.PublicKey + "|" + Sign(payload, "another-key"), payload), Is.False);
	}

	[Test]
	public void MissingFields_AreRejected()
	{
		Assert.That(_webhook.Verify(null, null), Is.False);
		Assert.That(_webhook.Verify(Signature("AAAA"), null), Is.False);
	}

	[Test]
	public void Challenge_IsAnsweredWithThePublicKeyAndDigest()
	{
		const string challenge = "0123456789abcdef0123456789abcdef";

		Assert.That(_webhook.AnswerChallenge(challenge), Is.EqualTo(BraintreeTestConfig.PublicKey + "|" + Sign(challenge, BraintreeTestConfig.PrivateKey!)));
		Assert.That(_webhook.AnswerChallenge("not a challenge"), Is.Null);
	}
}
