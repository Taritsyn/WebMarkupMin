using System.Runtime.CompilerServices;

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
			if (firstChar.IsHtmlTagNameFirstChar())
			{
				tagNameLength++;

				char nextChar = context.PeekNextChar();
				while (nextChar.IsLetterOrDigit()
					|| nextChar == '-' || nextChar == '_' || nextChar == ':' || nextChar == '.'
					|| nextChar.IsNumber() || nextChar.IsSurrogate())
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

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsHtmlTagNameFirstChar(this char source)
		{
			return source.IsAsciiLetter();
		}
	}
}