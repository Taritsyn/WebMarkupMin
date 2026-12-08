using System.Runtime.CompilerServices;

namespace WebMarkupMin.Core.Utilities
{
	/// <summary>
	/// Extensions for Char
	/// </summary>
	internal static class CharExtensions
	{
		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsAsciiDigit(this char source)
		{
#if NET9_0_OR_GREATER
			return char.IsAsciiDigit(source);
#else
			return source >= '0' && source <= '9';
#endif
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsAsciiLetterLower(this char source)
		{
#if NET9_0_OR_GREATER
			return char.IsAsciiLetterLower(source);
#else
			return source >= 'a' && source <= 'z';
#endif
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsAsciiLetterUpper(this char source)
		{
#if NET9_0_OR_GREATER
			return char.IsAsciiLetterUpper(source);
#else
			return source >= 'A' && source <= 'Z';
#endif
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsAsciiLetter(this char source)
		{
#if NET9_0_OR_GREATER
			return char.IsAsciiLetter(source);
#else
			return IsAsciiLetterLower(source) || IsAsciiLetterUpper(source);
#endif
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsAsciiLetterOrDigit(this char source)
		{
#if NET9_0_OR_GREATER
			return char.IsAsciiLetterOrDigit(source);
#else
			return IsAsciiLetter(source) || IsAsciiDigit(source);
#endif
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsLetter(this char source)
		{
			return char.IsLetter(source);
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsLetterOrDigit(this char source)
		{
			return char.IsLetterOrDigit(source);
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsNumber(this char source)
		{
			return char.IsNumber(source);
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsSurrogate(this char source)
		{
			return char.IsSurrogate(source);
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsWhiteSpace(this char source)
		{
			return char.IsWhiteSpace(source);
		}

		[MethodImpl((MethodImplOptions)256 /* AggressiveInlining */)]
		public static bool IsNewLine(this char source)
		{
			return source == '\n' || source == '\r';
		}
	}
}