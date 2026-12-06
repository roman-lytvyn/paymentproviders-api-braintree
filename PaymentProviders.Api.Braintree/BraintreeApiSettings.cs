namespace PaymentProviders.Api.Braintree;

/// <summary>Connection settings of a <see cref="BraintreeApiClient"/>.</summary>
public class BraintreeApiSettings
{
	/// <summary>Public key of the API key pair.</summary>
	public string PublicKey { get; set; } = null!;

	/// <summary>Private key of the API key pair.</summary>
	public string PrivateKey { get; set; } = null!;

	public BraintreeEnvironment Environment { get; set; } = BraintreeEnvironment.Sandbox;

	/// <summary>
	/// Version of the API as a date, sent as <c>Braintree-Version</c>. Braintree recommends the date the integration
	/// was written.
	/// </summary>
	public string ApiVersion { get; set; } = "2026-11-10";

	/// <summary>How long to wait for an answer. Braintree recommends 60 seconds, the value used when not set otherwise.</summary>
	public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(60);
}
