using System.Reflection;
using System.Text.RegularExpressions;

namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>Names the operations of the client the way the endpoint report lists them: <c>mutation createCustomer</c>.</summary>
public static class Operations
{
	private static readonly Regex Header = new(@"(?<kind>query|mutation) \w+[^{]*\{\s*(?<field>\w+)(?:\s*\{\s*(?<inner>\w+))?", RegexOptions.Compiled);

	/// <summary>The operation a GraphQL document, or a request body holding one, sends; null when it holds none.</summary>
	public static string? Of(string text)
	{
		var match = Header.Match(text);
		if (!match.Success)
			return null;

		var field = match.Groups["field"].Value;
		if (field == "report" && match.Groups["inner"].Success)
			field = "report." + match.Groups["inner"].Value;
		return $"{match.Groups["kind"].Value} {field}";
	}

	/// <summary>Every operation the client has a document for.</summary>
	public static IReadOnlyList<string> All() =>
		typeof(BraintreeApiClient).Assembly.GetTypes()
			.Where(type => type.Namespace == "PaymentProviders.Api.Braintree.Documents" && type.IsAbstract && type.IsSealed)
			.SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
			.Where(field => field.IsLiteral && field.FieldType == typeof(string))
			.Select(field => (string)field.GetRawConstantValue()!)
			.Where(value => value.StartsWith("query ", StringComparison.Ordinal) || value.StartsWith("mutation ", StringComparison.Ordinal))
			.Select(value => Of(value)!)
			.Distinct()
			.OrderBy(operation => operation.Split(' ')[1], StringComparer.Ordinal)
			.ToList();
}
