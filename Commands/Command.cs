using Smart_Bot.JsonData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace Smart_Bot.Commands
{
	public abstract class Command
	{
		public abstract string KEY {  get; }
		internal protected abstract void Call(string[] args);
	}
	public abstract class CommandRegistry
	{
		public abstract List<Command> Commands { get; set; }

		public CommandRegistry(params Command[] commands)
		{
			Commands = commands.ToList();
		}

		protected virtual async Task<bool> OnCall(string commandName, ChatId sender, Admin admin, string[] args) { return false; }

		public async Task Call(string command, Admin admin, ChatId sender)
		{
			if (command.StartsWith("/")) command = command.Substring(1);
			else return;

			var split = command.Split(' ');
			var commandName = split[0];
			var args = split.Skip(1).ToArray();

			if (await OnCall(commandName, sender, admin, args)) return;

			Commands.Find(x => x.KEY == commandName)?.Call(args);
		}
	}
}
