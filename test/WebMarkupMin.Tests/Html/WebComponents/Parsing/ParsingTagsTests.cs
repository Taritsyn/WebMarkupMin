using System;
using System.Collections.Generic;

using WebMarkupMin.Core;

using Xunit;

namespace WebMarkupMin.Tests.Html.WebComponents
{
	public class ParsingTagsTests : IDisposable
	{
		private HtmlMinifier _minifier;


		public ParsingTagsTests()
		{
			_minifier = new HtmlMinifier(new HtmlMinificationSettings(true));
		}


		[Theory]
		[InlineData("user-profile")]
		[InlineData("ui-button-v2.1")]
		[InlineData("location-мap")]
		[InlineData("version-α")]
		[InlineData("seven-٧")]
		[InlineData("ten-Ⅹ")]
		[InlineData("math-½")]
		[InlineData("dollar-💲")]
		[InlineData("emotion-😍")]
		public void ParsingTagsWithValidNames(string tagName)
		{
			// Arrange
			string input = string.Format("<{0}>Some text...</{0}>", tagName);

			// Act
			MarkupMinificationResult result = _minifier.Minify(input);
			string output = result.MinifiedContent;
			IList<MinificationErrorInfo> errors = result.Errors;

			// Assert
			Assert.Equal(input, output);
			Assert.Equal(0, errors.Count);
		}

		[Theory]
		[InlineData("2-column-grid")]
		[InlineData("пumber-guesser")]
		[InlineData("sobaka-@")]
		[InlineData("slash-/")]
		[InlineData("another-dollar-$")]
		[InlineData("cent-￠")]
		[InlineData("another-cent-¢")]
		[InlineData("branded-element™️")]
		[InlineData("copyright-©️")]
		[InlineData("another-copyright-©")]
		public void ParsingTagsWithInvalidNames(string tagName)
		{
			// Arrange
			string input = string.Format("<{0}>Some text…</{0}>", tagName);

			// Act
			MarkupMinificationResult result = _minifier.Minify(input);
			string output = result.MinifiedContent;
			IList<MinificationErrorInfo> errors = result.Errors;

			// Assert
			Assert.Empty(output);
			Assert.Equal(1, errors.Count);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_minifier = null;
		}

		#endregion
	}
}