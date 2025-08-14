using Smart_Bot.JsonData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Bot
{
	public static class LinkManager
	{
		private static List<Link> Links = new List<Link>();

		static LinkManager()
		{
			StartDeleteProcess();
		}

		private static async Task StartDeleteProcess()
		{
			while (true)
			{
				await Task.Delay(1000);

				DateTime nowTime = DateTime.Now;

				foreach (var link in Links)
				{
					if (nowTime - link.StartTime > TimeSpan.FromMinutes(10))
					{
						Links.Remove(link);
					}
				}
			}
		}

		public static Link? Register(string uuid, long targetId)
		{
			if (Links.Find(x => x.Id.ToString() == uuid) is Link link)
			{
				if (link.AuthorId == targetId) return null;

				Links.Remove(link);
				return link;
			}

			return null;
		}

		public static Link NewLink(long authorId, AdminType adminType)
		{
			var link = new Link(authorId, adminType);
			Links.Add(link);
			return link;
		}
	}
	public class Link
	{
		public DateTime StartTime { get; }
		public Guid Id { get; }
		public long AuthorId { get; }
		public AdminType adminType { get; }
		public Link(long authorId, AdminType adminType)
		{
			this.adminType = adminType;
			StartTime = DateTime.Now;
			Id = Guid.NewGuid();
			AuthorId = authorId;
		}
	}
}
