using System;

using WebMarkupMin.Core;

using Xunit;

namespace WebMarkupMin.Tests.Html.Common.Parsing
{
	public class ParsingNonTrivialMarkupTests : IDisposable
	{
		private HtmlMinifier _minifier;


		public ParsingNonTrivialMarkupTests()
		{
			_minifier = new HtmlMinifier(new HtmlMinificationSettings(true));
		}


		[Fact]
		public void ParsingNonTrivialMarkup()
		{
			// Arrange
			const string input1 = "<p title=\"&lt;/p>\">Some text...</p>";
			const string input2 = "<p title=\" &lt;!-- Some comment... --> \">Some text...</p>";
			const string input3 = "<p title=\" &lt;![CDATA[\tSome data...\t]]> \">Some text...</p>";

			const string input4 = "<button data-dismiss=alert>Some text...</button>";
			const string targetOutput4 = "<button data-dismiss=\"alert\">Some text...</button>";

			const string input5 = "<option xml:lang=ru value=ru lang=ru>" +
				"&#x420;&#x43E;&#x441;&#x441;&#x438;&#x44F; (Russia)</option>";
			const string targetOutput5 = "<option xml:lang=\"ru\" value=\"ru\" lang=\"ru\">" +
				"&#x420;&#x43E;&#x441;&#x441;&#x438;&#x44F; (Russia)</option>";

			const string input6 = "<aside>" +
				"	<div id=\"about\">" +
				"		<div class=\"bl\">" +
				"			<div class=\"br\">" +
				"				<div class=\"tl\">" +
				"					<div class=\"tr\">" +
				"						<h4>Some header</h4>" +
				"						<p>Some text...</p>" +
				"					</div>" +
				"				</div>" +
				"			</div>" +
				"		</div>" +
				"	</div>" +
				"</aside>"
				;

			const string input7 = "<a href=\"http://www.example.com/weather\"" +
				"class=\"b-link\"onclick=\"showWeatherWidget()\">Weather</a>";
			const string targetOutput7 = "<a href=\"http://www.example.com/weather\"" +
				" class=\"b-link\" onclick=\"showWeatherWidget()\">Weather</a>";

			const string input8 = "<p>Some text...";
			const string targetOutput8 = "<p>Some text...</p>";

			const string input9 = "<div class=></div>";
			const string targetOutput9 = "<div class=\"\"></div>";

			const string input10 = "<div class></div>";
			const string targetOutput10 = "<div class=\"\"></div>";

			const string input11 = "<g:plusone size=\"medium\" href=\"http://www.example.com/blog/WebWorkers.aspx\">" +
				"</g:plusone>";
			const string input12 = "<fb:like-box href=\"https://www.facebook.com/ExampleGroup\"" +
				" width=\"250\" height=\"168\" show_faces=\"true\" stream=\"false\" header=\"false\"></fb:like-box>";

			const string input13 = "<html>" +
				"<head>" +
				"<title>Some title…</title>" +
				"<body>" +
				"<p><strong>Welcome!</strong></p>"
				;
			const string targetOutput13 = "<html>" +
				"<head>" +
				"<title>Some title…</title>" +
				"</head>" +
				"<body>" +
				"<p><strong>Welcome!</strong></p>" +
				"</body>" +
				"</html>"
				;

			const string input14 = "<meta http-equiv=\"X-UA-Compatible\" content=\"chrome=1\">\n" +
				"<link href='http://example.com/rss' rel='alternate' type='application/rss+xml' " +
				"Вакансии — ФИГАЧИМ='Все вакансии'>\n" +
				"<title>Вакансии — ФИГАЧИМ</title>"
				;
			const string targetOutput14 = "<meta http-equiv=\"X-UA-Compatible\" content=\"chrome=1\">\n" +
				"<link href='http://example.com/rss' rel='alternate' type='application/rss+xml' " +
				"вакансии — фигачим='Все вакансии'>\n" +
				"<title>Вакансии — ФИГАЧИМ</title>"
				;

			const string input15 = "<a href=\"/?source=upload-main\" class=\"b-link\"[object Object]>" +
				"<i class=\"b-ico b-ico-upload\"></i>" +
				"</a>"
				;
			const string targetOutput15 = "<a href=\"/?source=upload-main\" class=\"b-link\" [object object]>" +
				"<i class=\"b-ico b-ico-upload\"></i>" +
				"</a>"
				;

			const string input16 = "<form action='/s/ref=nb_sb_noss' method='get' role='search'" +
				" accept-charset='utf-8', class='nav-searchbar-inner'></form>"
				;
			const string targetOutput16 = "<form action='/s/ref=nb_sb_noss' method='get' role='search'" +
				" accept-charset='utf-8' , class='nav-searchbar-inner'></form>"
				;

			const string input17 = "<head><td>m<head>l><html><body><h1>h1</h1><p>p</p></body></html>";
			const string targetOutput17 = "<head><td>m<head>l><html><body><h1>h1</h1>" +
				"<p>p</p></body></html></head></td></head>";

			// Act
			string output1 = _minifier.Minify(input1).MinifiedContent;
			string output2 = _minifier.Minify(input2).MinifiedContent;
			string output3 = _minifier.Minify(input3).MinifiedContent;
			string output4 = _minifier.Minify(input4).MinifiedContent;
			string output5 = _minifier.Minify(input5).MinifiedContent;
			string output6 = _minifier.Minify(input6).MinifiedContent;
			string output7 = _minifier.Minify(input7).MinifiedContent;
			string output8 = _minifier.Minify(input8).MinifiedContent;
			string output9 = _minifier.Minify(input9).MinifiedContent;
			string output10 = _minifier.Minify(input10).MinifiedContent;
			string output11 = _minifier.Minify(input11).MinifiedContent;
			string output12 = _minifier.Minify(input12).MinifiedContent;
			string output13 = _minifier.Minify(input13).MinifiedContent;
			string output14 = _minifier.Minify(input14).MinifiedContent;
			string output15 = _minifier.Minify(input15).MinifiedContent;
			string output16 = _minifier.Minify(input16).MinifiedContent;
			string output17 = _minifier.Minify(input17).MinifiedContent;

			// Assert
			Assert.Equal(input1, output1);
			Assert.Equal(input2, output2);
			Assert.Equal(input3, output3);
			Assert.Equal(targetOutput4, output4);
			Assert.Equal(targetOutput5, output5);
			Assert.Equal(input6, output6);
			Assert.Equal(targetOutput7, output7);
			Assert.Equal(targetOutput8, output8);
			Assert.Equal(targetOutput9, output9);
			Assert.Equal(targetOutput10, output10);
			Assert.Equal(input11, output11);
			Assert.Equal(input12, output12);
			Assert.Equal(targetOutput13, output13);
			Assert.Equal(targetOutput14, output14);
			Assert.Equal(targetOutput15, output15);
			Assert.Equal(targetOutput16, output16);
			Assert.Equal(targetOutput17, output17);
		}

