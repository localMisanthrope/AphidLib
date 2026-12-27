using AphidLib.Core;
using MonoMod.Cil;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AphidLib;

//To-Do (Optionals):
// - Allow for automatic selection of prefabs with Item spawning. (Maybe not needed?)

public sealed class SpawningILSystem : ModSystem
{
    public override void Load()
    {
        IL_NPC.NewNPC += IL_NewNPCComponentPatch;

        base.Load();
    }

    private void IL_NewNPCComponentPatch(ILContext il) //Skips over Main.[availableNPCSlot] = new NPC(); and insititutes logic for component support direclty in tML.
    {
        ILCursor cursor = new(il);

        try
        {
            cursor.GotoNext(MoveType.After, x => x.MatchNewobj<NPC>());
            cursor.EmitLdarg3(); //Type parameter argument.
            cursor.EmitDelegate((NPC npc, int Type) =>
            {
                npc = new NPC();
                if (ItemID.Search.ContainsId(Type) && InstanceManagerLoader.Get(out NPCTemplateManager? manager))
                {
                    var result = manager?.Get((uint)Type);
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