using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureLookupTransactionInformationInput</c> input.</summary>
public class ThreeDSecureLookupTransactionInformationInput
{
	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("shippingMethod")]
	public string? ShippingMethod { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("shippingAddress")]
	public ThreeDSecureLookupShippingAddressInput? ShippingAddress { get; set; }

	[JsonProperty("workPhoneNumber")]
	public string? WorkPhoneNumber { get; set; }

	[JsonProperty("transactionType")]
	public string? TransactionType { get; set; }

	[JsonProperty("deliveryTimeframe")]
	public string? DeliveryTimeframe { get; set; }

	[JsonProperty("deliveryEmail")]
	public string? DeliveryEmail { get; set; }

	[JsonProperty("shippingType")]
	public string? ShippingType { get; set; }

	[JsonProperty("productCode")]
	public string? ProductCode { get; set; }

	[JsonProperty("reorderIndicator")]
	public bool? ReorderIndicator { get; set; }

	[JsonProperty("preorderIndicator")]
	public bool? PreorderIndicator { get; set; }

	[JsonProperty("preorderDate")]
	public string? PreorderDate { get; set; }

	[JsonProperty("giftCardAmount")]
	public string? GiftCardAmount { get; set; }

	[JsonProperty("giftCardCurrencyCode")]
	public string? GiftCardCurrencyCode { get; set; }

	[JsonProperty("giftCardCount")]
	public long? GiftCardCount { get; set; }

	[JsonProperty("accountCreatedDuringTransaction")]
	public bool? AccountCreatedDuringTransaction { get; set; }

	[JsonProperty("accountCreateDate")]
	public string? AccountCreateDate { get; set; }

	[JsonProperty("accountChangedDuringTransaction")]
	public bool? AccountChangedDuringTransaction { get; set; }

	[JsonProperty("accountChangeDate")]
	public string? AccountChangeDate { get; set; }

	[JsonProperty("accountPasswordChangedDuringTransaction")]
	public bool? AccountPasswordChangedDuringTransaction { get; set; }

	[JsonProperty("accountPasswordChangeDate")]
	public string? AccountPasswordChangeDate { get; set; }

	[JsonProperty("firstUseOfShippingAddress")]
	public bool? FirstUseOfShippingAddress { get; set; }

	[JsonProperty("shippingAddressFirstUsageDate")]
	public string? ShippingAddressFirstUsageDate { get; set; }

	[JsonProperty("transactionCountDay")]
	public long? TransactionCountDay { get; set; }

	[JsonProperty("transactionCountYear")]
	public long? TransactionCountYear { get; set; }

	[JsonProperty("addCardAttempts")]
	public long? AddCardAttempts { get; set; }

	[JsonProperty("accountPurchases")]
	public long? AccountPurchases { get; set; }

	[JsonProperty("suspiciousActivityObserved")]
	public bool? SuspiciousActivityObserved { get; set; }

	[JsonProperty("accountNameMatchesShippingName")]
	public bool? AccountNameMatchesShippingName { get; set; }

	[JsonProperty("paymentMethodAddedDuringTransaction")]
	public bool? PaymentMethodAddedDuringTransaction { get; set; }

	[JsonProperty("paymentMethodAddedToAccountDate")]
	public string? PaymentMethodAddedToAccountDate { get; set; }

	[JsonProperty("acsWindowSize")]
	public string? AcsWindowSize { get; set; }

	[JsonProperty("sdkMaxTimeout")]
	public long? SdkMaxTimeout { get; set; }

	[JsonProperty("billingAddressMatchesShippingAddress")]
	public bool? BillingAddressMatchesShippingAddress { get; set; }

	[JsonProperty("accountId")]
	public string? AccountId { get; set; }

	[JsonProperty("ipAddress")]
	public string? IpAddress { get; set; }

	[JsonProperty("orderDescription")]
	public string? OrderDescription { get; set; }

	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("browserInformation")]
	public ThreeDSecureLookupBrowserInformationInput? BrowserInformation { get; set; }

	[JsonProperty("installment")]
	public long? Installment { get; set; }

	[JsonProperty("purchaseDate")]
	public string? PurchaseDate { get; set; }

	[JsonProperty("recurringEnd")]
	public string? RecurringEnd { get; set; }

	[JsonProperty("recurringFrequency")]
	public long? RecurringFrequency { get; set; }

	[JsonProperty("deviceChannel")]
	public string? DeviceChannel { get; set; }
}