		[Fact]
		public void ParsingNonTrivialScriptTagContent()
		{
			// Arrange
			const string input1 = "<script>alert(\"<!--\")</script>";
			const string input2 = "<script>alert(\"<!-- Some text -->\")</script>";
			const string input3 = "<script>alert(\"-->\")</script>";
			const string input4 = "<script>document.write('<script src=\"somefile.js\"></script' + '>');</script>";

			// Act
			string output1 = _minifier.Minify(input1).MinifiedContent;
			string output2 = _minifier.Minify(input2).MinifiedContent;
			string output3 = _minifier.Minify(input3).MinifiedContent;
			string output4 = _minifier.Minify(input4).MinifiedContent;

			// Assert
			Assert.Equal(input1, output1);
			Assert.Equal(input2, output2);
			Assert.Equal(input3, output3);
			Assert.Equal(input4, output4);
		}

		[Fact]
		public void ParsingScriptEndTagWithWhitespace()
		{
			// Arrange
			const string input = "<script type=\"text/javascript\"></script >";
			const string targetOutput = "<script type=\"text/javascript\"></script>";

			// Act
			string output = _minifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(targetOutput, output);
		}

		[Fact]
		public void ParsingNestedScriptTags()
		{
			// Arrange
			const string input = "<script type=\"text/html\"> \n" +
				"	<!--\n" +
				"	<script>alert(\"Hello!\");</script>\n" +
				"	-->\n\n" +
				"	<!--\n" +
				"		<script type=\"text/javascript\">\n" +
				"		var years = prompt('How old are you?', 100);\n" +
				"		alert('You are ' + years + ' years old!');\n" +
				"		</script>\n" +
				"	-->\n\n" +
				"	<!--\n" +
				"		<script type=\"application/javascript\">\n" +
				"		var isAdmin = confirm(\"Are you an administrator?\");\n" +
				"		alert( isAdmin );\n" +
				"		</script>\n" +
				"	--> \n" +
				" \n" +
				"</script>"
				;

			// Act
			string output = _minifier.Minify(input).MinifiedContent;

			// Assert
			Assert.Equal(input, output);
		}

		#region IDisposable implementation

		public void Dispose()
		{
			_minifier = null;
		}

		#endregion
	}
}