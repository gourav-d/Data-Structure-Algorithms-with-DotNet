using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CodingQuiz.Utility
{
	public class MethodInvokerEngine
	{
		private IList<Type> types = null;

		public MethodInvokerEngine()
		{
			types = new List<Type>();
			var assemblies = Assembly.GetExecutingAssembly();
			types = assemblies.GetTypes().Where(t => t.IsDefined(typeof(EntryClass)) && t.GetCustomAttribute<EntryClass>() != null).ToList();

			DuplicateKeyValidation();
		}

		private void DuplicateKeyValidation()
		{
			var templist = types.Select(e => e.GetCustomAttribute<EntryClass>().Key).ToList();

			if (templist.Count != templist.Distinct().Count())
			{
				throw new Exception("Duplicate Keys are not allowed");
			}
		}

		public void Invoke(string Key)
		{
			var entryClassType = types
				.Where(x => x.GetCustomAttribute<EntryClass>().Key == Key)
				.FirstOrDefault();

			if (entryClassType != null)
			{
				var methodInfo = entryClassType.GetMethods().Where(e => e.GetCustomAttribute<EntryMethod>() != null).FirstOrDefault();

				if (methodInfo != null)
				{
					var methodName = methodInfo.Name;
					MethodInfo builderMethod = entryClassType.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public);
					builderMethod.Invoke(null, null);
					return;
				}
				else
				{
					throw new Exception($"Method not found for Key - {Key}");
				}
			}
			else
			{
				throw new Exception($"Invalid Key - {Key}");
			}

		}
	}
}
