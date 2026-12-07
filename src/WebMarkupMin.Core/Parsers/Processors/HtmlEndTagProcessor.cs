using System.Runtime.CompilerServices;

using WebMarkupMin.Core.Resources;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// HTML end tag processor
	/// </summary>
	internal static class HtmlEndTagProcessor
	{
		/// <summary>
		/// Process a end tag
		/// </summary>
		/// <param name="context">Inner markup parsing context</param>
		/// <param name="tag">Tag</param>
		/// <param name="tagLength">Length of the tag</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public static bool Process(this InnerMarkupParsingContext context, out HtmlTag tag, out int tagLength)
		{
			bool isProcessed = false;
			tag = null;
			tagLength = 0;

			context.SaveState();

			if (context.ProcessTagBeginPart() && context.ProcessTagName(out string tagName))
			{
				context.ProcessWhitespace();
				isProcessed = context.ProcessTagEndPart();

				if (isProcessed)
				{
					string tagNameInLowercase = tagName;
					if (Utils.ContainsUppercaseChars(tagName))
					{
						tagNameInLowercase = tagName.ToLowerInvariant();
					}
					tag = new HtmlTag(tagName, tagNameInLowercase, HtmlTagFlags.None);

					context.RestoreSavedState(out tagLength);
				}
				else
				{
					throw new MarkupParsingException(
						string.Format(Strings.ErrorMessage_InvalidCharactersInEndTag, tagName),
						context.NodeCoordinates, context.GetSourceFragment());
				}
			}

			return isProcessed;
		}

		private static bool ProcessTagBeginPart(this InnerMarkupParsingContext context)
		{
			bool isProcessed = false;

			if (context.PeekCurrentChar() == '<' && context.PeekNextChar() == '/')
			{
				const int beginPartLength = 2;
				context.IncreasePosition(beginPartLength);

				isProcessed = true;
			}

			return isProcessed;
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		private static bool ProcessTagName(this InnerMarkupParsingContext context, out string tagName)
		{
			bool isProcessed = HtmlProcessingHelpers.ProcessTagName(context, out tagName);

			return isProcessed;
		}

		private static bool ProcessTagEndPart(this InnerMarkupParsingContext context)
		{
			bool isProcessed = context.ProcessChar('>');

			return isProcessed;
		}
	}
}