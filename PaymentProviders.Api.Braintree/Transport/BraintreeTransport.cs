using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Braintree.Transport;

/// <summary>Sends GraphQL requests and reads the answers.</summary>
internal sealed class BraintreeTransport
{
	internal static readonly JsonSerializerSettings JsonSettings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		DateParseHandling = DateParseHandling.None,
		FloatParseHandling = FloatParseHandling.Decimal
	};

	private const string Address = "/graphql";

	// Default selections rename a field as name_as_TypeName when types of a union declare it differently.
	private static readonly Regex Alias = new("^(.+?)_as_[A-Z][A-Za-z0-9]*$", RegexOptions.Compiled);

	private readonly HttpClient _client;

	public BraintreeTransport(HttpClient client) => _client = client;

	/// <summary>Runs one root field and reads its value.</summary>
	public Task<BraintreeResponse<T>> ExecuteAsync<T>(string field, string header, string? selection,
		IDictionary<string, object?>? variables, BraintreeRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		var request = Request(Json(Body(Document(header, selection, requestOptions), Variables(variables))));
		return SendAsync<T>(request, data => Value(data, field, selection), cancellationToken);
	}

	public static string Document(string header, string? selection, BraintreeRequestOptions? requestOptions) =>
		selection == null ? header : header + " {\n" + (requestOptions?.Selection ?? selection) + "\n} }";

	public static JObject Body(string document, JToken? variables)
	{
		var body = new JObject { ["query"] = document.Replace("\r\n", "\n") };
		if (variables != null)
			body["variables"] = variables;
		return body;
	}

	public static string Json(JToken body) => body.ToString(Formatting.None);

	public static JToken Token(object value) => JToken.FromObject(value, JsonSerializer.Create(JsonSettings));

	public static StringContent JsonContent(string json) => new(json, Encoding.UTF8, "application/json");

	public static HttpRequestMessage Request(string json) => new(HttpMethod.Post, Address) { Content = JsonContent(json) };

	public static HttpRequestMessage Request(HttpContent content) => new(HttpMethod.Post, Address) { Content = content };

	/// <summary>Sends a request and takes the value out of <c>data</c> with <paramref name="read"/>.</summary>
	public async Task<BraintreeResponse<T>> SendAsync<T>(HttpRequestMessage request, Func<JObject, JToken?> read,
		CancellationToken cancellationToken)
	{
		using (request)
		{
			using var response = await _client.SendAsync(request, cancellationToken).ConfigureAwait(false);
			var body = response.Content == null ? "" : await response.Content.ReadAsStringAsync().ConfigureAwait(false);

			var result = new BraintreeResponse<T> { StatusCode = response.StatusCode };
			var json = ReadObject(body);
			result.RequestId = Text((json?["extensions"] as JObject)?["requestId"]);

			try
			{
				if (json?["errors"] is JArray errors && errors.Count > 0)
				{
					var list = errors.ToObject<List<BraintreeGraphQLError>>(JsonSerializer.Create(JsonSettings))!;
					result.Error = new BraintreeError { Errors = list, Message = list[0].Message };
				}

				// A failed call can still carry the part of the data that was produced.
				if (json?["data"] is JObject data)
				{
					var value = read(data);
					if (value != null && value.Type != JTokenType.Null)
						result.Value = value.ToObject<T>(JsonSerializer.Create(JsonSettings));
				}
				else if (result.Error == null)
				{
					result.Error = Unreadable(string.IsNullOrWhiteSpace(body) ? response.StatusCode.ToString() : body);
				}
			}
			catch (JsonException ex)
			{
				result.Error ??= Unreadable(ex.Message);
			}

			if (!response.IsSuccessStatusCode)
				result.Error ??= Unreadable(string.IsNullOrWhiteSpace(body) ? response.StatusCode.ToString() : body);

			return result;
		}
	}

	private static JToken? Value(JObject data, string field, string? selection)
	{
		var value = data[field];
		return selection == null || value == null ? value : WithoutAliases(value);
	}

	internal static JToken WithoutAliases(JToken token)
	{
		if (token is JArray array)
			return new JArray(array.Select(WithoutAliases));
		if (token is not JObject source)
			return token.DeepClone();

		var result = new JObject();
		foreach (var property in source.Properties())
		{
			var match = Alias.Match(property.Name);
			result[match.Success ? match.Groups[1].Value : property.Name] = WithoutAliases(property.Value);
		}

		return result;
	}

	private static JObject? Variables(IDictionary<string, object?>? variables)
	{
		if (variables == null)
			return null;

		var result = new JObject();
		foreach (var variable in variables.Where(variable => variable.Value != null))
			result[variable.Key] = Token(variable.Value!);
		return result;
	}

	private static JObject? ReadObject(string body)
	{
		try
		{
			return string.IsNullOrWhiteSpace(body) ? null : JsonConvert.DeserializeObject<JObject>(body, JsonSettings);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static string? Text(JToken? token) => token == null || token.Type == JTokenType.Null ? null : token.ToString();

	private static BraintreeError Unreadable(string message) => new() { Message = message };
}
