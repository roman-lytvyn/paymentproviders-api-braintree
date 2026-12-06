namespace PaymentProviders.Api.Braintree;

/// <summary>Values of <see cref="BraintreeWebhookNotification.Kind"/> the official Braintree SDK knows.</summary>
public static class BraintreeWebhookKinds
{
	public const string AccountUpdaterDailyReport = "account_updater_daily_report";

	public const string Check = "check";

	public const string ConnectedMerchantPayPalStatusChanged = "connected_merchant_paypal_status_changed";

	public const string ConnectedMerchantStatusTransitioned = "connected_merchant_status_transitioned";

	public const string Disbursement = "disbursement";

	public const string DisbursementException = "disbursement_exception";

	public const string DisputeAccepted = "dispute_accepted";

	public const string DisputeAutoAccepted = "dispute_auto_accepted";

	public const string DisputeDisputed = "dispute_disputed";

	public const string DisputeExpired = "dispute_expired";

	public const string DisputeLost = "dispute_lost";

	public const string DisputeOpened = "dispute_opened";

	public const string DisputeUnderReview = "dispute_under_review";

	public const string DisputeWon = "dispute_won";

	public const string GrantorUpdatedGrantedPaymentMethod = "grantor_updated_granted_payment_method";

	public const string GrantedPaymentMethodRevoked = "granted_payment_method_revoked";

	public const string LocalPaymentCompleted = "local_payment_completed";

	public const string LocalPaymentExpired = "local_payment_expired";

	public const string LocalPaymentFunded = "local_payment_funded";

	public const string LocalPaymentReversed = "local_payment_reversed";

	public const string OAuthAccessRevoked = "oauth_access_revoked";

	public const string PartnerMerchantConnected = "partner_merchant_connected";

	public const string PartnerMerchantDeclined = "partner_merchant_declined";

	public const string PartnerMerchantDisconnected = "partner_merchant_disconnected";

	public const string PaymentMethodCustomerDataUpdated = "payment_method_customer_data_updated";

	public const string PaymentMethodRevokedByCustomer = "payment_method_revoked_by_customer";

	public const string RecipientUpdatedGrantedPaymentMethod = "recipient_updated_granted_payment_method";

	public const string RefundFailed = "refund_failed";

	public const string SubscriptionBillingSkipped = "subscription_billing_skipped";

	public const string SubscriptionCanceled = "subscription_canceled";

	public const string SubscriptionExpired = "subscription_expired";

	public const string SubscriptionChargedSuccessfully = "subscription_charged_successfully";

	public const string SubscriptionChargedUnsuccessfully = "subscription_charged_unsuccessfully";

	public const string SubscriptionTrialEnded = "subscription_trial_ended";

	public const string SubscriptionWentActive = "subscription_went_active";

	public const string SubscriptionWentPastDue = "subscription_went_past_due";

	public const string TransactionDisbursed = "transaction_disbursed";

	public const string TransactionRetried = "transaction_retried";

	public const string TransactionReviewed = "transaction_reviewed";

	public const string TransactionSettled = "transaction_settled";

	public const string TransactionSettlementDeclined = "transaction_settlement_declined";
}
