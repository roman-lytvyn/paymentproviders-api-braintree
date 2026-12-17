using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>
/// Verifies and reads Braintree webhooks the way the official Braintree SDK does. Braintree posts the form fields
/// <c>bt_signature</c> and <c>bt_payload</c>; endpoints are added in the Braintree control panel.
/// </summary>
public class BraintreeWebhook
{
	private static readonly Regex PayloadCharacters = new("^[A-Za-z0-9+=/\n]+\\z", RegexOptions.Compiled);

	private static readonly Regex ChallengeCharacters = new("^[a-f0-9]{20,32}\\z", RegexOptions.Compiled);

	private readonly string _publicKey;

	private readonly byte[] _signingKey;

	public BraintreeWebhook(string publicKey, string privateKey)
	{
		_publicKey = publicKey ?? throw new ArgumentNullException(nameof(publicKey));
		if (privateKey == null)
			throw new ArgumentNullException(nameof(privateKey));

		using var sha1 = SHA1.Create();
		_signingKey = sha1.ComputeHash(Encoding.UTF8.GetBytes(privateKey));
	}

	/// <summary>Whether the payload was signed with the private key of this pair.</summary>
	/// <param name="signature">The <c>bt_signature</c> field.</param>
	/// <param name="payload">The <c>bt_payload</c> field, unchanged.</param>
	public bool Verify(string? signature, string? payload)
	{
		if (signature == null || payload == null || !PayloadCharacters.IsMatch(payload))
			return false;

		// The field lists "publicKey|signature" pairs, one for every key of the account that signs.
		var received = signature.Split('&')
			.Select(pair => pair.Split('|'))
			.FirstOrDefault(pair => pair.Length > 1 && pair[0] == _publicKey)?[1];

		return received != null && (Matches(received, Hash(payload)) || Matches(received, Hash(payload + "\n")));
	}

	/// <summary>Verifies and reads a notification. <c>null</c> when the signature does not match or the payload cannot be read.</summary>
	/// <param name="signature">The <c>bt_signature</c> field.</param>
	/// <param name="payload">The <c>bt_payload</c> field, unchanged.</param>
	public BraintreeWebhookNotification? Parse(string? signature, string? payload)
	{
		if (!Verify(signature, payload))
			return null;

		try
		{
			var xml = Encoding.UTF8.GetString(Convert.FromBase64String(payload!));
			var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
			using var reader = XmlReader.Create(new StringReader(xml), settings);
			var root = XDocument.Load(reader).Root;
			return root == null ? null : BraintreeWebhookNotificationReader.Read(root);
		}
		catch (Exception ex) when (ex is FormatException or XmlException)
		{
			return null;
		}
	}

	/// <summary>
	/// The text to answer with when Braintree checks a new endpoint by sending <c>bt_challenge</c>. <c>null</c> when the
	/// challenge does not have the expected form.
	/// </summary>
	public string? AnswerChallenge(string? challenge) =>
		challenge != null && ChallengeCharacters.IsMatch(challenge) ? _publicKey + "|" + Hash(challenge) : null;

	private string Hash(string text)
	{
		using var hmac = new HMACSHA1(_signingKey);
		return string.Concat(hmac.ComputeHash(Encoding.UTF8.GetBytes(text)).Select(value => value.ToString("x2")));
	}

	/// <summary>Compares in a time that does not depend on where the texts differ.</summary>
	private static bool Matches(string received, string expected)
	{
		if (received.Length != expected.Length)
			return false;

		var difference = 0;
		for (var index = 0; index < expected.Length; index++)
			difference |= received[index] ^ expected[index];
		return difference == 0;
	}
}
