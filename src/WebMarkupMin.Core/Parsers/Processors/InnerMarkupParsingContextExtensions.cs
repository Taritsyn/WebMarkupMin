using System;
using System.Runtime.CompilerServices;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// Extensions for the inner markup parsing context
	/// </summary>
	internal static class InnerMarkupParsingContextExtensions
	{
		public static bool ProcessWhitespace(this InnerMarkupParsingContext context)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;

			int nonWhitespaceCharPosition = content.IndexOfNonWhitespace(currentPosition,
				context.RemainderLength);
			if (nonWhitespaceCharPosition != -1)
			{
				int whitespaceLength = nonWhitespaceCharPosition - currentPosition;
				if (whitespaceLength > 0)
				{
					context.IncreasePosition(whitespaceLength);
					isProcessed = true;
				}
			}

			return isProcessed;
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool ProcessChar(this InnerMarkupParsingContext context, char searchChar)
		{
			bool isProcessed = false;

			if (context.PeekCurrentChar() == searchChar)
			{
				context.IncreasePosition(1);
				isProcessed = true;
			}

			return isProcessed;
		}

		public static bool ProcessString(this InnerMarkupParsingContext context, string searchString, bool caseSensitive,
			out string foundString)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			StringComparison comparisonType = caseSensitive ?
				StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
			foundString = string.Empty;

			int searchStringLength = searchString.Length;
			int searchStringPosition = content.IndexOf(searchString, currentPosition, searchStringLength,
				comparisonType);

			if (searchStringPosition == currentPosition)
			{
				foundString = content.Substring(searchStringPosition, searchStringLength);

				context.IncreasePosition(searchStringLength);
				isProcessed = true;
			}

			return isProcessed;
		}

		public static bool ProcessQuotedString(this InnerMarkupParsingContext context, out string unquotedString,
			out char quoteChar)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			unquotedString = string.Empty;
			quoteChar = '\0';

			char currentChar = context.PeekCurrentChar();
			if (currentChar == '"' || currentChar == '\'')
			{
				char beginQuoteChar = currentChar;
				int beginQuotePosition = currentPosition;
				int endQuotePosition = content.IndexOf(beginQuoteChar, beginQuotePosition + 1);

				if (endQuotePosition != -1)
				{
					int quotedStringLength = endQuotePosition - beginQuotePosition + 1;
					const int quoteCharCount = 2;

					if (quotedStringLength > quoteCharCount)
					{
						int unquotedStringPosition = beginQuotePosition + 1;
						int unquotedStringLength = quotedStringLength - quoteCharCount;

						unquotedString = content.Substring(unquotedStringPosition, unquotedStringLength);
					}

					quoteChar = beginQuoteChar;

					context.IncreasePosition(quotedStringLength);
					isProcessed = true;
				}
			}

			return isProcessed;
		}
	}
}