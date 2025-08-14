using Microsoft.AspNetCore.Components.Web;
using Smart_Bot.JsonData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using static System.Net.Mime.MediaTypeNames;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Smart_Bot.Commands
{
	public class SmartBotRegistry : CommandRegistry
	{
		TelegramBotClient botClient;
		public SmartBotRegistry()
		{
			botClient = Program.botClient;
		}
		public override List<Command> Commands { get; set; } = new List<Command>();

		protected override async Task<bool> OnCall(string commandName, ChatId sender, Admin admin, string[] args)
		{
			Console.WriteLine(commandName, args.ToString());
			if (commandName == "help") await Help(sender, admin, args);
			if (commandName == "add_admin") await AddAdmin(sender, admin, args);
			if (commandName == "add_creator") await AddCreator(sender, admin, args);
			if (commandName == "my_channels") await MyChannels(sender, admin, args);
			if (commandName == "edit_delay") await EditDelay(sender, admin, args);
			if (commandName == "edit_delay_type") await EditDelayType(sender, admin, args);
			if (commandName == "accept_all") await AcceptAll(sender, admin, args);
			if (commandName == "all_admins") await AllAdmins(sender, admin, args);
			if (commandName == "remove_admin") await RemoveAdmin(sender, admin, args);
			if (commandName == "delete_channel") await DeleteChannel(sender, admin, args);
			if (commandName == "get_channels") await GetChannels(sender, admin, args);
			if (commandName == "join") await Join(sender, admin, args);

			return true;
		}

		private async Task Help(ChatId sender, Admin admin, string[] args)
		{
			string message = "Список команд:\n\n" +
				"/my_channels - список каналов\n\n" +
				"/edit_delay @channel_name number - поменять время задержки\n\n" +
				"/edit_delay_type @channel_name type - указать какой тип времени будет использоваться: с, м, ч, д\n\n" +
				"/accept_all @channel_name - принять все заявки в канале\n";
			if (admin.Type == AdminType.Creator)
				message += "\n\n\nСоздатели:\n\n" +
				"/add_admin id - добавить админа\n" +
				"/add_creator id - добавить создателя\n" +
				"/all_admins - посмотреть список всех админов\n\n" +
				"/remove_admin - снять права администратора пользователю\n\n" +
				"/delete_channel id - удалить бота из канала(в отличие от администраторов, где они могут удалить только вручную, создатели могут удалить командой даже из чужого канала)\n\n" +
				"/get_channels id - получить список всех каналов администратора\n\n" +
				"/join id - присоединиться к каналу другого администратора\n\n";


			await botClient.SendMessage(sender, message);
		}
		private async Task AddAdmin(ChatId sender, Admin admin, string[] args)
		{
			if (admin.Type != AdminType.Creator) return;
			long newAdminId;

			await botClient.SendMessage(sender,
				"https://t.me/" + (await botClient.GetMe()).Username + "?start=" + LinkManager.NewLink(admin.Id, AdminType.Admin).Id.ToString());
		}
		private async Task AddCreator(ChatId sender, Admin admin, string[] args)
		{
			if (admin.Type != AdminType.Creator) return;
			long newAdminId;

			await botClient.SendMessage(sender,
				"https://t.me/" + (await botClient.GetMe()).Username + "?start=" + LinkManager.NewLink(admin.Id, AdminType.Creator).Id.ToString());
		}
		private async Task MyChannels(ChatId sender, Admin admin, string[] args)
		{
			await GetChannels(sender, admin, new string[] { "" + (sender.Identifier ?? 0)});
		}
		private async Task EditDelay(ChatId sender, Admin admin, string[] args)
		{
			foreach (var arg in args) Console.WriteLine(arg);

			if (args.Length != 2)
			{
				await botClient.SendMessage(sender, "Команда принимает 2 аргумента! Команда принимает аргументы следующего типа:\n\n/editdelay @channel_id number");
				return;
			}

			Channel? channel = await ChannelDB.Find(args[0]);

			if (channel == null)
			{
				await botClient.SendMessage(sender, "Канал не найден! Нужно ввести Username канала типа @channel_name или id канала");
				return;
			}

			try { channel.AutoAcceptDelay = Convert.ToInt32(args[1]); }
			catch { await botClient.SendMessage(sender, "Неверный тип данных! Введите число вторым параметром!"); }

			await ChannelDB.Save(channel);

			await botClient.SendMessage(sender, "Изменено!");
		}
		private async Task EditDelayType(ChatId sender, Admin admin, string[] args)
		{
			foreach (var arg in args) Console.WriteLine(arg);
			if (args.Length != 2)
			{
				await botClient.SendMessage(sender, "Команда принимает 2 аргумента в следующем виде:\n/editdelaytype @channel_name/id с/м/ч/д");
				return;
			}
			Channel? channel = await ChannelDB.Find(args[0]);

			if (channel == null)
			{
				await botClient.SendMessage(sender, "Канал не найден! Нужно ввести Username канала типа @channel_name или id канала");
				return;
			}

			TimeType timeType;

			if (args[1] == "с") timeType = TimeType.Seconds;
			else if (args[1] == "м") timeType = TimeType.Minutes;
			else if (args[1] == "ч") timeType = TimeType.Hours;
			else if (args[1] == "д") timeType = TimeType.Days;
			else { await botClient.SendMessage(sender, "Команда принимает типы аргумента: с/м/ч/д"); return; }

			channel.TimeType = timeType;

			await ChannelDB.Save(channel);

			await botClient.SendMessage(sender, "Изменено!");
		}
		private async Task AcceptAll(ChatId sender, Admin admin, string[] args)
		{
			if (args.Length != 1)
			{
				await botClient.SendMessage(sender, "Команда принимает 1 аргумент! Команда принимает аргументы следующего типа:\n\n/acceptall @channel_id");
				return;
			}


			Channel? channel = await ChannelDB.Find(args[0]);

			if (channel == null)

			if (channel == null)
			{
				await botClient.SendMessage(sender, "Канал не найден! Нужно ввести Username канала типа @channel_name или id канала");
				return;
			}

            await botClient.SendMessage(sender, "Принято!");

            await Program.AcceptAllRequests(channel);
		}
		private async Task AllAdmins(ChatId sender, Admin admin, string[] args)
		{
			if (admin.Type != AdminType.Creator) return;
			if (args.Length != 0)
			{
				await botClient.SendMessage(sender, "Команда не принимает аргументов!");
				return;
			}

			StringBuilder sb = new("Все админы:\n\n");

			var admins = await AdminDB.GetAll();


			foreach (Admin selectedAdmin in admins)
			{
				string name = "N/A", username = "N/A";
				try
				{
					if (await botClient.GetChat(selectedAdmin.Id) is ChatFullInfo user)
					{
						name = user.FirstName ?? "N/A";
						username = user.Username ?? "N/A";
					}
				} catch { }

				sb.Append($"Name: {name}\nUsername: {username}\nId: {selectedAdmin.Id}\nType: {selectedAdmin.Type}\n\n");
			}

			await botClient.SendMessage(sender, sb.ToString());
		}
		private async Task RemoveAdmin(ChatId sender, Admin admin, string[] args)
		{
			if (admin.Type != AdminType.Creator) return;

			foreach (var arg in args) Console.WriteLine(arg);

			if (args.Length != 1)
			{
				await botClient.SendMessage(sender, "Должен быть 1 аргумент!");
				return;
			}

            await botClient.SendMessage(sender, "Удалён!");

            await AdminDB.Remove(args[0]);
		}
		private async Task DeleteChannel(ChatId sender, Admin admin, string[] args)
		{
			if (args.Length != 1)
			{
				await botClient.SendMessage(sender, "Должен быть 1 аргумент!");
				return;
			}
			if (await ChannelDB.Find(args[0]) is Channel channel)
			{
				await botClient.SendMessage(sender, $"Канал администратора {(await botClient.GetChat(channel.AdminId)).Username} удалён!");

				await ChannelDB.Delete(args[0]);

				Identifier identifier = new(args[0]);

				if (identifier.Type == IdentifierType.Id) 
					await botClient.LeaveChat(identifier.Id);
				else await botClient.LeaveChat(identifier.Username);
			}
		}
		private async Task GetChannels(ChatId sender, Admin admin, string[] args)
		{
			if (args.Length != 1)
			{
				await botClient.SendMessage(sender, "Должен быть 1 аргумент!");
				return;
			}

			var channels = await ChannelDB.FindFrom(args[0]);

            Console.WriteLine("From: " + channels.Count);

			StringBuilder sb = new("Каналы:\n\n");

			foreach (var channelData in channels)
			{
				var channel = await botClient.GetChat(channelData.Id);
				sb.Append("Username: @" + channel.Username + "\nId: " + channel.Id + "\nDelay: " + channelData.AutoAcceptDelay + "\nDelay type: " + channelData.TimeType + "\n\n");
			}

			await botClient.SendMessage(sender, sb.ToString());
		}
		private async Task Join(ChatId sender, Admin admin, string[] args)
		{
			if (args.Length != 1)
			{
				await botClient.SendMessage(sender, "Должен быть 1 аргумент!");
				return;
			}
			
			if (await ChannelDB.Find(args[0]) is Channel channel)

			if (await botClient.GetChat(channel.Id) is ChatFullInfo chat && chat.Type == ChatType.Channel)
			{
				var inviteLink = await botClient.CreateChatInviteLink(chatId: channel.Id, expireDate: DateTime.UtcNow.AddMinutes(10), memberLimit: 1);

				await botClient.SendMessage(sender, "Ссылка действительна в течение 10 минут:\n\n" + inviteLink.InviteLink);
			}
		}
	}
}
