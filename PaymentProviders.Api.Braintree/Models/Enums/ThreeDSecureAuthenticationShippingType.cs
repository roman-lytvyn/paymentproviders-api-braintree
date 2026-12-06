namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>ThreeDSecureAuthenticationShippingType</c> enum.</summary>
public static class ThreeDSecureAuthenticationShippingType
{
	public const string DigitalGoods = "DIGITAL_GOODS";

	public const string Other = "OTHER";

	public const string ShipToAddressOnFile = "SHIP_TO_ADDRESS_ON_FILE";

	public const string ShipToBillingAddress = "SHIP_TO_BILLING_ADDRESS";

	public const string ShipToOtherAddress = "SHIP_TO_OTHER_ADDRESS";

	public const string ShipToStore = "SHIP_TO_STORE";

	public const string TicketsNotShipped = "TICKETS_NOT_SHIPPED";
}
