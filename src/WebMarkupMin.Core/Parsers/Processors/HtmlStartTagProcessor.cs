using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

using WebMarkupMin.Core.Resources;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// HTML start tag processor
	/// </summary>
	internal static class HtmlStartTagProcessor
	{
		/// <summary>
		/// Process a start tag
		/// </summary>
		/// <param name="context">Inner markup parsing context</param>
		/// <param name="tempAttributes">Temporary list of attributes</param>
		/// <param name="tag">Tag</param>
		/// <param name="tagLength">Length of the tag</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public static bool Process(InnerMarkupParsingContext context, List<HtmlAttribute> tempAttributes,
			out HtmlTag tag, out int tagLength)
		{
			bool isProcessed = false;
			tag = null;
			tagLength = 0;

			context.SaveState();

			if (context.ProcessTagBeginPart() && context.ProcessTagName(out string tagName))
			{
				bool isEmptyTag;
				List<HtmlAttribute> attributes = null;

				context.ProcessWhitespace();
				isProcessed = context.ProcessTagEndPart(out isEmptyTag);

				if (!isProcessed)
				{
					attributes = context.ProcessAttributes(tempAttributes);

					context.ProcessWhitespace();
					isProcessed = context.ProcessTagEndPart(out isEmptyTag);
				}

				if (isProcessed)
				{
					attributes = attributes ?? [];
					string tagNameInLowercase = tagName;
					if (Utils.ContainsUppercaseChars(tagName))
					{
						tagNameInLowercase = tagName.ToLowerInvariant();
					}
					HtmlTagFlags tagFlags = isEmptyTag ? HtmlTagFlags.Empty : HtmlTagFlags.None;
					tag = new HtmlTag(tagName, tagNameInLowercase, attributes, tagFlags);

					context.RestoreSavedState(out tagLength);
				}
				else
				{
					string content = context.SourceCode;
					int currentPosition = context.Position;
					int invalidCharPosition = SourceCodeNavigator.FindNextNonWhitespaceChar(content,
						currentPosition, context.RemainderLength);

					int invalidCharOffset = invalidCharPosition - currentPosition;
					if (invalidCharOffset > 0)
					{
						context.IncreasePosition(invalidCharOffset);
					}

					throw new MarkupParsingException(
						string.Format(Strings.ErrorMessage_InvalidCharactersInStartTag, tagName),
						context.NodeCoordinates, context.GetSourceFragment());
				}
			}

			return isProcessed;
		}

		private static bool ProcessTagBeginPart(this InnerMarkupParsingContext context)
		{
			bool isProcessed = context.ProcessChar('<');

			return isProcessed;
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		private static bool ProcessTagName(this InnerMarkupParsingContext context, out string tagName)
		{
			bool isProcessed = HtmlProcessingHelpers.ProcessTagName(context, out tagName);

			return isProcessed;
		}

		private static List<HtmlAttribute> ProcessAttributes(this InnerMarkupParsingContext context,
			List<HtmlAttribute> tempAttributes)
		{
			while (true)
			{
				context.ProcessWhitespace();

				if (!context.ProcessAttribute(out HtmlAttribute attribute))
				{
					break;
				}

				tempAttributes.Add(attribute);
			}

			var attributes = tempAttributes.Count > 0 ? tempAttributes.ToList() : [];
			tempAttributes.Clear();

			return attributes;
		}

		private static bool ProcessAttribute(this InnerMarkupParsingContext context, out HtmlAttribute attribute)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			SourceCodeNodeCoordinates currentCoordinates = context.NodeCoordinates;
			attribute = null;

			var nameCoordinates = SourceCodeNodeCoordinates.Empty;
			var valueCoordinates = SourceCodeNodeCoordinates.Empty;

			if (context.ProcessAttributeName(out string name))
			{
				nameCoordinates = currentCoordinates;

				string nameInLowercase = name;
				if (Utils.ContainsUppercaseChars(name))
				{
					nameInLowercase = name.ToLowerInvariant();
				}
				string value = null;
				char quoteChar = '\0';

				if (context.ProcessAttributeEqualSign())
				{
					currentCoordinates = context.NodeCoordinates;

					isProcessed = context.ProcessAttributeValue(out value, out quoteChar);
					if (isProcessed)
					{
						valueCoordinates = currentCoordinates;
						if (quoteChar != '\0')
						{
							valueCoordinates = new SourceCodeNodeCoordinates(valueCoordinates.LineNumber,
								valueCoordinates.ColumnNumber + 1);
						}
					}
				}
				else
				{
					isProcessed = true;
				}

				if (isProcessed)
				{
					attribute = new HtmlAttribute(name, nameInLowercase, value, quoteChar,
						HtmlAttributeType.Unknown, nameCoordinates, valueCoordinates);
				}
			}

			return isProcessed;
		}

		private static bool ProcessAttributeName(this InnerMarkupParsingContext context, out string attributeName)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			attributeName = string.Empty;
			int attributeNameLength = 0;

			char currentChar = context.PeekCurrentChar();

			while (currentChar != '"' && currentChar != '\''
				&& currentChar != '<' && currentChar != '>'
				&& currentChar != '/' && currentChar != '='
				&& !char.IsWhiteSpace(currentChar))
			{
				attributeNameLength++;
				currentChar = context.PeekNextChar();
			}

			if (attributeNameLength > 0)
			{
				attributeName = content.Substring(currentPosition, attributeNameLength);

				context.IncreasePosition(attributeNameLength);
				isProcessed = true;
			}

			return isProcessed;
		}

		private static bool ProcessAttributeEqualSign(this InnerMarkupParsingContext context)
		{
			context.ProcessWhitespace();
			bool isProcessed = context.ProcessChar('=');
			context.ProcessWhitespace();

			return isProcessed;
		}

		private static bool ProcessAttributeValue(this InnerMarkupParsingContext context, out string attributeValue,
			out char quoteChar)
		{
			bool isProcessed = false;

			attributeValue = string.Empty;
			quoteChar = '\0';

			isProcessed = context.ProcessQuotedString(out attributeValue, out quoteChar);
			if (!isProcessed)
			{
				isProcessed = context.ProcessUnquotedAttributeValue(out attributeValue);
			}

			return isProcessed;
		}

		private static bool ProcessUnquotedAttributeValue(this InnerMarkupParsingContext context,
			out string attributeValue)
		{
			bool isProcessed = false;
			string content = context.SourceCode;
			int currentPosition = context.Position;
			attributeValue = string.Empty;
			int attributeValueLength = 0;

			char currentChar = context.PeekCurrentChar();

			while (currentChar != '"' && currentChar != '\''
				&& currentChar != '`' && currentChar != '='
				&& currentChar != '<' && currentChar != '>'
				&& !char.IsWhiteSpace(currentChar))
			{
				attributeValueLength++;
				currentChar = context.PeekNextChar();
			}

			if (attributeValueLength > 0)
			{
				attributeValue = content.Substring(currentPosition, attributeValueLength);
				context.IncreasePosition(attributeValueLength);
			}

			isProcessed = true;

			return isProcessed;
		}

		private static bool ProcessTagEndPart(this InnerMarkupParsingContext context, out bool isEmptyTag)
		{
			bool isProcessed = false;
			int endPartLength = 0;
			isEmptyTag = false;

			char firstChar = context.PeekCurrentChar();
			if (firstChar == '/')
			{
				endPartLength++;
				isEmptyTag = true;
			}

			char secondChar = isEmptyTag ? context.PeekNextChar() : context.PeekCurrentChar();
			if (secondChar == '>')
			{
				endPartLength++;
				context.IncreasePosition(endPartLength);

				isProcessed = true;
			}

			return isProcessed;
		}
	}
}