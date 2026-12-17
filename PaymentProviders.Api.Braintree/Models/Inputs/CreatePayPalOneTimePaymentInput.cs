using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreatePayPalOneTimePaymentInput</c> input.</summary>
public class CreatePayPalOneTimePaymentInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmountInput? Amount { get; set; }

	[JsonProperty("cancelUrl")]
	public string? CancelUrl { get; set; }

	[JsonProperty("intent")]
	public string? Intent { get; set; }

	[JsonProperty("lineItems")]
	public List<PayPalLineItemInput>? LineItems { get; set; }

	[JsonProperty("offerPayLater")]
	public bool? OfferPayLater { get; set; }

	[JsonProperty("offerPayPalCredit")]
	public bool? OfferPayPalCredit { get; set; }

	[JsonProperty("payerEmail")]
	public string? PayerEmail { get; set; }

	[JsonProperty("paypalRiskCorrelationId")]
	public string? PaypalRiskCorrelationId { get; set; }

	[JsonProperty("paypalExperienceProfile")]
	public PayPalExperienceProfileInput? PaypalExperienceProfile { get; set; }

	[JsonProperty("requestBillingAgreement")]
	public bool? RequestBillingAgreement { get; set; }

	[JsonProperty("billingAgreementDescription")]
	public string? BillingAgreementDescription { get; set; }

	[JsonProperty("recipientEmail")]
	public string? RecipientEmail { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("shippingAddress")]
	public AddressInput? ShippingAddress { get; set; }

	[JsonProperty("shippingOptions")]
	public List<PayPalShippingOptionInput>? ShippingOptions { get; set; }

	[JsonProperty("shippingCallbackUrl")]
	public string? ShippingCallbackUrl { get; set; }

	[JsonProperty("customerSessionId")]
	public string? CustomerSessionId { get; set; }

	[JsonProperty("appSwitchContext")]
	public PayPalAppSwitchContextInput? AppSwitchContext { get; set; }

	[JsonProperty("amountBreakDown")]
	public PayPalAmountBreakDownInput? AmountBreakDown { get; set; }

	[JsonProperty("recurringBillingPlan")]
	public PayPalRecurringBillingPlanInput? RecurringBillingPlan { get; set; }
}
