namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Extensions for enumeration type containing the types of embedded JavaScript code escaping
	/// </summary>
	internal static class EmbeddedJsCodeEscapingTypeExtensions
	{
		/// <summary>
		/// Checks whether the JavaScript escaping type based on HTML comment
		/// </summary>
		/// <param name="source">JavaScript escaping type</param>
		/// <returns>Result of check (<c>true</c> - is HTML comment; <c>false</c> - is not HTML comment)</returns>
		public static bool IsHtmlComment(this EmbeddedJsCodeEscapingType source)
		{
			bool result = source == EmbeddedJsCodeEscapingType.JsHtmlComment;

			return result;
		}

		/// <summary>
		/// Checks whether the JavaScript escaping type based on CDATA section
		/// </summary>
		/// <param name="source">JavaScript escaping type</param>
		/// <returns>Result of check (<c>true</c> - is CDATA section; <c>false</c> - is not CDATA section)</returns>
		public static bool IsCdataSection(this EmbeddedJsCodeEscapingType source)
		{
			bool result = source == EmbeddedJsCodeEscapingType.CdataSection
				|| source == EmbeddedJsCodeEscapingType.JsCdataSection
				|| source == EmbeddedJsCodeEscapingType.JsMaxCompatibleCdataSection
				;

			return result;
		}
	}
}