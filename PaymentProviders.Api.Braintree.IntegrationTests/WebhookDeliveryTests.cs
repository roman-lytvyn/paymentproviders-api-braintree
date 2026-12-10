using System.Web;
using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// Real webhooks Braintree sends for what the tests do. The webhook destinations of a sandbox account are set in the
/// control panel, so one must already point to a channel of the webhook inbox, see <see cref="WebhookInbox"/> and
/// <see cref="BraintreeTestConfig"/>. Skipped when no inbox or channel is configured. Braintree posts the form fields
/// <c>bt_signature</c> and <c>bt_payload</c>; every delivery is verified and read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Connect()
	{
		if (!WebhookInbox.IsConfigured || BraintreeTestConfig.WebhookChannel == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN and BRAINTREE_WEBHOOK_CHANNEL to receive real deliveries.");
		_ = Client;
		_inbox = await WebhookInbox.ConnectToChannelAsync(BraintreeTestConfig.WebhookChannel);
	}

	[TearDown]
	public async Task Disconnect()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task SettledTransaction_SendsTransactionSettled()
	{
		var id = await ChargeAsync();
		Ok(await Client.Transactions.SandboxSettleTransactionAsync(new SandboxSettleTransactionInput { TransactionId = id, SettlementState = SandboxSettlementState.Settled }));

		var webhook = new BraintreeWebhook(BraintreeTestConfig.PublicKey!, BraintreeTestConfig.PrivateKey!);
		var delivery = await _inbox.WaitForAsync(candidate => Read(webhook, candidate)?.Kind == BraintreeWebhookKinds.TransactionSettled,
			Delivery, BraintreeWebhookKinds.TransactionSettled);

		Assert.That(Read(webhook, delivery)!.Subject, Is.Not.Null);
	}

	private static BraintreeWebhookNotification? Read(BraintreeWebhook webhook, WebhookDelivery delivery)
	{
		var form = HttpUtility.ParseQueryString(delivery.Text);
		return webhook.Parse(form["bt_signature"], form["bt_payload"]);
	}
}
