using System.Collections.Generic;

using WebMarkupMin.Core.Parsers;

namespace WebMarkupMin.Core.Determiners
{
	/// <summary>
	/// Base class of the embedded code type determiner
	/// </summary>
	internal abstract class EmbeddedCodeTypeDeterminerBase
	{
		protected static string GetContentType(List<HtmlAttribute> attributes)
		{
			return GetContentType(attributes, string.Empty);
		}

		protected static string GetContentType(List<HtmlAttribute> attributes, string defaultValue)
		{
			string processedContentType = defaultValue;

			if (attributes.TryGetValueByNameInLowercase("type", out string contentType))
			{
				processedContentType = !string.IsNullOrWhiteSpace(contentType) ?
					contentType.Trim().ToLowerInvariant() : defaultValue;
			}

			return processedContentType;
		}
	}
}