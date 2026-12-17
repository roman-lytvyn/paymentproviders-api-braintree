using System.Collections.Concurrent;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// Remembers every operation the tests send and whether Braintree carried it out. Braintree answers 200 also for a
/// call that failed, so the answer is read for <c>errors</c>.
/// </summary>
public sealed class EndpointRecorder : DelegatingHandler
{
	public static ConcurrentQueue<(string Operation, int Status, bool Succeeded)> Calls { get; } = new();

	public EndpointRecorder() : base(new PacedHandler(new HttpClientHandler()))
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		string? operation = null;
		if (request.Content != null)
		{
			await request.Content.LoadIntoBufferAsync();
			operation = Operations.Of(await request.Content.ReadAsStringAsync());
		}

		var response = await base.SendAsync(request, cancellationToken);
		if (operation != null)
		{
			await response.Content.LoadIntoBufferAsync();
			Calls.Enqueue((operation, (int)response.StatusCode, Succeeded(await response.Content.ReadAsStringAsync(), response.IsSuccessStatusCode)));
		}
		return response;
	}

	private static bool Succeeded(string body, bool httpSuccess)
	{
		if (!httpSuccess)
			return false;
		try
		{
			var errors = JObject.Parse(body)["errors"] as JArray;
			return errors == null || errors.Count == 0;
		}
		catch (Newtonsoft.Json.JsonException)
		{
			return false;
		}
	}
}
