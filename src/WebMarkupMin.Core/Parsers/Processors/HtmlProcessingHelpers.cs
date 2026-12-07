using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	internal static class HtmlProcessingHelpers
	{
		public static bool ProcessTagName(InnerMarkupParsingContext context, out string tagName)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			tagName = string.Empty;
			int tagNameLength = 0;

			char firstChar = context.PeekCurrentChar();
			if (firstChar.IsAlpha())
			{
				tagNameLength++;

				char nextChar = context.PeekNextChar();
				while (nextChar.IsAlphaNumeric() || nextChar == '-' || nextChar == '_' || nextChar == ':')
				{
					tagNameLength++;
					nextChar = context.PeekNextChar();
				}

				tagName = content.Substring(currentPosition, tagNameLength);

				context.IncreasePosition(tagNameLength);
				isProcessed = true;
			}

			return isProcessed;
		}
	}
}