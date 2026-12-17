namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PayPalBillingAgreementChargePattern</c> enum.</summary>
public static class PayPalBillingAgreementChargePattern
{
	public const string Deferred = "DEFERRED";

	public const string Immediate = "IMMEDIATE";

	public const string RecurringPostpaid = "RECURRING_POSTPAID";

	public const string RecurringPrepaid = "RECURRING_PREPAID";

	public const string ThresholdPostpaid = "THRESHOLD_POSTPAID";

	public const string ThresholdPrepaid = "THRESHOLD_PREPAID";
}
