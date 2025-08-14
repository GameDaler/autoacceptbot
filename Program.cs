using Smart_Bot.Commands;
using Smart_Bot.JsonData;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Smart_Bot
{
	public static class Program
	{
		public static TelegramBotClient botClient = new TelegramBotClient("7357066952:AAHtvpyugnku6XYnF4HKQZ7zaZT4cJ9dD0I");
		static CancellationTokenSource cts = new CancellationTokenSource();
		private static readonly ConcurrentBag<long> inAcceptProcessUsers = new();
		static SmartBotRegistry registry = new();

        static async Task Main(string[] args)
		{
			var mainAdmin = await AdminDB.Find(1747192586);

			Console.WriteLine(mainAdmin == null);

			if (mainAdmin == null)
			{
				Console.WriteLine("ISNULL");

                var target = await botClient.GetChat(1747192586);

                await AdminDB.NewAdmin(new Admin(1747192586, AdminType.Creator, target.Username));
			}


			botClient.OnUpdate += OnUpdateAsync;
			botClient.OnError += HandleErrorAsync;

			await Task.Delay(Timeout.Infinite, cts.Token); // Неблокирующее ожидание

			// Остановка бота
			cts.Cancel();
		}

		static async Task OnUpdateAsync(Update update)
		{
            Console.WriteLine("channels: " + await ChannelDB.All());
			if (update?.MyChatMember is ChatMemberUpdated myChatMember)
			{
				OnMemberUpdate(myChatMember);
			}
			else if (update?.ChatJoinRequest is ChatJoinRequest request)
			{
				var userId = request.From.Id;
				var chatId = request.Chat.Id;
				if (await ChannelDB.Find(chatId) is Channel channel)
				{
					Console.WriteLine($"Пользователь {userId} хочет присоединиться к чату/каналу {chatId}");

					// Можно автоматически одобрить заявку
					StartAutoAcceptTimer(chatId, userId, channel.AutoAcceptDelay, channel.TimeType);
					channel.UserRequests.Add(userId);
					await ChannelDB.Save(channel);
				}
			}
			else if (update?.Message is Message message && message.Text.StartsWith("/start "))
			{
				var me = await botClient.GetMe();

				string uuid = "";

				uuid = message.Text.Substring("/start ".Length);

				Console.WriteLine("UUID: +" + uuid);
				Console.WriteLine(message.Text + message.From.Username + message.From.Id);

				if (LinkManager.Register(uuid, message.From.Id) is Link link)
				{
					await AdminDB.NewAdmin(new Admin(message.From.Id, link.adminType, message.From.Username));
					await botClient.SendMessage(message.From.Id, "Вы стали администратором!");
				}
			}
			else if (update?.Message is Message mes && await AdminDB.Find(mes.From.Id) is Admin admin)
			{
				await registry.Call(mes.Text ?? "", admin, new ChatId(mes.From.Id));
			}
		}

		static async Task OnMemberUpdate(ChatMemberUpdated myChatMember)
		{
			await Task.Delay(1000);
			Console.WriteLine(myChatMember.NewChatMember.Status.ToString());

			if (myChatMember.NewChatMember.Status == ChatMemberStatus.Administrator
				&& myChatMember.Chat.Type == ChatType.Channel)
			{
				var chat = myChatMember.Chat;

				Console.WriteLine(myChatMember.From.Id);
				if (await AdminDB.Find(myChatMember.From.Id) is Admin admin)
				{
					Console.WriteLine("new channel " + admin.Id);
					await ChannelDB.NewChannel(new Channel(chat.Id, chat.Username ?? "", admin.Id, admin.Username));
				}
				else
				{
					await botClient.LeaveChat(chat);
				}
			}
			if (myChatMember.NewChatMember.Status == ChatMemberStatus.Left || myChatMember.NewChatMember.Status == ChatMemberStatus.Kicked)
			{
				var chat = myChatMember.Chat;
				await ChannelDB.Delete(chat.Id);
			}
		}

		static async Task StartAutoAcceptTimer(long chatId, long userId, int time, TimeType timeType)
		{
			if (inAcceptProcessUsers.Contains(userId)) return;
			inAcceptProcessUsers.Add(userId);

			int multiplier = 1000;
			if (timeType == TimeType.Seconds) multiplier *= 1;
			else if (timeType == TimeType.Minutes) multiplier *= 60;
			else if (timeType == TimeType.Hours) multiplier *= 360;
			else if (timeType == TimeType.Days) multiplier *= 86400;

			multiplier *= time;

			Console.WriteLine("Придётся подождать миллисекунд: " + multiplier);

			await Task.Delay(multiplier);

			try
			{
				await botClient.ApproveChatJoinRequest(chatId, userId);

				if (await ChannelDB.Find(chatId) is Channel channel)
				{
					channel.UserRequests.Remove(userId);
				}
				Console.WriteLine("Добавили");
			}
			catch (Exception ex) { Console.WriteLine("Заявка уже была принята " + ex.Message); }
		}

		public static async Task AcceptAllRequests(Channel channel)
		{
			Console.WriteLine(channel.UserRequests);
			foreach (var request in channel.UserRequests)
			{
				Console.WriteLine("Заявка: " + request);
				await botClient.ApproveChatJoinRequest(channel.Id, request);
			}
			channel.UserRequests.Clear();
			await ChannelDB.Save(channel);

			Console.WriteLine("Одобрены все заявки!");
		}

		static async Task HandleErrorAsync(Exception exception, HandleErrorSource source)
		{
			Console.WriteLine(exception.Message + "\n" + exception.StackTrace + exception.InnerException);
		}
	}
}
