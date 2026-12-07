using System.Collections.Generic;
using System.Linq;

using WebMarkupMin.Core.Resources;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers.Processors
{
	/// <summary>
	/// HTML tag processor
	/// </summary>
	internal sealed class HtmlTagProcessor : MarkupProcessorBase
	{
		/// <summary>
		/// Temporary list of attributes
		/// </summary>
		private List<HtmlAttribute> _tempAttributes;


		/// <summary>
		/// Constructs an instance of the HTML tag processor
		/// </summary>
		/// <param name="innerContext">Inner markup parsing context</param>
		public HtmlTagProcessor(InnerMarkupParsingContext innerContext)
			: base(innerContext)
		{ }


		/// <summary>
		/// Process a start tag
		/// </summary>
		/// <param name="tag">Tag</param>
		/// <param name="tagLength">Length of the tag</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public bool ProcessStartTag(out HtmlTag tag, out int tagLength)
		{
			bool isProcessed = false;
			tag = null;
			tagLength = 0;

			_innerContext.SaveState();

			if (ProcessStartTagBeginPart() && ProcessTagName(out string tagName))
			{
				bool isEmptyTag;
				List<HtmlAttribute> attributes = null;

				ProcessWhitespace();
				isProcessed = ProcessStartTagEndPart(out isEmptyTag);

				if (!isProcessed)
				{
					attributes = ProcessAttributes();

					ProcessWhitespace();
					isProcessed = ProcessStartTagEndPart(out isEmptyTag);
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

					_innerContext.RestoreSavedState(out tagLength);
				}
				else
				{
					string content = _innerContext.SourceCode;
					int currentPosition = _innerContext.Position;
					int invalidCharPosition = SourceCodeNavigator.FindNextNonWhitespaceChar(content,
						currentPosition, _innerContext.RemainderLength);

					int invalidCharOffset = invalidCharPosition - currentPosition;
					if (invalidCharOffset > 0)
					{
						_innerContext.IncreasePosition(invalidCharOffset);
					}

					throw new MarkupParsingException(
						string.Format(Strings.ErrorMessage_InvalidCharactersInStartTag, tagName),
						_innerContext.NodeCoordinates, _innerContext.GetSourceFragment());
				}
			}

			return isProcessed;
		}

		private bool ProcessStartTagBeginPart()
		{
			bool isProcessed = ProcessChar('<');

			return isProcessed;
		}

		private bool ProcessTagName(out string tagName)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;
			tagName = string.Empty;
			int tagNameLength = 0;

			char firstChar = _innerContext.PeekCurrentChar();
			if (firstChar.IsAlpha())
			{
				tagNameLength++;

				char nextChar = _innerContext.PeekNextChar();
				while (nextChar.IsAlphaNumeric() || nextChar == '-' || nextChar == '_' || nextChar == ':')
				{
					tagNameLength++;
					nextChar = _innerContext.PeekNextChar();
				}

				tagName = content.Substring(currentPosition, tagNameLength);

				_innerContext.IncreasePosition(tagNameLength);
				isProcessed = true;
			}

			return isProcessed;
		}

		private List<HtmlAttribute> ProcessAttributes()
		{
			while (true)
			{
				ProcessWhitespace();

				if (!ProcessAttribute(out HtmlAttribute attribute))
				{
					break;
				}

				if (_tempAttributes is null)
				{
					_tempAttributes = new List<HtmlAttribute>();
				}

				_tempAttributes.Add(attribute);
			}

			int attributeCount = _tempAttributes is not null ? _tempAttributes.Count : 0;
			var attributes = attributeCount > 0 ? _tempAttributes.ToList() : [];

			_tempAttributes?.Clear();

			return attributes;
		}

		private bool ProcessAttribute(out HtmlAttribute attribute)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			SourceCodeNodeCoordinates currentCoordinates = _innerContext.NodeCoordinates;
			attribute = null;

			var nameCoordinates = SourceCodeNodeCoordinates.Empty;
			var valueCoordinates = SourceCodeNodeCoordinates.Empty;

			if (ProcessAttributeName(out string name))
			{
				nameCoordinates = currentCoordinates;

				string nameInLowercase = name;
				if (Utils.ContainsUppercaseChars(name))
				{
					nameInLowercase = name.ToLowerInvariant();
				}
				string value = null;
				char quoteChar = '\0';

				if (ProcessAttributeEqualSign())
				{
					currentCoordinates = _innerContext.NodeCoordinates;

					isProcessed = ProcessAttributeValue(out value, out quoteChar);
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

		private bool ProcessAttributeName(out string attributeName)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;
			attributeName = string.Empty;
			int attributeNameLength = 0;

			char currentChar = _innerContext.PeekCurrentChar();

			while (currentChar != '"' && currentChar != '\''
				&& currentChar != '<' && currentChar != '>'
				&& currentChar != '/' && currentChar != '='
				&& !char.IsWhiteSpace(currentChar))
			{
				attributeNameLength++;
				currentChar = _innerContext.PeekNextChar();
			}

			if (attributeNameLength > 0)
			{
				attributeName = content.Substring(currentPosition, attributeNameLength);

				_innerContext.IncreasePosition(attributeNameLength);
				isProcessed = true;
			}

			return isProcessed;
		}

		private bool ProcessAttributeEqualSign()
		{
			ProcessWhitespace();
			bool isProcessed = ProcessChar('=');
			ProcessWhitespace();

			return isProcessed;
		}

		private bool ProcessAttributeValue(out string attributeValue, out char quoteChar)
		{
			bool isProcessed = false;

			attributeValue = string.Empty;
			quoteChar = '\0';

			isProcessed = ProcessQuotedString(out attributeValue, out quoteChar);
			if (!isProcessed)
			{
				isProcessed = ProcessUnquotedAttributeValue(out attributeValue);
			}

			return isProcessed;
		}

		private bool ProcessUnquotedAttributeValue(out string attributeValue)
		{
			bool isProcessed = false;
			string content = _innerContext.SourceCode;
			int currentPosition = _innerContext.Position;
			attributeValue = string.Empty;
			int attributeValueLength = 0;

			char currentChar = _innerContext.PeekCurrentChar();

			while (currentChar != '"' && currentChar != '\''
				&& currentChar != '`' && currentChar != '='
				&& currentChar != '<' && currentChar != '>'
				&& !char.IsWhiteSpace(currentChar))
			{
				attributeValueLength++;
				currentChar = _innerContext.PeekNextChar();
			}

			if (attributeValueLength > 0)
			{
				attributeValue = content.Substring(currentPosition, attributeValueLength);
				_innerContext.IncreasePosition(attributeValueLength);
			}

			isProcessed = true;

			return isProcessed;
		}

		private bool ProcessStartTagEndPart(out bool isEmptyTag)
		{
			bool isProcessed = false;
			int endPartLength = 0;
			isEmptyTag = false;

			char firstChar = _innerContext.PeekCurrentChar();
			if (firstChar == '/')
			{
				endPartLength++;
				isEmptyTag = true;
			}

			char secondChar = isEmptyTag ? _innerContext.PeekNextChar() : _innerContext.PeekCurrentChar();
			if (secondChar == '>')
			{
				endPartLength++;
				_innerContext.IncreasePosition(endPartLength);

				isProcessed = true;
			}

			return isProcessed;
		}

		/// <summary>
		/// Process a end tag
		/// </summary>
		/// <param name="tag">Tag</param>
		/// <param name="tagLength">Length of the tag</param>
		/// <returns>Result of processing (<c>true</c> - is processed; <c>false</c> - is not processed)</returns>
		public bool ProcessEndTag(out HtmlTag tag, out int tagLength)
		{
			bool isProcessed = false;
			tag = null;
			tagLength = 0;

			_innerContext.SaveState();

			if (ProcessEndTagBeginPart() && ProcessTagName(out string tagName))
			{
				ProcessWhitespace();
				isProcessed = ProcessEndTagEndPart();

				if (isProcessed)
				{
					string tagNameInLowercase = tagName;
					if (Utils.ContainsUppercaseChars(tagName))
					{
						tagNameInLowercase = tagName.ToLowerInvariant();
					}
					tag = new HtmlTag(tagName, tagNameInLowercase, HtmlTagFlags.None);

					_innerContext.RestoreSavedState(out tagLength);
				}
				else
				{
					throw new MarkupParsingException(
						string.Format(Strings.ErrorMessage_InvalidCharactersInEndTag, tagName),
						_innerContext.NodeCoordinates, _innerContext.GetSourceFragment());
				}
			}

			return isProcessed;
		}

		private bool ProcessEndTagBeginPart()
		{
			bool isProcessed = false;

			if (_innerContext.PeekCurrentChar() == '<' && _innerContext.PeekNextChar() == '/')
			{
				const int beginPartLength = 2;
				_innerContext.IncreasePosition(beginPartLength);

				isProcessed = true;
			}

			return isProcessed;
		}

		private bool ProcessEndTagEndPart()
		{
			bool isProcessed = ProcessChar('>');

			return isProcessed;
		}

		#region IDisposable implementation

		public override void Dispose()
		{
			base.Dispose();

			if (_tempAttributes is not null)
			{
				_tempAttributes.Clear();
				_tempAttributes = null;
			}
		}

		#endregion
	}
}