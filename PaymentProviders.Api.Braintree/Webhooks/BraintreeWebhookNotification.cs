using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>
/// A verified Braintree webhook notification. Exactly the property matching <see cref="Kind"/> is filled in;
/// <see cref="Subject"/> and <see cref="Xml"/> keep the raw XML for anything the typed properties do not cover.
/// </summary>
public class BraintreeWebhookNotification
{
	/// <summary>What happened, see <see cref="BraintreeWebhookKinds"/>.</summary>
	public string? Kind { get; set; }

	public DateTimeOffset? Timestamp { get; set; }

	/// <summary>Merchant the notification is about, when it is not the receiving one.</summary>
	public string? SourceMerchantId { get; set; }

	/// <summary><c>transaction_*</c> and <c>refund_failed</c>.</summary>
	public BraintreeWebhookTransaction? Transaction { get; set; }

	/// <summary><c>transaction_reviewed</c>.</summary>
	public BraintreeWebhookTransactionReview? TransactionReview { get; set; }

	/// <summary><c>disbursement</c> and <c>disbursement_exception</c>.</summary>
	public BraintreeWebhookDisbursement? Disbursement { get; set; }

	/// <summary><c>dispute_*</c>.</summary>
	public BraintreeWebhookDispute? Dispute { get; set; }

	/// <summary><c>subscription_*</c>.</summary>
	public BraintreeWebhookSubscription? Subscription { get; set; }

	/// <summary><c>sub_merchant_account_*</c> and <c>master_merchant_account_*</c>.</summary>
	public BraintreeWebhookMerchantAccount? MerchantAccount { get; set; }

	/// <summary><c>partner_merchant_*</c>.</summary>
	public BraintreeWebhookPartnerMerchant? PartnerMerchant { get; set; }

	/// <summary><c>connected_merchant_*</c>.</summary>
	public BraintreeWebhookConnectedMerchant? ConnectedMerchant { get; set; }

	/// <summary><c>oauth_access_revoked</c>.</summary>
	public BraintreeWebhookOAuthAccessRevocation? OAuthAccessRevocation { get; set; }

	/// <summary><c>account_updater_daily_report</c>.</summary>
	public BraintreeWebhookAccountUpdaterReport? AccountUpdaterDailyReport { get; set; }

	/// <summary><c>grantor_updated_granted_payment_method</c> and <c>recipient_updated_granted_payment_method</c>.</summary>
	public BraintreeWebhookGrantedPaymentMethodUpdate? GrantedPaymentMethodUpdate { get; set; }

	/// <summary><c>payment_method_revoked_by_customer</c> and <c>granted_payment_method_revoked</c>.</summary>
	public BraintreeWebhookPaymentMethod? PaymentMethod { get; set; }

	/// <summary><c>payment_method_customer_data_updated</c>.</summary>
	public BraintreeWebhookPaymentMethodCustomerDataUpdate? PaymentMethodCustomerDataUpdate { get; set; }

	/// <summary><c>local_payment_*</c>.</summary>
	public BraintreeWebhookLocalPayment? LocalPayment { get; set; }

	/// <summary>The value of a <c>check</c> notification.</summary>
	public bool? Check { get; set; }

	/// <summary>What Braintree reports when the notification is about a failed operation, such as <c>subscription_charged_unsuccessfully</c>.</summary>
	public string? Message { get; set; }

	/// <summary>Validation errors that go with <see cref="Message"/>.</summary>
	public List<BraintreeWebhookError> Errors { get; set; } = [];

	/// <summary>
	/// The <c>subject</c> element, which holds the object the notification is about (<c>transaction</c>,
	/// <c>subscription</c>, <c>dispute</c>, …). An <c>api-error-response</c> wrapper is already removed.
	/// </summary>
	public XElement? Subject { get; set; }

	/// <summary>The whole notification.</summary>
	public XElement Xml { get; set; } = null!;
}
