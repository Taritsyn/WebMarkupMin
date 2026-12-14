namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Extensions for enumeration type containing the common types of embedded code escaping
	/// </summary>
	internal static class CommonEmbeddedCodeEscapingTypeExtensions
	{
		/// <summary>
		/// Checks whether the common escaping type is HTML comment
		/// </summary>
		/// <param name="source">Common escaping type</param>
		/// <returns>Result of check (<c>true</c> - is HTML comment; <c>false</c> - is not HTML comment)</returns>
		public static bool IsHtmlComment(this CommonEmbeddedCodeEscapingType source)
		{
			bool result = source == CommonEmbeddedCodeEscapingType.HtmlComment;

			return result;
		}

		/// <summary>
		/// Checks whether the escaping type is CDATA section
		/// </summary>
		/// <param name="source">Common escaping type</param>
		/// <returns>Result of check (<c>true</c> - is CDATA section; <c>false</c> - is not CDATA section)</returns>
		public static bool IsCdataSection(this CommonEmbeddedCodeEscapingType source)
		{
			bool result = source == CommonEmbeddedCodeEscapingType.CdataSection;

			return result;
		}
	}
}