namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ThreeDSecureAuthenticationTransactionType</c> enum.</summary>
public static class ThreeDSecureAuthenticationTransactionType
{
	public const string AddCard = "ADD_CARD";

	public const string CardholderVerification = "CARDHOLDER_VERIFICATION";

	public const string DelayedShipment = "DELAYED_SHIPMENT";

	public const string Installment = "INSTALLMENT";

	public const string MaintainCard = "MAINTAIN_CARD";

	public const string Payment = "PAYMENT";

	public const string PaymentWithMultipleMerchants = "PAYMENT_WITH_MULTIPLE_MERCHANTS";

	public const string Recurring = "RECURRING";

	public const string SplitShipment = "SPLIT_SHIPMENT";
}
