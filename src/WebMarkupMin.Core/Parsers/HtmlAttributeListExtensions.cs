using System;
using System.Collections.Generic;

namespace WebMarkupMin.Core.Parsers
{
	/// <summary>
	/// Extensions for HTML attribute list
	/// </summary>
	internal static class HtmlAttributeListExtensions
	{
		/// <summary>
		/// Gets a HTML attribute value by name in lowercase
		/// </summary>
		/// <param name="source">Attribute list</param>
		/// <param name="nameInLowercase">Attribute name in lowercase</param>
		/// <param name="value">Attribute value</param>
		/// <returns><c>true</c> if the value was received successfully; otherwise, <c>false</c></returns>
		/// <exception cref="ArgumentNullException"/>
		public static bool TryGetValueByNameInLowercase(this IList<HtmlAttribute> source, string nameInLowercase,
			out string value)
		{
			if (source is null)
			{
				throw new ArgumentNullException(nameof(source));
			}

			if (nameInLowercase is null)
			{
				throw new ArgumentNullException(nameof(nameInLowercase));
			}

			bool isSuccess = false;
			value = null;
			int attributeCount = source.Count;

			for (int attributeIndex = 0; attributeIndex < attributeCount; attributeIndex++)
			{
				HtmlAttribute attribute = source[attributeIndex];
				if (attribute.NameInLowercase == nameInLowercase)
				{
					value = attribute.Value;
					isSuccess = true;
					break;
				}
			}

			return isSuccess;
		}
	}
}