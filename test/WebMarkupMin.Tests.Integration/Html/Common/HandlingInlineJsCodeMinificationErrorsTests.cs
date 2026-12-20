using System;
using System.Collections.Generic;

using Xunit;

using WebMarkupMin.Core;
using WebMarkupMin.MsAjax;
using WebMarkupMin.NUglify;
using WebMarkupMin.Yui;

namespace WebMarkupMin.Tests.Integration.Html.Common
{
	public class HandlingInlineJsCodeMinificationErrorsTests : IDisposable
	{
		private HtmlMinifier _nullMinifier;
		private HtmlMinifier _crockfordMinifier;
		private HtmlMinifier _msAjaxMinifier;
		private HtmlMinifier _nuglifyMinifier;
		private HtmlMinifier _yuiMinifier;


		public HandlingInlineJsCodeMinificationErrorsTests()
		{
			var settings = new HtmlMinificationSettings(true) { MinifyInlineJsCode = true };

			_nullMinifier = new HtmlMinifier(settings, jsMinifier: new NullJsMinifier());
			_crockfordMinifier = new HtmlMinifier(settings, jsMinifier: new CrockfordJsMinifier());
			_msAjaxMinifier = new HtmlMinifier(settings, jsMinifier: new MsAjaxJsMinifier());
			_nuglifyMinifier = new HtmlMinifier(settings, jsMinifier: new NUglifyJsMinifier());
			_yuiMinifier = new HtmlMinifier(settings, jsMinifier: new YuiJsMinifier());
		}


		[Fact]
		public void HandlingMinificationErrorsInOnClickAttribute()
		{
			// Arrange
			const string input = "<div>\r\n\r\n" +
				"	<a href=\"contacts.html\" target=\"_blank\" onClick=\"popupWin = window.open(this.href, " +
				"'contacts', location,width=400,height=300,top=0'); popupWin.focus(); return false;\">Contact Us</a>\r\n" +
				"</div>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> crockfordErrors = _crockfordMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(1, crockfordErrors.Count);

			var firstCrockfordError = crockfordErrors[0];
			Assert.Equal("Unterminated string literal.", firstCrockfordError.Message);
			Assert.Equal(3, firstCrockfordError.LineNumber);
			Assert.Equal(51, firstCrockfordError.ColumnNumber);
			Assert.Equal(
				"Line 3: … href=\"contacts.html\" target=\"_blank\" onClick=\"popupWin = window.open(this.href, " +
				"'contacts', …" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4: …iv>",
				firstCrockfordError.SourceFragment
			);

			Assert.Equal(2, msAjaxErrors.Count);

			var firstMsAjaxError = msAjaxErrors[0];
			Assert.Equal("Unterminated string constant: '); popupWin.focus(); return false;", firstMsAjaxError.Message);
			Assert.Equal(3, firstMsAjaxError.LineNumber);
			Assert.Equal(132, firstMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus(); return false;\">" +
				"Contact U…" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstMsAjaxError.SourceFragment
			);

			var secondMsAjaxError = msAjaxErrors[1];
			Assert.Equal("Expected ')': '); popupWin.focus(); return false;", secondMsAjaxError.Message);
			Assert.Equal(3, secondMsAjaxError.LineNumber);
			Assert.Equal(132, secondMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus(); return false;\">" +
				"Contact U…" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				secondMsAjaxError.SourceFragment
			);

			Assert.Equal(2, nuglifyErrors.Count);

			var firstNuglifyError = nuglifyErrors[0];
			Assert.Equal("Unterminated string constant: '); popupWin.focus(); return false;", firstNuglifyError.Message);
			Assert.Equal(3, firstNuglifyError.LineNumber);
			Assert.Equal(132, firstNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus(); return false;\">" +
				"Contact U…" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstNuglifyError.SourceFragment
			);

			var secondNuglifyError = nuglifyErrors[1];
			Assert.Equal("Expected ')': '); popupWin.focus(); return false;", secondNuglifyError.Message);
			Assert.Equal(3, secondNuglifyError.LineNumber);
			Assert.Equal(132, secondNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus(); return false;\">" +
				"Contact U…" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				secondNuglifyError.SourceFragment
			);

			Assert.Equal(0, yuiErrors.Count);
		}

