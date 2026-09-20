using AphidLib.Extensions;
using AphidLib.Helpers;
using Hjson;
using Terraria;
using Terraria.ModLoader;

namespace AphidLib.Core;

[Autoload(false)]
public sealed class TemplateItem(Prefab prefab) : ModItem
{
    private uint _templateType;
    public uint TemplateType => _templateType;

    public override bool IsCloneable => true;

    protected override bool CloneNewInstances => true;

    public override string LocalizationCategory => prefab.LocalizationPath;

    public override string Name => prefab.Name;

    public override string Texture => ResourceHelpers.ResolveTexturePath(Mod, prefab.TexturePath);

    public void InitInstance(uint type)
    {
        _templateType = type;
        var arr = prefab.ComponentData.Qa();
        foreach (var component in arr)
        {
            var componentData = component.Qo();
            if (!Item.TryAdd(componentData))
                continue;
        }
    }
}

public sealed class ItemTemplateManager : TemplateManager<TemplateItem>
{
    public override string TypeName => "Item";

    public override void RegisterInstances()
    {
        var templateList = ModContent.GetContent<TemplateItem>();
        foreach (var template in templateList)
        {
            uint count = instanceRegistry.Count;
            var instance = (TemplateItem)template.NewInstance(template.Item);
            instance.InitInstance(count);
            instanceRegistry.Add(instance.TemplateType, instance);
        }
    }

    public bool TryGetItemClone(uint type, out Item? result)
    {
        result = null;

        if (TryGetInstance(type, out var instance))
            return false;

        result = instance!.Item.Clone();
        return true;
    }

    public override void LoadTemplates(Mod mod)
    {
        var list = PrefabLoader.GetPrefabs(mod, TypeName);

        if (list is null)
            return;

        foreach (var prefab in list)
            mod.AddContent(new TemplateItem(prefab));
    }
}