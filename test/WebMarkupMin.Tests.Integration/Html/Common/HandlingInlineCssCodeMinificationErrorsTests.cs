using System;
using System.Collections.Generic;

using Xunit;

using WebMarkupMin.Core;
using WebMarkupMin.MsAjax;
using WebMarkupMin.NUglify;
using WebMarkupMin.Yui;

namespace WebMarkupMin.Tests.Integration.Html.Common
{
	public class HandlingInlineCssCodeMinificationErrorsTests : IDisposable
	{
		private HtmlMinifier _nullMinifier;
		private HtmlMinifier _kristensenMinifier;
		private HtmlMinifier _msAjaxMinifier;
		private HtmlMinifier _nuglifyMinifier;
		private HtmlMinifier _yuiMinifier;


		public HandlingInlineCssCodeMinificationErrorsTests()
		{
			var settings = new HtmlMinificationSettings(true) { MinifyInlineCssCode = true };

			_nullMinifier = new HtmlMinifier(settings, cssMinifier: new NullCssMinifier());
			_kristensenMinifier = new HtmlMinifier(settings, cssMinifier: new KristensenCssMinifier());
			_msAjaxMinifier = new HtmlMinifier(settings, cssMinifier: new MsAjaxCssMinifier());
			_nuglifyMinifier = new HtmlMinifier(settings, cssMinifier: new NUglifyCssMinifier());
			_yuiMinifier = new HtmlMinifier(settings, cssMinifier: new YuiCssMinifier());
		}


		[Fact]
		public void HandlingMinificationErrorsInStyleAttribute()
		{
			// Arrange
			const string input = "<div>\r\n\r\n" +
				"    <a class=\"link-with-icon\" href=\"add_news.do\"" +
				" style=\"color: blue; background-image: url(/images/icons/add.gif');\">Add news</a>\r\n" +
				"</div>"
				;

			// Act
			IList<MinificationErrorInfo> nullErrors = _nullMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> kristensenErrors = _kristensenMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> msAjaxErrors = _msAjaxMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> nuglifyErrors = _nuglifyMinifier.Minify(input).Errors;
			IList<MinificationErrorInfo> yuiErrors = _yuiMinifier.Minify(input).Errors;

			// Assert
			Assert.Equal(0, nullErrors.Count);

			Assert.Equal(0, kristensenErrors.Count);

			Assert.Equal(1, msAjaxErrors.Count);

			var firstMsAjaxError = msAjaxErrors[0];
			Assert.Equal("Expected expression, found '''", firstMsAjaxError.Message);
			Assert.Equal(3, firstMsAjaxError.LineNumber);
			Assert.Equal(88, firstMsAjaxError.ColumnNumber);
			Assert.Equal(
				"Line 3: …news.do\" style=\"color: blue; background-image: url(/images/icons/add.gif');\">" +
				"Add news</a>" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstMsAjaxError.SourceFragment
			);

			Assert.Equal(1, nuglifyErrors.Count);

			var firstNuglifyError = nuglifyErrors[0];
			Assert.Equal("Expected expression, found '''", firstNuglifyError.Message);
			Assert.Equal(3, firstNuglifyError.LineNumber);
			Assert.Equal(88, firstNuglifyError.ColumnNumber);
			Assert.Equal(
				"Line 3: …news.do\" style=\"color: blue; background-image: url(/images/icons/add.gif');\">" +
				"Add news</a>" + Environment.NewLine +
				"--------------------------------------------------------^" + Environment.NewLine +
				"Line 4:",
				firstNuglifyError.SourceFragment
			);

			Assert.Equal(0, yuiErrors.Count);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_nullMinifier = null;
			_kristensenMinifier = null;
			_msAjaxMinifier = null;
			_nuglifyMinifier = null;
			_yuiMinifier = null;
		}

		#endregion
	}
}