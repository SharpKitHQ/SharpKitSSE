using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using SharpKit.Reflection;
using SharpKit.Util;
using SharpKit.Windows.Data.FormEditors.Other;
using SharpKit.Windows.ViewModels.Data.FormEditors.Items;
using Armor = Mutagen.Bethesda.Skyrim.Armor;
using IArmorGetter = Mutagen.Bethesda.Skyrim.IArmorGetter;

namespace SharpKit.Windows.Data.FormEditors.Items;

public partial class ArmorItemEditor : RecordEditorWindow<IArmorGetter>
{
    // public Armor LocalCopy { get; set; }
    //
    // public IObjectEffectGetter? ObjectEffect { get; set; }
    //
    // public IArmorGetter? TemplateArmor { get; set; }
    //
    // public IEquipTypeGetter? EquipType { get; set; }
    //
    // public IImpactDataSetGetter? BashImpactData { get; set; }
    //
    // public IMaterialTypeGetter? BlockMaterial { get; set; }
    //
    // public IRaceGetter? Race { get; set; }
    //
    // public IModelGetter? WorldModelMale { get; set; }
    //
    // public IModelGetter? WorldModelFemale { get; set; }
    //
    // public Lazy<List<IObjectEffectGetter>?> Enchantments { get; private init; } = PluginFileManager.Enchantments;
    // public Lazy<List<IArmorGetter>?> Armors { get; private init; } = PluginFileManager.Armors;
    // public Lazy<List<IEquipTypeGetter>?> EquipTypes { get; private init; } = PluginFileManager.EquipTypes;
    // public Lazy<List<IImpactDataSetGetter>?> BashDatas { get; private init; } = PluginFileManager.BashDatas;
    // public Lazy<List<IMaterialTypeGetter>?> BlockMaterials { get; private init; } = PluginFileManager.BlockMaterials;
    // public Lazy<List<IRaceGetter>?> Races { get; private init; } = PluginFileManager.Races;
    //
    // public ArmorType[] ArmorTypes { get; private init; } = Enum.GetValues<ArmorType>();
    //
    // public ObservableCollection<IKeywordGetter> Keywords { get; set; }
    //
    // public uint BipedFlags { get; set; }
    //
    // public bool IsPlayable { get; set; }

    private readonly ArmorEditorVM _vm;
    

    public ArmorItemEditor(IArmorGetter armor)
    {
        InitializeComponent();

        _vm = new();
        
        _vm.LocalCopy = armor.DeepCopy();

        var pfm = App.ServiceProvider?.GetRequiredService<PluginFileManager>() ?? throw new Exception();

        if (armor.ObjectEffect.TryResolve(pfm.GetEnv().LinkCache, out var effect))
            _vm.ObjectEffect = effect;

        if (armor.TemplateArmor.TryResolve(pfm.GetEnv().LinkCache, out var tarm))
            _vm.TemplateArmor = tarm;
        
        if(armor.EquipmentType.TryResolve(pfm.GetEnv().LinkCache, out var eq))
            _vm.EquipType = eq;

        if (armor.BashImpactDataSet.TryResolve(pfm.GetEnv().LinkCache, out var bb))
            _vm.BashImpactData = bb;

        if (armor.AlternateBlockMaterial.TryResolve(pfm.GetEnv().LinkCache, out var abm))
            _vm.BlockMaterial = abm;

        if (armor.Race.TryResolve(pfm.GetEnv().LinkCache, out var r))
            _vm.Race = r;

        _vm.IsPlayable = !armor.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable);
        if(armor.BodyTemplate?.FirstPersonFlags is not null)
            _vm.BipedFlags = (uint)armor.BodyTemplate?.FirstPersonFlags!;

        _vm.Keywords = [.. armor.Keywords?.Select(k => k.Resolve(pfm.GetEnv().LinkCache)).ToList() ?? []];

        _vm.WorldModelMale = armor.WorldModel?.Male?.Model;
        _vm.WorldModelFemale = armor.WorldModel?.Female?.Model;
        
        DataContext = _vm;
    }

    private void WorldModel_Male_OnClick(object sender, RoutedEventArgs e)
    {
        var model = PickWorldModel(_vm.WorldModelMale);
        if (model is not null)
            _vm.WorldModelMale = model;
    }

    private void WorldModel_Female_OnClick(object sender, RoutedEventArgs e)
    {
        var model = PickWorldModel(_vm.WorldModelFemale);
        if (model is not null)
            _vm.WorldModelFemale = model;
    }

    private IModelGetter? PickWorldModel(IModelGetter? current)
    {
        var picker = new ModelPicker(current);
        if (picker.ShowDialog() == true)
        {
            return picker.Result;
        }

        return null;
    }
}