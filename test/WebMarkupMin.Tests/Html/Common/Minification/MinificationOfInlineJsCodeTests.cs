using System;

using Xunit;

using WebMarkupMin.Core;

namespace WebMarkupMin.Tests.Html.Common.Minification
{
	public class MinificationOfInlineJsCodeTests : IDisposable
	{
		private HtmlMinifier _keepingInlineJsCodeMinifier;
		private HtmlMinifier _minifyingInlineJsCodeMinifier;


		public MinificationOfInlineJsCodeTests()
		{
			_keepingInlineJsCodeMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { MinifyInlineJsCode = false });
			_minifyingInlineJsCodeMinifier = new HtmlMinifier(
				new HtmlMinificationSettings(true) { MinifyInlineJsCode = true });
		}


		[Fact]
		public void MinificationOfInlineJsCodeInOnClickAttribute()
		{
			// Arrange
			const string input = "<a href=\"contacts.html\" target=\"_blank\" " +
				"onClick=\"popupWin = window.open(this.href, 'contacts', 'location,width=400,height=300,top=0'); " +
				"popupWin.focus(); return false;\">Contact Us</a>"
				;
			const string targetOutputA = "<a href=\"contacts.html\" target=\"_blank\" " +
				"onclick=\"popupWin = window.open(this.href, 'contacts', 'location,width=400,height=300,top=0'); " +
				"popupWin.focus(); return false\">Contact Us</a>"
				;
			const string targetOutputB = "<a href=\"contacts.html\" target=\"_blank\" " +
				"onclick=\"popupWin=window.open(this.href,'contacts','location,width=400,height=300,top=0');" +
				"popupWin.focus();return false\">Contact Us</a>"
				;

			// Act
			string outputA = _keepingInlineJsCodeMinifier.Minify(input).MinifiedContent;
			string outputB = _minifyingInlineJsCodeMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
		}

		[Fact]
		public void MinificationOfInlineJsCodeInOnClickAttributeWithJsProtocol()
		{
			// Arrange
			const string input = "<img src=\"/images/icons/arrow_down.gif\" width=\"17\" height=\"17\" border=\"0\" " +
				"alt=\"Open\" onclick=\"javascript: OpenCalendarControl( &quot;invBegin&quot; );\">"
				;
			const string targetOutputA = "<img src=\"/images/icons/arrow_down.gif\" width=\"17\" height=\"17\" border=\"0\" " +
				"alt=\"Open\" onclick=\"javascript:OpenCalendarControl( &#34;invBegin&#34; )\">"
				;
			const string targetOutputB = "<img src=\"/images/icons/arrow_down.gif\" width=\"17\" height=\"17\" border=\"0\" " +
				"alt=\"Open\" onclick=\"javascript:OpenCalendarControl(&#34;invBegin&#34;)\">"
				;

			// Act
			string outputA = _keepingInlineJsCodeMinifier.Minify(input).MinifiedContent;
			string outputB = _minifyingInlineJsCodeMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
		}

		[Fact]
		public void MinificationOfInlineJsCodeInHrefAttributeWithJsProtocol()
		{
			// Arrange
			const string input = "<a href=\"javascript:popupWin = window.open('contacts.html', 'contacts', " +
				"'location,width=400,height=300,top=0'); popupWin.focus();\">Contact Us</a>"
				;
			const string targetOutputA = "<a href=\"javascript:popupWin = window.open('contacts.html', 'contacts', " +
				"'location,width=400,height=300,top=0'); popupWin.focus()\">Contact Us</a>"
				;
			const string targetOutputB = "<a href=\"javascript:popupWin=window.open('contacts.html','contacts'," +
				"'location,width=400,height=300,top=0');popupWin.focus()\">Contact Us</a>"
				;

			// Act
			string outputA = _keepingInlineJsCodeMinifier.Minify(input).MinifiedContent;
			string outputB = _minifyingInlineJsCodeMinifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutputA, outputA);
			Assert.Equal(targetOutputB, outputB);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_keepingInlineJsCodeMinifier = null;
			_minifyingInlineJsCodeMinifier = null;
		}

		#endregion
	}
}