		[Fact]
		public void HandlingMinificationErrorsInOnClickAttributeWithJsProtocol()
		{
			// Arrange
			const string input = "<div>\n" +
				"	<input type=\"text\" id=\"invBegin\" name=\"invBegin\" size=\"10\">\n" +
				"	<img src=\"/images/icons/arrow_down.gif\" width=\"17\" height=\"17\" border=\"0\" alt=\"Open\" " +
				"onclick=\"javascript: OpenCalendarControl(&quot;invBegin&quote;);\">\n" +
				"</div>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> crockfordErrors = _crockfordMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(1, crockfordErrors.Count);

			var firstCrockfordError = crockfordErrors[0];
			Assert.Equal("Unterminated string literal.", firstCrockfordError.Message);
			Assert.Equal(3, firstCrockfordError.LineNumber);
			Assert.Equal(108, firstCrockfordError.ColumnNumber);
			Assert.Equal(
				"Line 2: " + Environment.NewLine +
				"Line 3: …17\" border=\"0\" alt=\"Open\" onclick=\"javascript: OpenCalendarControl(" +
				"&quot;invBegin&quote;);\">" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstCrockfordError.SourceFragment
			);

			Assert.Equal(2, msAjaxErrors.Count);

			var firstMsAjaxError = msAjaxErrors[0];
			Assert.Equal("Unterminated string constant: \"invBegin&quote;);", firstMsAjaxError.Message);
			Assert.Equal(3, firstMsAjaxError.LineNumber);
			Assert.Equal(128, firstMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 2: " + Environment.NewLine +
				"Line 3: …Open\" onclick=\"javascript: OpenCalendarControl(&quot;invBegin&quote;);\">" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:"
				,
				firstMsAjaxError.SourceFragment
			);

			var secondMsAjaxError = msAjaxErrors[1];
			Assert.Equal("Expected ')'", secondMsAjaxError.Message);
			Assert.Equal(3, secondMsAjaxError.LineNumber);
			Assert.Equal(146, secondMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 2: " + Environment.NewLine +
				"Line 3: …ascript: OpenCalendarControl(&quot;invBegin&quote;);\">" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				secondMsAjaxError.SourceFragment
			);

			Assert.Equal(2, nuglifyErrors.Count);

			var firstNuglifyError = nuglifyErrors[0];
			Assert.Equal("Unterminated string constant: \"invBegin&quote;);", firstNuglifyError.Message);
			Assert.Equal(3, firstNuglifyError.LineNumber);
			Assert.Equal(128, firstNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 2: " + Environment.NewLine +
				"Line 3: …Open\" onclick=\"javascript: OpenCalendarControl(&quot;invBegin&quote;);\">" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstNuglifyError.SourceFragment
			);

			var secondNuglifyError = nuglifyErrors[1];
			Assert.Equal("Expected ')'", secondNuglifyError.Message);
			Assert.Equal(3, secondNuglifyError.LineNumber);
			Assert.Equal(146, secondNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 2: " + Environment.NewLine +
				"Line 3: …ascript: OpenCalendarControl(&quot;invBegin&quote;);\">" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				secondNuglifyError.SourceFragment
			);

			Assert.Equal(0, yuiErrors.Count);
		}

		[Fact]
		public void HandlingMinificationErrorsInHrefAttributeWithJsProtocol()
		{
			// Arrange
			const string input = "<div>\r\n\r\n" +
				"	<a href=\"javascript:popupWin = window.open('contacts.html', 'contacts', " +
				"location,width=400,height=300,top=0'); popupWin.focus();\">Contact Us</a>\r\n" +
				"</div>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> crockfordErrors = _crockfordMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(1, crockfordErrors.Count);

			var firstCrockfordError = crockfordErrors[0];
			Assert.Equal("Unterminated string literal.", firstCrockfordError.Message);
			Assert.Equal(3, firstCrockfordError.LineNumber);
			Assert.Equal(22, firstCrockfordError.ColumnNumber);
			Assert.Equal(
				"Line 3:     <a href=\"javascript:popupWin = window.open('contacts.html', 'contacts', " +
				"location,width=400,h…" + Environment.NewLine +
				"--------------------------------^" + Environment.NewLine +
				"Line 4: </div>"
				,
				firstCrockfordError.SourceFragment
			);

			Assert.Equal(2, msAjaxErrors.Count);

			var firstMsAjaxError = msAjaxErrors[0];
			Assert.Equal("Unterminated string constant: '); popupWin.focus();", firstMsAjaxError.Message);
			Assert.Equal(3, firstMsAjaxError.LineNumber);
			Assert.Equal(109, firstMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus();\">" +
				"Contact Us</a>" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstMsAjaxError.SourceFragment
			);

			var secondMsAjaxError = msAjaxErrors[1];
			Assert.Equal("Expected ')': '); popupWin.focus();", secondMsAjaxError.Message);
			Assert.Equal(3, secondMsAjaxError.LineNumber);
			Assert.Equal(109, secondMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus();\">" +
				"Contact Us</a>" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				secondMsAjaxError.SourceFragment
			);

			Assert.Equal(2, nuglifyErrors.Count);

			var firstNuglifyError = nuglifyErrors[0];
			Assert.Equal("Unterminated string constant: '); popupWin.focus();", firstNuglifyError.Message);
			Assert.Equal(3, firstNuglifyError.LineNumber);
			Assert.Equal(109, firstNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus();\">" +
				"Contact Us</a>" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstNuglifyError.SourceFragment
			);

			var secondNuglifyError = nuglifyErrors[1];
			Assert.Equal("Expected ')': '); popupWin.focus();", secondNuglifyError.Message);
			Assert.Equal(3, secondNuglifyError.LineNumber);
			Assert.Equal(109, secondNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 3: …'contacts', location,width=400,height=300,top=0'); popupWin.focus();\">" +
				"Contact Us</a>" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				secondNuglifyError.SourceFragment
			);

			Assert.Equal(0, yuiErrors.Count);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_nullMinifier = null;
			_crockfordMinifier = null;
			_msAjaxMinifier = null;
			_nuglifyMinifier = null;
			_yuiMinifier = null;
		}

		#endregion
	}
}