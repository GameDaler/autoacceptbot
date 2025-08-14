using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Bot
{
	public class Identifier
	{
		public string? Username { get;}
		public long? Id { get;}
		public string Any { get;}

		public IdentifierType Type { get;}

		public Identifier(object id)
		{
			try { Id = Convert.ToInt64(id); Type = IdentifierType.Id; Any += Id; }
			catch
			{
				try 
				{ 
					Username = Convert.ToString(id);
					if (Username != null && Username.StartsWith("@")) Username = Username.Substring(1);
					Any = Username;
					Type = IdentifierType.Username; 
				}
				catch { Type = IdentifierType.Null; }
			}
		}
	}
	public enum IdentifierType
	{
		Id,
		Username,
		Null
	}
}
