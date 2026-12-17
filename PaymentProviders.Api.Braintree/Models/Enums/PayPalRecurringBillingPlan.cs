namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PayPalRecurringBillingPlan</c> enum.</summary>
public static class PayPalRecurringBillingPlan
{
	public const string Installment = "INSTALLMENT";

	public const string Recurring = "RECURRING";

	public const string Subscription = "SUBSCRIPTION";

	public const string Unscheduled = "UNSCHEDULED";
}
