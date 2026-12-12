using AphidLib.Core;
using MonoMod.Cil;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AphidLib;

public sealed class SpawningILSystem : ModSystem
{
    public override void Load()
    {
        IL_Item.NewItem_Inner += IL_NewItemComponentPatch;
        IL_NPC.NewNPC += IL_NewNPCComponentPatch;

        base.Load();
    }

    private void IL_NewItemComponentPatch(ILContext il)
    {
        ILCursor cursor = new(il);

        //Shouldn't need to hijack the process for this?
        //Inspect further before making edits, especially since Items support using instances.
    }

    private void IL_NewNPCComponentPatch(ILContext il) //Skips over Main.[availableNPCSlot] = new NPC(); and insititutes logic for component support direclty in tML.
    {
        ILCursor cursor = new(il);

        try
        {
            cursor.GotoNext(MoveType.Before, x => x.MatchNewobj<NPC>());
            cursor.EmitLdarg3(); //Type parameter argument.
            cursor.EmitDelegate(static (NPC npc, int Type) =>
            {
                npc = new NPC();
                if (ItemID.Search.TryGetName(Type, out var name) && InstanceManagerLoader.Get(out NPCTemplateManager? manager))
                {
                    var result = manager?.GetInstance(name);
                    if (result is not null)
                        npc = result;
                }
                return npc;
            });

        } catch (Exception)
        {
            MonoModHooks.DumpIL(Mod, il);
        }
    }
}