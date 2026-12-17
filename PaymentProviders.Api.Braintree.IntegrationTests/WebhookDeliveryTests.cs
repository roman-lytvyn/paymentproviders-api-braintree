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
	public async Task OpenedDispute_SendsDisputeOpened()
	{
		await using var customer = await CustomerScope.CreateAsync();
		await OpenDisputeAsync(customer);

		var dispute = (await WaitForAsync(BraintreeWebhookKinds.DisputeOpened)).Dispute!;

		Assert.Multiple(() =>
		{
			Assert.That(dispute.Id, Is.Not.Empty);
			Assert.That(dispute.Kind, Is.EqualTo("chargeback"));
			Assert.That(dispute.Amount, Is.GreaterThan(0));
			Assert.That(dispute.ReplyByDate, Is.Not.Null);
		});
	}

	[Test]
	public async Task FinalizedDispute_SendsDisputeDisputed()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var (_, dispute) = await OpenDisputeAsync(customer);
		foreach (var (category, content) in new[]
		{
			(DisputeTextEvidenceCategory.PurchaserName, "Jane Doe"),
			(DisputeTextEvidenceCategory.DownloadDateTime, "2026-01-15T10:00:00Z"),
			(DisputeTextEvidenceCategory.DeviceId, "device-1"),
			(DisputeTextEvidenceCategory.DeviceName, "Example Phone"),
			(DisputeTextEvidenceCategory.PurchaserIpAddress, "203.0.113.7"),
			(DisputeTextEvidenceCategory.PurchaserEmailAddress, "jane.doe@example.com"),
			(DisputeTextEvidenceCategory.GeographicalLocation, "Chicago, IL")
		})
			Ok(await Client.Disputes.CreateDisputeTextEvidenceAsync(new CreateDisputeTextEvidenceInput { DisputeId = dispute, Category = category, Content = content }));
		Ok(await Client.Disputes.FinalizeDisputeAsync(new FinalizeDisputeInput { DisputeId = dispute }));

		Assert.That((await WaitForAsync(BraintreeWebhookKinds.DisputeDisputed)).Dispute!.Id, Is.Not.Empty);
	}

	[Test]
	public async Task AcceptedDispute_SendsDisputeAccepted()
	{
		await using var customer = await CustomerScope.CreateAsync();
		var (_, dispute) = await OpenDisputeAsync(customer);
		Ok(await Client.Disputes.AcceptDisputeAsync(new AcceptDisputeInput { DisputeId = dispute }));

		Assert.That((await WaitForAsync(BraintreeWebhookKinds.DisputeAccepted)).Dispute!.Status, Is.EqualTo("accepted"));
	}

	[Test]
	public async Task Subscription_SendsActiveAndCanceled()
	{
		var plan = await RecurringBillingTests.SubscriptionPlanAsync();
		await using var customer = await CustomerScope.CreateAsync();
		var method = await customer.VaultCardAsync();
		var subscription = Ok(await Client.RecurringBilling.CreateRecurringBillingSubscriptionAsync(new CreateRecurringBillingSubscriptionInput
			{ PlanId = plan, PaymentMethodId = method, Price = RecurringBillingTests.UniquePrice() })).Value!.Subscription!.Id!;
		try
		{
			Assert.That((await WaitForAsync(BraintreeWebhookKinds.SubscriptionWentActive)).Subscription!.Status, Is.EqualTo("Active"));
			var charged = (await WaitForAsync(BraintreeWebhookKinds.SubscriptionChargedSuccessfully)).Subscription!;
			Assert.That(charged.Id, Is.Not.Empty);
			Assert.That(charged.Transactions, Is.Not.Empty);
		}
		finally
		{
			Ok(await Client.RecurringBilling.CancelRecurringBillingSubscriptionAsync(new CancelRecurringBillingSubscriptionInput { SubscriptionId = subscription }));
		}

		Assert.That((await WaitForAsync(BraintreeWebhookKinds.SubscriptionCanceled)).Subscription!.Status, Is.EqualTo("Canceled"));
	}

	private async Task<BraintreeWebhookNotification> WaitForAsync(string kind)
	{
		var webhook = new BraintreeWebhook(BraintreeTestConfig.PublicKey!, BraintreeTestConfig.PrivateKey!);
		var delivery = await _inbox.WaitForAsync(candidate => Read(webhook, candidate)?.Kind == kind, Delivery, kind);
		return Read(webhook, delivery)!;
	}

	private static BraintreeWebhookNotification? Read(BraintreeWebhook webhook, WebhookDelivery delivery)
	{
		var form = HttpUtility.ParseQueryString(delivery.Text);
		return webhook.Parse(form["bt_signature"], form["bt_payload"]);
	}
}
