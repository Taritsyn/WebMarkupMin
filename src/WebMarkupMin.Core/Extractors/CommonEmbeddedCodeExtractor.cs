using System;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Extractors
{
	/// <summary>
	/// Common embedded code extractor
	/// </summary>
	internal sealed class CommonEmbeddedCodeExtractor : EmbeddedCodeExtractorBase<CommonEmbeddedCodeEscapingType>
	{
		/// <summary>
		/// Instance of the common embedded code extractor
		/// </summary>
		private static readonly Lazy<CommonEmbeddedCodeExtractor> _instance = new(
			() => new CommonEmbeddedCodeExtractor());

		/// <summary>
		/// Gets a instance of the common embedded code extractor
		/// </summary>
		public static CommonEmbeddedCodeExtractor Instance
		{
			get { return _instance.Value; }
		}


		/// <summary>
		/// Private constructor
		/// </summary>
		private CommonEmbeddedCodeExtractor()
		{ }


		/// <inheritdoc/>
		public override bool TryExtract(string rawCode, out CommonEmbeddedCodeEscapingType escapingType,
			out string code, out SourceCodeNodeCoordinates codeCoordinates)
		{
			escapingType = CommonEmbeddedCodeEscapingType.None;
			code = rawCode;
			codeCoordinates = SourceCodeNodeCoordinates.Empty;

			if (string.IsNullOrWhiteSpace(code))
			{
				return false;
			}

			if (_beginCdataSectionRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _beginCdataSectionRegex, _endCdataSectionRegex, out code,
					out codeCoordinates))
				{
					escapingType = CommonEmbeddedCodeEscapingType.CdataSection;
				}
			}
			else if (_beginHtmlCommentRegex.IsMatch(rawCode))
			{
				if (TryRemovePrefixAndPostfix(rawCode, _beginHtmlCommentRegex, _endHtmlCommentRegex, out code,
					out codeCoordinates))
				{
					escapingType = CommonEmbeddedCodeEscapingType.HtmlComment;
				}
			}

			bool result = escapingType != CommonEmbeddedCodeEscapingType.None;

			return result;
		}
	}
}