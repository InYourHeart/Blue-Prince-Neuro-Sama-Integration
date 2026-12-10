using Blue_Prince_Neuro_Sama_Integration_Mod.src.Actions.Commissary;
using Blue_Prince_Neuro_Sama_Integration_Mod.src.Models.Inventory;
using Blue_Prince_Neuro_Sama_Integration_Mod.src.Utils;
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using MelonLoader;
using NeuroSDKCsharp.Actions;
using UnityEngine;

namespace Blue_Prince_Neuro_Sama_Integration_Mod.src.Managers
{
	public class CommissaryManager
	{
		public static CommissaryItem[] itemsForSale = new CommissaryItem[4];
		public static bool wasCommissaryOpen = false;

		private static ActionWindow commissaryActionWindow;

		public static void CheckState()
		{
			PlayMakerFSM commissaryUI = FsmUtil.GetPlayMakerFSM("Commissary Menu");

			if (commissaryUI == null)
			{
				if (wasCommissaryOpen) {
					wasCommissaryOpen = false;
					Melon<Core>.Logger.Msg("Commissary closed by null UI");
				}
				return;
			}

			string activeFSMState = FsmUtil.GetActiveFsmState(commissaryUI).Name;

			if (activeFSMState.Contains("Tags") && !wasCommissaryOpen && !InventoryManager.popUpOpen)
			{//TODO Prevent buying already bought items
				wasCommissaryOpen = true;
				Melon<Core>.Logger.Msg("Commissary open");

				string[] itemNames = new string[4];
				string[] itemPrices = new string[4];

				string context = "The commissary has the following items for sale:";

				for (int i = 1; i < 5; i++)
				{
					var commissaryItem = new CommissaryItem();

					commissaryItem.name = FsmUtil.GetFsmString("Commissary Menu", "ITEM " + i + " NAME");
					commissaryItem.price = int.Parse(FsmUtil.GetFsmString("Commissary Menu", "ITEM " + i + " PRICE"));
					commissaryItem.owned = FsmUtil.GetChildGameObject("Commissary Menu", "OWNED tags|OWNED SLOT " + i).active;
					commissaryItem.soldOut = FsmUtil.GetChildGameObject("Commissary Menu", "OWNED tags|SOLD OUT SLOT " + i).active;

					context += "\n" + i + ". " + commissaryItem.name + ", " + commissaryItem.price + " gold";

					if (commissaryItem.owned) context += " (owned)";
					if (commissaryItem.soldOut) context += " (sold out)";

					itemsForSale[i - 1] = commissaryItem;
				}

				RegisterActions(context);
				return;
			}
		}

		public static void RegisterActions(string context)
		{
			commissaryActionWindow = ActionWindow.Create();
			commissaryActionWindow.SetContext(context);
			commissaryActionWindow.AddAction(new BuyFromCommissaryAction());
			commissaryActionWindow.AddAction(new ExitCommissaryAction());
			commissaryActionWindow.Register();
		}

		public static void PickItem(int commissaryItem)
		{
			PlayMakerFSM menu = FsmUtil.GetPlayMakerFSM("Commissary Menu");

			menu.SendEvent("Pick " + commissaryItem);

			wasCommissaryOpen = false;
			Melon<Core>.Logger.Msg("Commissary closed by item picked");
		}

		public static void Exit()
		{
			wasCommissaryOpen = false;
			Melon<Core>.Logger.Msg("Commissary closed by action");

			PlayMakerFSM fsm = FsmUtil.GetPlayMakerFSM("Exit code");

			if (FsmUtil.GetActiveFsmState(fsm).name == "State 1")
			{
				fsm.SendEvent("next");
			}
		}
	}
}
