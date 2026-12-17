using System.Collections.Generic;

using WebMarkupMin.Core.Parsers;

namespace WebMarkupMin.Core.Determiners
{
	/// <summary>
	/// Embedded style type determiner
	/// </summary>
	internal sealed class EmbeddedStyleTypeDeterminer : EmbeddedCodeTypeDeterminerBase
	{
		/// <summary>
		/// Gets a type of embedded style
		/// </summary>
		/// <param name="attributes">List of HTML attributes</param>
		/// <returns>Type of embedded style</returns>
		public EmbeddedCodeType GetEmbeddedStyleType(List<HtmlAttribute> attributes)
		{
			EmbeddedCodeType codeType = EmbeddedCodeType.Unknown;
			string contentType = GetContentType(attributes, ContentTypeConstants.Css);

			if (contentType == ContentTypeConstants.Css)
			{
				codeType = EmbeddedCodeType.Css;
			}

			return codeType;
		}
	}
}