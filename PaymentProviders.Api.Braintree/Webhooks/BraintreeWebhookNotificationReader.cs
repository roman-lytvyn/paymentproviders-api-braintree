using System.Globalization;
using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>Builds a <see cref="BraintreeWebhookNotification"/> from the XML Braintree sends.</summary>
internal static class BraintreeWebhookNotificationReader
{
	internal static BraintreeWebhookNotification Read(XElement root)
	{
		var subject = root.Element("subject");
		var error = subject?.Element("api-error-response");
		var content = error ?? subject;
		var time = (string?)root.Element("timestamp");

		var notification = new BraintreeWebhookNotification
		{
			Kind = (string?)root.Element("kind"),
			Timestamp = DateTimeOffset.TryParse(time, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var timestamp)
				? timestamp
				: null,
			SourceMerchantId = (string?)root.Element("source-merchant-id"),
			Subject = content,
			Xml = root
		};

		if (error is not null)
		{
			notification.Message = error.Text("message");
			notification.Errors = error.Descendants("error").Select(BraintreeWebhookError.Read).ToList();
		}

		if (content is null)
		{
			return notification;
		}

		notification.Transaction = Find(content, "transaction", BraintreeWebhookTransaction.Read);
		notification.TransactionReview = Find(content, "transaction-review", BraintreeWebhookTransactionReview.Read);
		notification.Disbursement = Find(content, "disbursement", BraintreeWebhookDisbursement.Read);
		notification.Dispute = Find(content, "dispute", BraintreeWebhookDispute.Read);
		notification.Subscription = Find(content, "subscription", BraintreeWebhookSubscription.Read);
		notification.MerchantAccount = Find(content, "merchant-account", BraintreeWebhookMerchantAccount.Read);
		notification.PartnerMerchant = Find(content, "partner-merchant", BraintreeWebhookPartnerMerchant.Read);
		notification.ConnectedMerchant =
			Find(content, "connected-merchant-status-transitioned", BraintreeWebhookConnectedMerchant.Read) ??
			Find(content, "connected-merchant-paypal-status-changed", BraintreeWebhookConnectedMerchant.Read);
		notification.OAuthAccessRevocation = Find(content, "oauth-application-revocation", BraintreeWebhookOAuthAccessRevocation.Read);
		notification.AccountUpdaterDailyReport = Find(content, "account-updater-daily-report", BraintreeWebhookAccountUpdaterReport.Read);
		notification.GrantedPaymentMethodUpdate = Find(content, "granted-payment-instrument-update", BraintreeWebhookGrantedPaymentMethodUpdate.Read);
		notification.PaymentMethodCustomerDataUpdate =
			Find(content, "payment-method-customer-data-updated-metadata", BraintreeWebhookPaymentMethodCustomerDataUpdate.Read);
		notification.LocalPayment =
			Find(content, "local-payment", BraintreeWebhookLocalPayment.Read) ??
			Find(content, "local-payment-expired", BraintreeWebhookLocalPayment.Read) ??
			Find(content, "local-payment-funded", BraintreeWebhookLocalPayment.Read) ??
			Find(content, "local-payment-reversed", BraintreeWebhookLocalPayment.Read);

		if (notification.Kind is BraintreeWebhookKinds.PaymentMethodRevokedByCustomer or BraintreeWebhookKinds.GrantedPaymentMethodRevoked)
		{
			var method = content.Elements().FirstOrDefault();
			notification.PaymentMethod = method is null ? null : BraintreeWebhookPaymentMethod.Read(method);
		}

		notification.Check = content.Bool("check");

		return notification;
	}

	/// <summary>Reads the child of the subject with the given name, if there is one.</summary>
	private static T? Find<T>(XElement content, string name, Func<XElement, T> read) where T : class
	{
		var element = content.Element(name);
		return element is null ? null : read(element);
	}
}
