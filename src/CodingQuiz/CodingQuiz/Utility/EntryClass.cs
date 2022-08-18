using System;

namespace CodingQuiz.Utility
{
	[AttributeUsage(AttributeTargets.Class)]
	public class EntryClass : Attribute
	{
		public string Key { get; set; }

		public EntryClass(string keyName)
		{
			Key = keyName;
		}
	}
}
