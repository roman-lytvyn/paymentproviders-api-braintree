namespace PaymentProviders.Api.Braintree;

/// <summary>Braintree environment a pair of API keys belongs to.</summary>
public enum BraintreeEnvironment
{
	/// <summary>Test data, <c>payments.sandbox.braintree-api.com</c>.</summary>
	Sandbox,

	/// <summary>Real payments, <c>payments.braintree-api.com</c>.</summary>
	Production
}
