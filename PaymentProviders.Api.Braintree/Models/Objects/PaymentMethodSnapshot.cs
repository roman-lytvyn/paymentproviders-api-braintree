using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethodSnapshot</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class PaymentMethodSnapshot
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

	[JsonProperty("authorizationId")]
	public string? AuthorizationId { get; set; }

	[JsonProperty("captureId")]
	public string? CaptureId { get; set; }

	[JsonProperty("customField")]
	public string? CustomField { get; set; }

	[JsonProperty("payer")]
	public PayPalAccountDetails? Payer { get; set; }

	[JsonProperty("payee")]
	public PayPalAccountDetails? Payee { get; set; }

	[JsonProperty("payerStatus")]
	public string? PayerStatus { get; set; }

	[JsonProperty("paymentId")]
	public string? PaymentId { get; set; }

	[JsonProperty("sellerProtectionStatus")]
	public string? SellerProtectionStatus { get; set; }

	[JsonProperty("taxId")]
	public string? TaxId { get; set; }

	[JsonProperty("taxIdType")]
	public string? TaxIdType { get; set; }

	[JsonProperty("transactionFee")]
	public MonetaryAmount? TransactionFee { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("appUsedForScanning")]
	public string? AppUsedForScanning { get; set; }

	[JsonProperty("recipientEmail")]
	public string? RecipientEmail { get; set; }

	[JsonProperty("recipientPhone")]
	public Phone? RecipientPhone { get; set; }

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

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("implicitlyVaultedPaymentMethodId")]
	public string? ImplicitlyVaultedPaymentMethodId { get; set; }

	[JsonProperty("creditCard")]
	public CreditCardDetails? CreditCard { get; set; }

	[JsonProperty("networkTransactionId")]
	public string? NetworkTransactionId { get; set; }

	[JsonProperty("acquirerReferenceNumber")]
	public string? AcquirerReferenceNumber { get; set; }

	[JsonProperty("processedWithCardOnFileNetworkToken")]
	public bool? ProcessedWithCardOnFileNetworkToken { get; set; }

	[JsonProperty("accountBalance")]
	public MonetaryAmount? AccountBalance { get; set; }

	[JsonProperty("accountUpdaterDetails")]
	public AccountUpdaterDetails? AccountUpdaterDetails { get; set; }

	[JsonProperty("usBankAccount")]
	public UsBankAccountDetails? UsBankAccount { get; set; }

	[JsonProperty("achType")]
	public string? AchType { get; set; }

	[JsonProperty("requestedAchType")]
	public string? RequestedAchType { get; set; }
}
