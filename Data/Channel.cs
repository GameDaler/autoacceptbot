using LiteDB.Async;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Smart_Bot.JsonData
{
	public static class ChannelDB
	{
		private static readonly LiteDatabaseAsync _db;
		private static readonly ILiteCollectionAsync<Channel> _channels;

		static ChannelDB()
		{
			_db = new LiteDatabaseAsync("Channels.db");
			_channels = _db.GetCollection<Channel>("channels");
			_channels.EnsureIndexAsync(x => x.Id);
		}

		public static async Task Save(Channel admin)
		{
			await _channels.UpsertAsync(admin);
		}

		public static async Task NewChannel(Channel admin)
		{
			await _channels.InsertAsync(admin);
		}

		public static async Task Delete(object id)
		{
			var channel = await Find(id);
			if (channel == null) return;
			await _channels.DeleteManyAsync(x => x.Id == channel.Id);
		}

		public static async Task<List<Channel>> FindFrom(object id)
		{
			await ClearDeleted();

			Identifier identifier = new(id);

			Console.WriteLine("id: " + identifier.Any + ", type: " + identifier.Type + ", original: " + id.ToString());

			if (identifier.Type == IdentifierType.Id)
				return new List<Channel>(await _channels.FindAsync(x => x.AdminId == identifier.Id));
			
			return new List<Channel>(await _channels.FindAsync(x => x.AdminUsername == identifier.Username));
		}

		public static async Task ClearDeleted()
		{
			var channels = await _channels.FindAllAsync();

			foreach(var channel in channels)
			{
				try { await Program.botClient.GetChat(channel.Id); }
				catch { await Delete(channel.Id); }
			}
		}
		public static async Task<bool> ClearIfDeleted(Channel channel)
		{
			try { await Program.botClient.GetChat(channel.Id); return false; }
			catch { await Delete(channel.Id); return true; }
		}

		public static async Task<Channel?> Find(object id)
		{
			Identifier identifier = new(id);

			if (identifier.Type == IdentifierType.Id)
				return await _channels.FindOneAsync(x => x.Id == identifier.Id);
			
			var channel = await _channels.FindOneAsync(x => x.Username == identifier.Username);

			if (await ClearIfDeleted(channel)) return null;
			return channel;
		}
		public static async Task<string> All()
		{
			var channels = await _channels.FindAllAsync();
			string result = "";
			foreach (Channel channel in channels)
			{
				result += channel.Username + " " + channel.AdminId;
			}
			return result;
		}
	}
	public class Channel
	{
		public long Id { get; set; }
		public string Username { get; set; } 
		public long AdminId { get; set; }
		public string AdminUsername { get; set; }
		public int AutoAcceptDelay { get; set; } = 0;
		public TimeType TimeType { get; set; } = TimeType.Minutes;
		public List<long> UserRequests { get; set; } = new List<long>();

		public Channel(long id, string username, long adminId, string adminUsername)
		{
			Id = id;
			Username = username;
			AdminId = adminId;
			AdminUsername = adminUsername;
		}
	}
	public enum TimeType
	{
		Seconds,
		Minutes,
		Hours,
		Days
	}
}