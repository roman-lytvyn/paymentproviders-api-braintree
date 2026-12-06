using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreatePayPalBillingAgreementInput</c> input.</summary>
public class CreatePayPalBillingAgreementInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("cancelUrl")]
	public string? CancelUrl { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("email")]
	public string? Email { get; set; }

	[JsonProperty("offerPayPalCredit")]
	public bool? OfferPayPalCredit { get; set; }

	[JsonProperty("recurringBillingPlan")]
	public PayPalRecurringBillingPlanInput? RecurringBillingPlan { get; set; }

	[JsonProperty("paypalRiskCorrelationId")]
	public string? PaypalRiskCorrelationId { get; set; }

	[JsonProperty("paypalExperienceProfile")]
	public PayPalBillingAgreementExperienceProfileInput? PaypalExperienceProfile { get; set; }

	[JsonProperty("shippingAddress")]
	public AddressInput? ShippingAddress { get; set; }

	[JsonProperty("paypalProductAttributes")]
	public PayPalProductAttributesInput? PaypalProductAttributes { get; set; }

	[JsonProperty("customerSessionId")]
	public string? CustomerSessionId { get; set; }

	[JsonProperty("appSwitchContext")]
	public PayPalAppSwitchContextInput? AppSwitchContext { get; set; }
}
