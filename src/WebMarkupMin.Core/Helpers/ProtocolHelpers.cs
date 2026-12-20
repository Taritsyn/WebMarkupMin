using System;

using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Helpers
{
	internal static class ProtocolHelpers
	{
		const string HTTP_PROTOCOL = "http:";
		const string HTTPS_PROTOCOL = "https:";
		const string JS_PROTOCOL = "javascript:";


		public static bool StartsWithHttpProtocol(string value)
		{
			return InternalStartsWithProtocol(value, HTTP_PROTOCOL);
		}

		public static string RemoveHttpProtocol(string value)
		{
			return InternalRemoveProtocol(value, HTTP_PROTOCOL);
		}

		public static bool StartsWithHttpsProtocol(string value)
		{
			return InternalStartsWithProtocol(value, HTTPS_PROTOCOL);
		}

		public static string RemoveHttpsProtocol(string value)
		{
			return InternalRemoveProtocol(value, HTTPS_PROTOCOL);
		}

		public static bool StartsWithJsProtocol(string value)
		{
			return InternalStartsWithProtocol(value, JS_PROTOCOL);
		}

		public static string RemoveJsProtocol(string value)
		{
			return InternalRemoveProtocol(value, JS_PROTOCOL, true);
		}

		private static bool InternalStartsWithProtocol(string value, string protocol)
		{
			if (value == null)
			{
				throw new ArgumentNullException(nameof(value));
			}

			if (protocol == null)
			{
				throw new ArgumentNullException(nameof(protocol));
			}

			if (value.Length == 0 || protocol.Length == 0)
			{
				return false;
			}

			bool result = false;
			int startPosition = 0;

			int nonWhitespaceCharPosition = value.IndexOfNonWhitespace();
			if (nonWhitespaceCharPosition != -1)
			{
				startPosition = nonWhitespaceCharPosition;
			}

			int protocolPosition = value.IndexOf(protocol, startPosition, StringComparison.OrdinalIgnoreCase);
			result = protocolPosition == startPosition;

			return result;
		}

		private static string InternalRemoveProtocol(string value, string protocol,
			bool includeTrailingWhitespace = false)
		{
			if (value == null)
			{
				throw new ArgumentNullException(nameof(value));
			}

			if (protocol == null)
			{
				throw new ArgumentNullException(nameof(protocol));
			}

			if (value.Length == 0 || protocol.Length == 0)
			{
				return value;
			}

			string processedValue = value;
			int startPosition = 0;

			int nonWhitespaceCharPosition = value.IndexOfNonWhitespace();
			if (nonWhitespaceCharPosition != -1)
			{
				startPosition = nonWhitespaceCharPosition;
			}

			int protocolPosition = value.IndexOf(protocol, startPosition, StringComparison.OrdinalIgnoreCase);
			if (protocolPosition != startPosition)
			{
				return value;
			}

			startPosition = protocolPosition + protocol.Length;

			if (includeTrailingWhitespace)
			{
				nonWhitespaceCharPosition = value.IndexOfNonWhitespace(startPosition);
				if (nonWhitespaceCharPosition != -1)
				{
					startPosition = nonWhitespaceCharPosition;
				}
			}

			processedValue = value.Substring(startPosition);

			return processedValue;
		}
	}
}