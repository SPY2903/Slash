using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CommandPattern
{
    public class Command
    {
        private static IDictionary<GroupCommand, CommandInvoker> _dicCommand = new Dictionary<GroupCommand, CommandInvoker>();

        public static void AddCommand(GroupCommand groupCommand, ICommand command)
        {
            if (!_dicCommand.ContainsKey(groupCommand))
            {
                _dicCommand[groupCommand] = new CommandInvoker();
            }
            _dicCommand[groupCommand].ExecuteCommand(command);
        }
        public static void UndoCommand(GroupCommand groupCommand)
        {
            if (!_dicCommand.ContainsKey(groupCommand))
            {
                Debug.LogError("Does not exist " + groupCommand);
            }
            else
            {
                _dicCommand[groupCommand].UndoCommand();
            }
        }
        public static void RedoCommand(GroupCommand groupCommand)
        {
            if (!_dicCommand.ContainsKey(groupCommand))
            {
                Debug.LogError("Does not exist " + groupCommand);
            }
            else
            {
                _dicCommand[groupCommand].RedoCommand();
            }
        }
    }
}
