using LiteDB.Async;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Smart_Bot.JsonData
{
	public static class AdminDB
	{
		private static readonly LiteDatabaseAsync _db;
		private static readonly ILiteCollectionAsync<Admin> _admins;

		static AdminDB()
		{
			_db = new LiteDatabaseAsync("Admins.db");
			_admins = _db.GetCollection<Admin>("admins");
			_admins.EnsureIndexAsync(x => x.Id);
		}

		public static async Task Save(Admin admin)
		{
			await _admins.UpsertAsync(admin);
		}

		public static async Task NewAdmin(Admin admin)
		{
			await _admins.InsertAsync(admin);
		}

		public static async Task<Admin?> Find(object id)
		{
			Identifier identifier = new(id);

			if (identifier.Type == IdentifierType.Id)
				return await _admins.FindOneAsync(x => x.Id == identifier.Id);

			return await _admins.FindOneAsync(x => x.Username == identifier.Username);
		}

		public static async Task<Admin[]> GetAll()
		{
			var admins = await _admins.FindAllAsync();
			return admins.ToArray();
		}
		public static async Task Remove(object id)
		{
			var target = await Find(id);
			if (target == null) return;
			await _admins.DeleteManyAsync(x => x.Id == target.Id);
		}
	}
	public class Admin
	{
		public long Id { get; set; }
		public AdminType Type { get; set; }
		public string? Username { get; set; }

		public Admin(long id, AdminType type, string? username)
		{
			Id = id;
			Type = type;
			Username = username;
		}
	}
	public enum AdminType
	{
		Creator,
		Admin
	}
}