namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>LegacyIdType</c> enum.</summary>
public static class LegacyIdType
{
	public const string Customer = "CUSTOMER";

	public const string Dispute = "DISPUTE";

	public const string MerchantAccountApplication = "MERCHANT_ACCOUNT_APPLICATION";

	public const string PaymentContext = "PAYMENT_CONTEXT";

	public const string PaymentMethod = "PAYMENT_METHOD";

	public const string RecurringBillingSubscription = "RECURRING_BILLING_SUBSCRIPTION";

	public const string RecurringBillingSubscriptionPlan = "RECURRING_BILLING_SUBSCRIPTION_PLAN";

	public const string RecurringBillingSubscriptionPlanAddOn = "RECURRING_BILLING_SUBSCRIPTION_PLAN_ADD_ON";

	public const string RecurringBillingSubscriptionPlanDiscount = "RECURRING_BILLING_SUBSCRIPTION_PLAN_DISCOUNT";

	public const string Refund = "REFUND";

	public const string Transaction = "TRANSACTION";

	public const string UsBankAccountVerification = "US_BANK_ACCOUNT_VERIFICATION";

	public const string Verification = "VERIFICATION";
}
