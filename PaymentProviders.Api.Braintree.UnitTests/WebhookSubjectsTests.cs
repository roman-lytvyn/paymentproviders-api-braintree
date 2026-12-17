using System.Security.Cryptography;
using System.Text;

namespace PaymentProviders.Api.Braintree.UnitTests;

public class WebhookSubjectsTests
{
	private static readonly BraintreeWebhook Webhook = new("test-public", "test-private");

	private static BraintreeWebhookNotification Read(string kind, string subject, string extra = "")
	{
		var xml = $"<notification><timestamp type=\"datetime\">2026-12-17T13:24:07Z</timestamp><kind>{kind}</kind>{extra}" +
			$"<subject>{subject}</subject></notification>";
		var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(xml));
		var key = SHA1.HashData(Encoding.UTF8.GetBytes("test-private"));
		var signature = Convert.ToHexString(HMACSHA1.HashData(key, Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();

		return Webhook.Parse("test-public|" + signature, payload)!;
	}

	[Test]
	public void Dispute_IsReadWithAmountsDatesAndHistory()
	{
		var notification = Read(BraintreeWebhookKinds.DisputeOpened,
			"""
			<dispute>
			  <id>j74bfgqpvsqn6mn4</id><amount>83.18</amount><amount-disputed>83.18</amount-disputed><amount-won>0.00</amount-won>
			  <case-number>CB060015403897</case-number><created-at type="datetime">2026-12-17T13:23:45Z</created-at>
			  <currency-iso-code>USD</currency-iso-code><date-opened type="date">2026-12-17</date-opened><date-won nil="true"/>
			  <evidence-submittable type="boolean">false</evidence-submittable><kind>chargeback</kind>
			  <merchant-account-id>lytvyn</merchant-account-id><reason>fraud</reason><reason-code>62</reason-code>
			  <reason-description nil="true"/><reply-by-date type="date">2026-12-23</reply-by-date>
			  <response-deadline type="datetime">2026-12-23T05:59:59Z</response-deadline><status>open</status>
			  <status-history type="array"><status-history><effective-date type="date">2026-12-17</effective-date>
			  <status>open</status><timestamp type="datetime">2026-12-17T13:23:45Z</timestamp></status-history></status-history>
			  <transaction><id>t1</id><amount>83.18</amount></transaction>
			</dispute>
			""");

		var dispute = notification.Dispute!;

		Assert.Multiple(() =>
		{
			Assert.That(notification.Transaction, Is.Null);
			Assert.That(dispute.Id, Is.EqualTo("j74bfgqpvsqn6mn4"));
			Assert.That(dispute.Amount, Is.EqualTo(83.18m));
			Assert.That(dispute.AmountWon, Is.EqualTo(0m));
			Assert.That(dispute.Kind, Is.EqualTo("chargeback"));
			Assert.That(dispute.Status, Is.EqualTo("open"));
			Assert.That(dispute.ReasonCode, Is.EqualTo("62"));
			Assert.That(dispute.ReasonDescription, Is.Null);
			Assert.That(dispute.DateWon, Is.Null);
			Assert.That(dispute.DateOpened, Is.EqualTo("2026-12-17"));
			Assert.That(dispute.EvidenceSubmittable, Is.False);
			Assert.That(dispute.TransactionId, Is.EqualTo("t1"));
			Assert.That(dispute.ResponseDeadline, Is.EqualTo(new DateTimeOffset(2026, 12, 23, 5, 59, 59, TimeSpan.Zero)));
			Assert.That(dispute.StatusHistory.Select(s => s.Status), Is.EqualTo(new[] { "open" }));
			Assert.That(dispute.Xml.Name.LocalName, Is.EqualTo("dispute"));
		});
	}

	[Test]
	public void Subscription_IsReadWithItsCharges()
	{
		var notification = Read(BraintreeWebhookKinds.SubscriptionChargedSuccessfully,
			"""
			<subscription>
			  <id>fjbppf</id><status>Active</status><plan-id>bhpnf</plan-id><price>40.14</price><balance>0.00</balance>
			  <current-billing-cycle type="integer">1</current-billing-cycle><days-past-due nil="true"/>
			  <failure-count type="integer">0</failure-count><never-expires type="boolean">false</never-expires>
			  <next-billing-date type="date">2027-01-17</next-billing-date><payment-method-token>ccmz4e1h</payment-method-token>
			  <transactions type="array"><transaction><id>t1</id><amount>40.14</amount><status>submitted_for_settlement</status>
			  <disbursement-details><disbursement-date type="date">2013-07-09</disbursement-date></disbursement-details>
			  <customer><id>c1</id></customer></transaction></transactions>
			</subscription>
			""");

		var subscription = notification.Subscription!;

		Assert.Multiple(() =>
		{
			Assert.That(subscription.Id, Is.EqualTo("fjbppf"));
			Assert.That(subscription.Status, Is.EqualTo("Active"));
			Assert.That(subscription.Price, Is.EqualTo(40.14m));
			Assert.That(subscription.CurrentBillingCycle, Is.EqualTo(1));
			Assert.That(subscription.DaysPastDue, Is.Null);
			Assert.That(subscription.NeverExpires, Is.False);
			Assert.That(subscription.NextBillingDate, Is.EqualTo("2027-01-17"));
			Assert.That(subscription.PaymentMethodToken, Is.EqualTo("ccmz4e1h"));
			Assert.That(subscription.Transactions, Has.Count.EqualTo(1));
			Assert.That(subscription.Transactions[0].Amount, Is.EqualTo(40.14m));
			Assert.That(subscription.Transactions[0].DisbursementDate, Is.EqualTo("2013-07-09"));
			Assert.That(subscription.Transactions[0].CustomerId, Is.EqualTo("c1"));
		});
	}

	[Test]
	public void FailedCharge_KeepsTheMessageErrorsAndSubscription()
	{
		var notification = Read(BraintreeWebhookKinds.SubscriptionChargedUnsuccessfully,
			"""
			<api-error-response><message>Declined</message>
			<errors type="array"><subscription><errors type="array"><error><code>81501</code><message>Cannot edit</message>
			<attribute type="symbol">base</attribute></error></errors></subscription></errors>
			<subscription><id>s1</id><status>Past Due</status></subscription></api-error-response>
			""");

		Assert.Multiple(() =>
		{
			Assert.That(notification.Message, Is.EqualTo("Declined"));
			Assert.That(notification.Errors.Select(e => (e.Code, e.Message, e.Attribute)),
				Is.EqualTo(new[] { ("81501", "Cannot edit", "base") }));
			Assert.That(notification.Subscription!.Status, Is.EqualTo("Past Due"));
		});
	}

	[Test]
	public void Transactions_AreReadForEveryTransactionKind()
	{
		var settled = Read(BraintreeWebhookKinds.TransactionSettled,
			"<transaction><id>t1</id><status>settled</status><type>sale</type><currency-iso-code>USD</currency-iso-code><amount>100.00</amount><customer/><subscription/></transaction>");
		var retried = Read(BraintreeWebhookKinds.TransactionRetried,
			"<transaction><id>t2</id><retried-transaction-id>t0</retried-transaction-id></transaction>");
		var review = Read("transaction_reviewed",
			"<transaction-review><transaction-id>t3</transaction-id><decision>approve</decision><reviewer-email>a@b.c</reviewer-email><reviewed-time type=\"datetime\">2019-01-02T00:00:00Z</reviewed-time></transaction-review>");

		Assert.Multiple(() =>
		{
			Assert.That(settled.Transaction!.Status, Is.EqualTo("settled"));
			Assert.That(settled.Transaction.Amount, Is.EqualTo(100m));
			Assert.That(settled.Transaction.CustomerId, Is.Null);
			Assert.That(retried.Transaction!.RetriedTransactionId, Is.EqualTo("t0"));
			Assert.That(review.TransactionReview!.Decision, Is.EqualTo("approve"));
			Assert.That(review.TransactionReview.ReviewedTime, Is.EqualTo(new DateTimeOffset(2019, 1, 2, 0, 0, 0, TimeSpan.Zero)));
		});
	}

	[Test]
	public void Disbursement_IsReadWithItsTransactions()
	{
		var notification = Read(BraintreeWebhookKinds.Disbursement,
			"<disbursement><id>d1</id><amount>100.00</amount><exception-message nil=\"true\"/><success type=\"boolean\">true</success>" +
			"<disbursement-date type=\"date\">2014-02-10</disbursement-date><merchant-account><id>m1</id></merchant-account>" +
			"<transaction-ids type=\"array\"><item>a</item><item>b</item></transaction-ids></disbursement>");

		var disbursement = notification.Disbursement!;

		Assert.Multiple(() =>
		{
			Assert.That(disbursement.Amount, Is.EqualTo(100m));
			Assert.That(disbursement.Success, Is.True);
			Assert.That(disbursement.ExceptionMessage, Is.Null);
			Assert.That(disbursement.MerchantAccountId, Is.EqualTo("m1"));
			Assert.That(disbursement.TransactionIds, Is.EqualTo(new[] { "a", "b" }));
		});
	}

	[Test]
	public void AccountAndPartnerNotifications_AreRead()
	{
		var merchant = Read("sub_merchant_account_approved",
			"<merchant-account><id>m1</id><status>active</status><master-merchant-account><id>mm</id><status>active</status></master-merchant-account></merchant-account>");
		var partner = Read(BraintreeWebhookKinds.PartnerMerchantConnected,
			"<partner-merchant><partner-merchant-id>p1</partner-merchant-id><merchant-public-id>pub</merchant-public-id></partner-merchant>");
		var connected = Read(BraintreeWebhookKinds.ConnectedMerchantStatusTransitioned,
			"<connected-merchant-status-transitioned><oauth-application-client-id>app</oauth-application-client-id><merchant-public-id>pub</merchant-public-id><status>new_status</status></connected-merchant-status-transitioned>");
		var revoked = Read(BraintreeWebhookKinds.OAuthAccessRevoked,
			"<oauth-application-revocation><merchant-id>m1</merchant-id><oauth-application-client-id>app</oauth-application-client-id></oauth-application-revocation>");
		var report = Read(BraintreeWebhookKinds.AccountUpdaterDailyReport,
			"<account-updater-daily-report><report-date type=\"date\">2016-01-14</report-date><report-url>link</report-url></account-updater-daily-report>");

		Assert.Multiple(() =>
		{
			Assert.That(merchant.MerchantAccount!.MasterMerchantAccountId, Is.EqualTo("mm"));
			Assert.That(partner.PartnerMerchant!.PartnerMerchantId, Is.EqualTo("p1"));
			Assert.That(connected.ConnectedMerchant!.Status, Is.EqualTo("new_status"));
			Assert.That(revoked.OAuthAccessRevocation!.MerchantId, Is.EqualTo("m1"));
			Assert.That(report.AccountUpdaterDailyReport!.ReportDate, Is.EqualTo("2016-01-14"));
			Assert.That(report.AccountUpdaterDailyReport.ReportUrl, Is.EqualTo("link"));
		});
	}

	[Test]
	public void PaymentMethodNotifications_AreRead()
	{
		var revoked = Read(BraintreeWebhookKinds.PaymentMethodRevokedByCustomer,
			"<paypal-account><token>tok</token><customer-id>c1</customer-id><email>a@b.c</email><default type=\"boolean\">true</default><revoked-at type=\"datetime\">2019-01-02T12:00:00Z</revoked-at></paypal-account>");
		var updated = Read(BraintreeWebhookKinds.PaymentMethodCustomerDataUpdated,
			"<payment-method-customer-data-updated-metadata><token>T</token><payment-method><venmo-account><token>v1</token><username>venmojoe</username></venmo-account></payment-method>" +
			"<datetime-updated type=\"datetime\">2022-01-01T21:28:37Z</datetime-updated><enriched-customer-data><fields-updated type=\"array\"><item>username</item></fields-updated>" +
			"<profile-data><first-name>John</first-name><username>venmo_username</username></profile-data></enriched-customer-data></payment-method-customer-data-updated-metadata>");
		var grant = Read(BraintreeWebhookKinds.GrantorUpdatedGrantedPaymentMethod,
			"<granted-payment-instrument-update><grant-owner-merchant-id>o</grant-owner-merchant-id><token>abc</token>" +
			"<payment-method-nonce><nonce>n1</nonce></payment-method-nonce><updated-fields type=\"array\"><item>expiration-year</item></updated-fields></granted-payment-instrument-update>");

		Assert.Multiple(() =>
		{
			Assert.That(revoked.PaymentMethod!.Type, Is.EqualTo("paypal-account"));
			Assert.That(revoked.PaymentMethod.Token, Is.EqualTo("tok"));
			Assert.That(revoked.PaymentMethod.IsDefault, Is.True);
			Assert.That(revoked.PaymentMethod.RevokedAt, Is.Not.Null);
			Assert.That(updated.PaymentMethodCustomerDataUpdate!.PaymentMethod!.Username, Is.EqualTo("venmojoe"));
			Assert.That(updated.PaymentMethodCustomerDataUpdate.FieldsUpdated, Is.EqualTo(new[] { "username" }));
			Assert.That(updated.PaymentMethodCustomerDataUpdate.FirstName, Is.EqualTo("John"));
			Assert.That(grant.GrantedPaymentMethodUpdate!.Nonce, Is.EqualTo("n1"));
			Assert.That(grant.GrantedPaymentMethodUpdate.UpdatedFields, Is.EqualTo(new[] { "expiration-year" }));
		});
	}

	[Test]
	public void LocalPaymentAndCheckNotifications_AreRead()
	{
		var completed = Read(BraintreeWebhookKinds.LocalPaymentCompleted,
			"<local-payment><payment-id>p1</payment-id><payer-name>x</payer-name><transaction><id>t1</id><status>authorizing</status><amount>10.00</amount><order-id>o1</order-id></transaction></local-payment>");
		var funded = Read(BraintreeWebhookKinds.LocalPaymentFunded,
			"<local-payment-funded><payment-id>p1</payment-id><payment-context-id>c1</payment-context-id></local-payment-funded>");
		var check = Read(BraintreeWebhookKinds.Check, "<check type=\"boolean\">true</check>");

		Assert.Multiple(() =>
		{
			Assert.That(completed.LocalPayment!.Transaction!.OrderId, Is.EqualTo("o1"));
			Assert.That(funded.LocalPayment!.PaymentContextId, Is.EqualTo("c1"));
			Assert.That(check.Check, Is.True);
			Assert.That(check.Transaction, Is.Null);
		});
	}
}
