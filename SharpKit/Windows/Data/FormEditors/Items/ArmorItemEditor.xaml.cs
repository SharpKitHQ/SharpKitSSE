using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using SharpKit.Reflection;
using SharpKit.Util;
using SharpKit.Windows.Data.FormEditors.Other;
using SharpKit.Windows.ViewModels.Data.FormEditors.Items;
using Armor = Mutagen.Bethesda.Skyrim.Armor;
using DragDropEffects = System.Windows.DragDropEffects;
using DragEventArgs = System.Windows.DragEventArgs;
using IArmorGetter = Mutagen.Bethesda.Skyrim.IArmorGetter;

namespace SharpKit.Windows.Data.FormEditors.Items;

public partial class ArmorItemEditor : RecordEditorWindow<IArmorGetter>
{
    private readonly ArmorEditorVM _vm;

    public ArmorItemEditor(IArmorGetter armor)
    {
        InitializeComponent();

        _vm = new();
        
        _vm.LocalCopy = armor.DeepCopy();

        _vm.Enchantments = [.. PluginFileManager.Enchantments.Value ?? []];
        _vm.Armors = [.. PluginFileManager.Armors.Value ?? []];
        _vm.EquipTypes = [.. PluginFileManager.EquipTypes.Value ?? []];
        _vm.BashDatas = [.. PluginFileManager.BashDatas.Value ?? []];
        _vm.BlockMaterials = [.. PluginFileManager.BlockMaterials.Value ?? []];
        _vm.Races = [.. PluginFileManager.Races.Value?.OrderBy(ra => ra.EditorID).ToList() ?? []];
        
        var pfm = App.ServiceProvider?.GetRequiredService<PluginFileManager>() ?? throw new Exception();

        if (armor.ObjectEffect.TryResolve(pfm.GetEnv().LinkCache, out var effect))
            _vm.ObjectEffect = _vm.Enchantments.FirstOrDefault(e => e.EditorID == effect.EditorID);

        if (armor.TemplateArmor.TryResolve(pfm.GetEnv().LinkCache, out var tarm))
            _vm.TemplateArmor = _vm.Armors.FirstOrDefault(a => a.EditorID == tarm.EditorID);
        
        if(armor.EquipmentType.TryResolve(pfm.GetEnv().LinkCache, out var eq))
            _vm.EquipType = _vm.EquipTypes.FirstOrDefault(et => et.EditorID == eq.EditorID);

        if (armor.BashImpactDataSet.TryResolve(pfm.GetEnv().LinkCache, out var bb))
            _vm.BashImpactData = _vm.BashDatas.FirstOrDefault(b => b.EditorID == bb.EditorID);

        if (armor.AlternateBlockMaterial.TryResolve(pfm.GetEnv().LinkCache, out var abm))
            _vm.BlockMaterial = _vm.BlockMaterials.FirstOrDefault(b => b.EditorID == abm.EditorID);

        if (armor.Race.TryResolve(pfm.GetEnv().LinkCache, out var r))
            _vm.Race = _vm.Races.FirstOrDefault(ra => ra.EditorID == r.EditorID);

        _vm.IsPlayable = !armor.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable);
        if(armor.BodyTemplate?.FirstPersonFlags is not null)
            _vm.BipedFlags = (uint)armor.BodyTemplate?.FirstPersonFlags!;

        _vm.Scripts = [.. armor.VirtualMachineAdapter?.Scripts ?? []];

        _vm.Keywords = [.. armor.Keywords?.Select(k => k.Resolve(pfm.GetEnv().LinkCache)).ToList() ?? []];

        _vm.WorldModelMale = armor.WorldModel?.Male?.Model;
        _vm.WorldModelFemale = armor.WorldModel?.Female?.Model;

        _vm.Armature = [.. armor.Armature.Select(a => a.Resolve(pfm.GetEnv().LinkCache)).ToList()];
        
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

    private void ArmorAddon_Add_OnClick(object sender, RoutedEventArgs e)
    {
        var addons = PluginFileManager.ArmorAddons.Value;
        var picker = new FormSelector(addons ?? []);
        if (picker.ShowDialog() != true) return;
        var selected = picker.SelectedItem;
        if(selected is IArmorAddonGetter x)
            _vm.Armature.Add(x);
    }

    private void ArmorAddon_Delete_OnClick(object sender, RoutedEventArgs e)
    {
        if (ArmorAddonsList.SelectedItem is IArmorAddonGetter item)
        {
            _vm.Armature.Remove(item);
        }
    }

    private void ArmorAddonsList_OnDragEnter(object sender, DragEventArgs e)
    {
        e.Effects = (e.Data.GetData(typeof(object)) is IArmorAddonGetter)
            ? DragDropEffects.Copy
            : DragDropEffects.None;

        e.Handled = true;
    }

    private void ArmorAddonsList_OnDragOver(object sender, DragEventArgs e)
    {
        e.Effects = (e.Data.GetData(typeof(object)) is IArmorAddonGetter)
            ? DragDropEffects.Copy
            : DragDropEffects.None;

        e.Handled = true;
    }

    private void ArmorAddonsList_OnDrop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(object)))
            return;
        
        if (e.Data.GetData(typeof(object)) is not IArmorAddonGetter addon)
            return;

        _vm.Armature.Add(addon);

        e.Handled = true;
    }

    private void Cancel_OnClick(object sender, RoutedEventArgs e)
    {
        ActionResult = false;
        Item = null;
        Close();
    }

    private void Ok_OnClick(object sender, RoutedEventArgs e)
    {
        var res = _vm.LocalCopy;

        res.ObjectEffect = new FormLinkNullable<IObjectEffectGetter>(_vm.ObjectEffect);
        res.TemplateArmor = new FormLinkNullable<IArmorGetter>(_vm.TemplateArmor);
        res.EquipmentType = new FormLinkNullable<IEquipTypeGetter>(_vm.EquipType);
        res.BashImpactDataSet = new FormLinkNullable<IImpactDataSetGetter>(_vm.BashImpactData);
        res.AlternateBlockMaterial = new FormLinkNullable<IMaterialTypeGetter>(_vm.BlockMaterial);
        res.Race = new FormLinkNullable<IRaceGetter>(_vm.Race);
        
        res.WorldModel?.Male?.Model = _vm.WorldModelMale?.DeepCopy();
        res.WorldModel?.Female?.Model = _vm.WorldModelFemale?.DeepCopy();
        
        res.Keywords?.Clear();
        _vm.Keywords.ForEach(kw => res.Keywords?.Add(kw));
        
        res.Armature.Clear();
        _vm.Armature.ForEach(ar => res.Armature.Add(ar));
        
        res.BodyTemplate?.FirstPersonFlags = (BipedObjectFlag)_vm.BipedFlags;
        
        res.VirtualMachineAdapter?.Scripts.Clear();
        _vm.Scripts?.ForEach(sc => res.VirtualMachineAdapter?.Scripts.Add(sc.DeepCopy()));
        
        if (_vm.IsPlayable) res.MajorFlags &= ~Armor.MajorFlag.NonPlayable;

        Item = res;
        ActionResult = true;
        Close();
    }

    private void ArmorAddonsList_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ArmorAddonsList.SelectedItem is not IArmorAddonGetter ao)
            return;

        var provider = App.ServiceProvider?.GetRequiredService<EditorProvider>();
        var editor = provider?.GetRecordManager(typeof(IArmorAddon));
        editor?.ShowForEdit(ao);
    }
}