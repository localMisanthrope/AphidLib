using System;
using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace AphidLib;

public class AphidConfig : ModConfig
{
    private static AphidConfig? _instance;
    public static AphidConfig? Instance => _instance ?? throw new NullReferenceException("Aphid instance has not yet been set.");

    public AphidConfig()
        => _instance = this;

    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(false)]
    public bool DebugDisplays { get; set; }
}