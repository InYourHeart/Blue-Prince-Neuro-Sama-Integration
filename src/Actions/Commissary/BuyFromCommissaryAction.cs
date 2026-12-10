using Blue_Prince_Neuro_Sama_Integration_Mod.src.Managers;
using Blue_Prince_Neuro_Sama_Integration_Mod.src.Models.Inventory;
using MelonLoader;
using NeuroSDKCsharp.Actions;
using NeuroSDKCsharp.Json;
using NeuroSDKCsharp.Websocket;
using Newtonsoft.Json.Linq;

namespace Blue_Prince_Neuro_Sama_Integration_Mod.src.Actions.Commissary
{
	public class BuyFromCommissaryAction : NeuroAction<int?>
	{
		public override string Name => "buy_from_commissary";

		protected override string Description => "Buy an item from the commissary.";

		protected override JsonSchema Schema => new()
		{
			Type = JsonSchemaType.Object,
			Required = ["item"],
			Properties = new Dictionary<string, JsonSchema>()
			{
				["item"] = QJS.Enum([1, 2, 3, 4])
			}
		};

		protected override Task Execute(int? resultData)
		{
			Core.actionToTake = Name;
			Core.commissaryItem = resultData.Value;

			return Task.CompletedTask;
		}

		protected override ExecutionResult Validate(ActionData actionData, out int? answer)
		{
			answer = actionData.Data?["item"]?.Value<int>();

			if (answer == null || answer < 1 || answer > 4)
			{
				return ExecutionResult.Failure("You did not choose a valid item. Try picking a number from 1 to 4.");
			}

			Melon<Core>.Logger.Msg(answer.Value - 1);

			CommissaryItem item = CommissaryManager.itemsForSale[answer.Value - 1];

			if (item.owned)
			{
				return ExecutionResult.Failure("You already own " + item.name + ". Try picking something else.");
			}

			if (item.soldOut)
			{
				return ExecutionResult.Failure(item.name + " is sold out. Try picking something else.");
			}

			int currentGold = int.Parse(InventoryManager.GetGold());

			if (currentGold < item.price)
			{
				return ExecutionResult.Failure("You only have " + currentGold + " gold, which is not enough to buy " + item.name + " that costs " + item.price);
			}

			return ExecutionResult.Success();
		}
	}
}
