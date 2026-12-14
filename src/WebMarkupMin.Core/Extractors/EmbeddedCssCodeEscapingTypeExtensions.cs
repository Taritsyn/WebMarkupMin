namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Extensions for enumeration type containing the types of embedded CSS code escaping
	/// </summary>
	internal static class EmbeddedCssCodeEscapingTypeExtensions
	{
		/// <summary>
		/// Checks whether the CSS escaping type based on HTML comment
		/// </summary>
		/// <param name="source">CSS escaping type</param>
		/// <returns>Result of check (<c>true</c> - is HTML comment; <c>false</c> - is not HTML comment)</returns>
		public static bool IsHtmlComment(this EmbeddedCssCodeEscapingType source)
		{
			bool result = source == EmbeddedCssCodeEscapingType.HtmlComment;

			return result;
		}

		/// <summary>
		/// Checks whether the CSS escaping type based on CDATA section
		/// </summary>
		/// <param name="source">CSS escaping type</param>
		/// <returns>Result of check (<c>true</c> - is CDATA section; <c>false</c> - is not CDATA section)</returns>
		public static bool IsCdataSection(this EmbeddedCssCodeEscapingType source)
		{
			bool result = source == EmbeddedCssCodeEscapingType.CdataSection
				|| source == EmbeddedCssCodeEscapingType.CssCdataSection
				|| source == EmbeddedCssCodeEscapingType.CssMaxCompatibleCdataSection
				;

			return result;
		}
	}
}