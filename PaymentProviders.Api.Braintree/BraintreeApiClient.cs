using System.Net.Http.Headers;
using System.Text;
using PaymentProviders.Api.Braintree.Services;
using PaymentProviders.Api.Braintree.Transport;
using PaymentProviders.Api.Core;

namespace PaymentProviders.Api.Braintree;

/// <summary>
/// Entry point of the Braintree GraphQL API. Each area is a property with its operations; every call returns a
/// <see cref="BraintreeResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class BraintreeApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials and client options.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public BraintreeApiClient(BraintreeApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.PublicKey))
			throw new ArgumentException("PublicKey is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.PrivateKey))
			throw new ArgumentException("PrivateKey is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var host = settings.Environment == BraintreeEnvironment.Production
			? "payments.braintree-api.com"
			: "payments.sandbox.braintree-api.com";
		var httpClient = new HttpClient(handler)
		{
			BaseAddress = new Uri("https://" + host),
			Timeout = settings.Timeout
		};
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Braintree", typeof(BraintreeApiClient).Assembly.GetName().Version?.ToString(3)));
		var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.PublicKey + ":" + settings.PrivateKey));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		httpClient.DefaultRequestHeaders.Add("Braintree-Version", settings.ApiVersion);

		var transport = new BraintreeTransport(httpClient);
		CreateServices(transport);
		GraphQL = new GraphQLService(transport);
		Reports = new ReportsService(transport);
	}

	/// <summary>Sends any query or mutation of the API.</summary>
	public GraphQLService GraphQL { get; }

	/// <summary>Report operations.</summary>
	public ReportsService Reports { get; }

	/// <summary>Creates a client for a pair of API keys.</summary>
	public static BraintreeApiClient Create(string publicKey, string privateKey,
		BraintreeEnvironment environment = BraintreeEnvironment.Sandbox) =>
		new(new BraintreeApiSettings { PublicKey = publicKey, PrivateKey = privateKey, Environment = environment });
}
