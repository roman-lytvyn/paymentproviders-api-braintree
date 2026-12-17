namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ThreeDSecureMerchantInitiatedRequestType</c> enum.</summary>
public static class ThreeDSecureMerchantInitiatedRequestType
{
	public const string DelayedShipment = "DELAYED_SHIPMENT";

	public const string Installment = "INSTALLMENT";

	public const string PaymentWithMultipleMerchants = "PAYMENT_WITH_MULTIPLE_MERCHANTS";

	public const string Recurring = "RECURRING";

	public const string SplitShipment = "SPLIT_SHIPMENT";
}
