using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethodDetails</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class PaymentMethodDetails
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("actionName")]
	public string? ActionName { get; set; }

	[JsonProperty("fields")]
	public List<CustomActionsPaymentMethodField>? Fields { get; set; }

	[JsonProperty("brandCode")]
	public string? BrandCode { get; set; }

	[JsonProperty("last4")]
	public string? Last4 { get; set; }

	[JsonProperty("bin")]
	public string? Bin { get; set; }

	[JsonProperty("binData")]
	public BinRecord? BinData { get; set; }

	[JsonProperty("expirationMonth")]
	public string? ExpirationMonth { get; set; }

	[JsonProperty("expirationYear")]
	public string? ExpirationYear { get; set; }

	[JsonProperty("cardholderName")]
	public string? CardholderName { get; set; }

	[JsonProperty("uniqueNumberIdentifier")]
	public string? UniqueNumberIdentifier { get; set; }

	[JsonProperty("origin")]
	public PaymentMethodOrigin? Origin { get; set; }

	[JsonProperty("billingAddress")]
	public Address? BillingAddress { get; set; }

	[JsonProperty("threeDSecure")]
	public ThreeDSecureDetails? ThreeDSecure { get; set; }

	[JsonProperty("cardOnFileNetworkTokenized")]
	public bool? CardOnFileNetworkTokenized { get; set; }

	[JsonProperty("paymentAccountReference")]
	public string? PaymentAccountReference { get; set; }

	[JsonProperty("billingAgreementId")]
	public string? BillingAgreementId { get; set; }

	[JsonProperty("shippingAddress")]
	public Address? ShippingAddress { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("phone")]
	public string? Phone { get; set; }

	[JsonProperty("payerId")]
	public string? PayerId { get; set; }

	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }

	[JsonProperty("cobrandedCardLabel")]
	public string? CobrandedCardLabel { get; set; }

	[JsonProperty("limitedUseOrderId")]
	public string? LimitedUseOrderId { get; set; }

	[JsonProperty("selectedFinancingOption")]
	public SelectedPayPalFinancingOptionDetails? SelectedFinancingOption { get; set; }

	[JsonProperty("fundingSourceDescription")]
	public string? FundingSourceDescription { get; set; }

	[JsonProperty("vaultedBillingAgreementId")]
	public string? VaultedBillingAgreementId { get; set; }

	[JsonProperty("brand")]
	public string? Brand { get; set; }

	[JsonProperty("sourceCardLast4")]
	public string? SourceCardLast4 { get; set; }

	[JsonProperty("username")]
	public string? Username { get; set; }

	[JsonProperty("venmoUserId")]
	public string? VenmoUserId { get; set; }

	[JsonProperty("accountholderName")]
	public string? AccountholderName { get; set; }

	[JsonProperty("accountType")]
	public string? AccountType { get; set; }

	[JsonProperty("ownershipType")]
	public string? OwnershipType { get; set; }

	[JsonProperty("bankName")]
	public string? BankName { get; set; }

	[JsonProperty("routingNumber")]
	public string? RoutingNumber { get; set; }

	[JsonProperty("verified")]
	public bool? Verified { get; set; }

	[JsonProperty("achMandate")]
	public UsBankAccountAchMandate? AchMandate { get; set; }

	[JsonProperty("merchantOrPartnerCustomerId")]
	public string? MerchantOrPartnerCustomerId { get; set; }

	[JsonProperty("bankReferenceToken")]
	public string? BankReferenceToken { get; set; }

	[JsonProperty("mandateType")]
	public string? MandateType { get; set; }
}
